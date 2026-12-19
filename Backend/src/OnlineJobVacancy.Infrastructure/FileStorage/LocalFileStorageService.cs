using Microsoft.Extensions.Configuration;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Exceptions;

namespace OnlineJobVacancy.Infrastructure.FileStorage;

/// <summary>
/// Stores and validates CV/resume files on local disk outside wwwroot (SRS US-08 AC-3 & AC-4).
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;
    private readonly long _maxBytes;
    private readonly HashSet<string> _allowedExtensions;

    public LocalFileStorageService(IConfiguration configuration)
    {
        var section = configuration.GetSection("FileUpload");
        var configuredDir = section["ResumeStoragePath"] ?? "uploads/resumes";
        _rootPath = Path.IsPathRooted(configuredDir)
            ? configuredDir
            : Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), configuredDir));

        var maxMb = int.TryParse(section["MaxFileSizeMb"], out var mb) && mb > 0 ? mb : 10;
        _maxBytes = maxMb * 1024L * 1024L;

        var configuredExts = section.GetSection("AllowedExtensions").Get<string[]>();
        _allowedExtensions = configuredExts is { Length: > 0 }
            ? new HashSet<string>(configuredExts.Select(e => e.ToLowerInvariant()), StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(new[] { ".pdf", ".doc", ".docx" }, StringComparer.OrdinalIgnoreCase);

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<(string StoredPath, string SafeFileName)> SaveResumeAsync(
        Stream content,
        string originalFileName,
        long fileSizeBytes,
        CancellationToken cancellationToken = default)
    {
        if (fileSizeBytes <= 0)
        {
            throw new BadRequestException("The uploaded file is empty.");
        }

        if (fileSizeBytes > _maxBytes)
        {
            throw new BadRequestException($"File exceeds the maximum allowed size of {_maxBytes / (1024 * 1024)} MB.");
        }

        var safeFileName = Path.GetFileName(originalFileName ?? string.Empty).Trim();
        var ext = Path.GetExtension(safeFileName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(ext) || !_allowedExtensions.Contains(ext))
        {
            var allowed = string.Join(", ", _allowedExtensions.OrderBy(x => x));
            throw new BadRequestException($"Unsupported file format. Allowed formats: {allowed}.");
        }

        Directory.CreateDirectory(_rootPath);
        var storedFileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(_rootPath, storedFileName);

        await using var target = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(target, cancellationToken);

        return (storedFileName, safeFileName);
    }

    public Task<(Stream Content, string ContentType)> OpenReadAsync(
        string storedPath,
        CancellationToken cancellationToken = default)
    {
        var safeStored = Path.GetFileName(storedPath);
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, safeStored));

        if (!fullPath.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
        {
            throw new NotFoundException("The requested CV file could not be found.");
        }

        var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult((stream, contentType));
    }

    public void DeleteIfExists(string storedPath)
    {
        try
        {
            var safeStored = Path.GetFileName(storedPath);
            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, safeStored));
            if (fullPath.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch
        {
            // Swallow cleanup errors so DB deletion still succeeds cleanly.
        }
    }
}
