namespace IPS.Services;

using IPS.Data;
using IPS.Dtos;
using IPS.Models;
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

    public async Task<int?> GetUserByAuthIdAsync(string authId)
    {
        return await _db.UserProfiles
            .Where(u => u.UserAuthId == authId)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync();
    }

    public async Task RunAsync(CancellationToken token)
    {
        await _usos.GetAllData(token);
        token.ThrowIfCancellationRequested();
        try
        {
            Console.WriteLine(_usos.Faculties.Count);
            var existingFacultyIds = await _db.Faculties
                .Select(f => f.Id)
                .ToHashSetAsync(token);
            foreach (var faculty in _usos.Faculties)
            {
                if (existingFacultyIds.Contains(faculty.Id))
                    continue;
                Console.WriteLine($"DB save={faculty.Id}");
                _db.Faculties.Add(faculty);
            }

            await _db.SaveChangesAsync(token);

            token.ThrowIfCancellationRequested();

            var termByName = await _db.Terms
            .ToDictionaryAsync(t => t.Name, token);

            var courseById = await _db.Courses.Include(c => c.Terms)
                .ToDictionaryAsync(c => c.Id, token);

            foreach (var dto in _usos.Courses)
            {

                if (!courseById.TryGetValue(dto.Id, out var course))
                {
                    course = new Course
                    {
                        Id = dto.Id,
                        Name = dto.Name,
                        Ects = dto.Ects,
                        FacultyId = dto.FacultyId,
                        Active = dto.Active
                    };
                    _db.Courses.Add(course);
                    courseById[dto.Id] = course;
                }
                else
                {
                    course.Name = dto.Name;
                    course.Ects = dto.Ects;
                    course.FacultyId = dto.FacultyId;
                    course.Active = dto.Active;
                }

                course.Terms.Clear();

                foreach (var termDto in dto.Terms)
                {
                    if (!termByName.TryGetValue(termDto.Name, out var term))
                    {
                        term = new Term { Name = termDto.Name };
                        _db.Terms.Add(term);
                        termByName[termDto.Name] = term;
                    }

                    course.Terms.Add(term);
                }
            }

            await _db.SaveChangesAsync(token);

            Console.WriteLine(_usos.Programmes.Count);

            var existingProgIds = await _db.Programmes
                .Select(p => p.Id)
                .ToHashSetAsync(token);

            foreach (var prog in _usos.Programmes)
            {
                if (existingProgIds.Contains(prog.Id))
                    continue;
                Console.WriteLine($"DB save={prog.Id}");
                var dbProgramme = new Programme
                {
                    Id = prog.Id,
                    Name = prog.Name,
                    FacultyId = prog.Faculties.First().Id
                };
                _db.Programmes.Add(dbProgramme);
            }

            await _db.SaveChangesAsync(token);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }
    }
}
