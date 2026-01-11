namespace IPS.Services;
using IPS.Data;
using IPS.Services;
using Microsoft.EntityFrameworkCore;

public class SyncService
{
    private readonly UsosApiClient _usos;
    private readonly ApplicationDbContext _db;

    public SyncService(UsosApiClient usos, ApplicationDbContext db)
    {
        _usos = usos;
        _db = db;
    }

    public async Task RunAsync(CancellationToken token)
    {
        await _usos.GetAllData(token);
        token.ThrowIfCancellationRequested();

        foreach (var faculty in _usos.faculties)
        {
            if (!await _db.Faculties.AnyAsync(f => f.Id == faculty.Id, token))
            {
                Console.WriteLine($"DB save={faculty}");
                _db.Faculties.Add(faculty);
            }
        }

        await _db.SaveChangesAsync(token);

        token.ThrowIfCancellationRequested();

        foreach (var course in _usos.courses)
        {
            var existing = await _db.Courses
                .FirstOrDefaultAsync(c => c.Id == course.Id, token);

            if (existing == null)
            {
                Console.WriteLine($"DB save={course}");
                _db.Courses.Add(course);
            }
            else
            {
                existing.Active = course.Active;
                existing.ECTS = course.ECTS;
                existing.FacultyId = course.FacultyId;
            }
        }

        await _db.SaveChangesAsync(token);
    }
}
