using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.API.Services;

/// <summary>
/// Periodically closes vacancies that have passed their application deadline (SRS US-02 AC-3).
/// </summary>
public class VacancyExpirationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<VacancyExpirationService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    public VacancyExpirationService(IServiceScopeFactory scopeFactory, ILogger<VacancyExpirationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var now = DateTime.UtcNow;

                var expired = await db.JobVacancies
                    .Where(j => j.IsActive && j.DeadlineDate < now)
                    .ToListAsync(stoppingToken);

                if (expired.Count > 0)
                {
                    foreach (var job in expired)
                    {
                        job.IsActive = false;
                        job.UpdatedAt = now;
                    }
                    await db.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("Auto-closed {Count} expired job vacancies.", expired.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Vacancy expiration sweep failed; will retry.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
