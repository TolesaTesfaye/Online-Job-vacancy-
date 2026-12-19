-- Reference SQL Seed Data for OnlineJobVacancyDB
-- Note: DatabaseSeeder.cs also seeds these automatically on API startup.

IF NOT EXISTS (SELECT 1 FROM Categories)
BEGIN
    INSERT INTO Categories (Id, Name, Description, IsActive) VALUES
    (NEWID(), 'Technology', 'Software engineering, IT, and cloud roles', 1),
    (NEWID(), 'Design & Creative', 'UI/UX, product design, and media', 1),
    (NEWID(), 'Sales & Marketing', 'Marketing, growth, and business development', 1),
    (NEWID(), 'Finance', 'Accounting, analysis, and banking', 1),
    (NEWID(), 'Healthcare', 'Medical, clinical, and public health roles', 1),
    (NEWID(), 'Operations', 'Logistics, HR, and administration', 1);
END;

IF NOT EXISTS (SELECT 1 FROM Locations)
BEGIN
    INSERT INTO Locations (Id, City, Country, IsActive) VALUES
    (NEWID(), 'Addis Ababa', 'Ethiopia', 1),
    (NEWID(), 'Harar', 'Ethiopia', 1),
    (NEWID(), 'Dire Dawa', 'Ethiopia', 1),
    (NEWID(), 'Adama', 'Ethiopia', 1),
    (NEWID(), 'Remote', 'Global', 1);
END;
