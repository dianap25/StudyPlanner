using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using Microsoft.EntityFrameworkCore;

namespace IPS.Services;

public class CourseService
{
    private readonly ApplicationDbContext _db;

    public CourseService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Course>> GetCoursesFiltered(CourseFilterDto? filter)
    {
        IQueryable<Course> query = _db.Courses
            .AsNoTracking()
            .Include(c => c.Terms)
            .Include(c => c.Faculty) .ThenInclude(f => f.Name)
            .Include(c => c.Name);

        var courseName = filter?.CourseName;
        if (!string.IsNullOrWhiteSpace(courseName))
        {
            var q = courseName.Trim();
            query = query.Where(c =>
                EF.Functions.Like(c.Name.Pl ?? string.Empty, $"%{q}%"));
        }

        var facultyQuery = filter?.FacultyId;
        if (!string.IsNullOrWhiteSpace(facultyQuery))
        {
            var q = facultyQuery.Trim();
            query = query.Where(c =>
                _db.Faculties.Any(f =>
                    f.Id == c.FacultyId &&
                    EF.Functions.Like(f.Name.Pl ?? string.Empty, $"%{q}%")));
        }

        var term = filter?.Term;
        if (!string.IsNullOrWhiteSpace(term))
        {
            var normalizedTerm = term.Trim();

            if (string.Equals(normalizedTerm, "Winter", StringComparison.Ordinal))
            {
                query = query.Where(c => c.Terms.Any(t => EF.Functions.Like(t.Name, "%Z")));
            }
            else if (string.Equals(normalizedTerm, "Summer", StringComparison.Ordinal))
            {
                query = query.Where(c => c.Terms.Any(t => EF.Functions.Like(t.Name, "%L")));
            }
            else if (string.Equals(normalizedTerm, "All Year", StringComparison.Ordinal))
            {
                query = query.Where(c =>
                    c.Terms.Any(t => EF.Functions.Like(t.Name, "%Z")) &&
                    c.Terms.Any(t => EF.Functions.Like(t.Name, "%L")));
            }
        }

        var ects = filter?.Ects;
        if (ects.HasValue)
        {
            query = query.Where(c => c.Ects.Equals(ects.Value));
        }

        var pageSize = filter?.PageSize ?? 20;
        var page = filter?.Page ?? 1;

        var courses = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return courses;
    }
    public async Task<List<Course>> GetAllAsync()
    {
        return await _db.Courses
            .Include(c => c.Terms)
            .Include(c => c.Faculty)
                .ThenInclude(f => f.Name)
            .Include(c => c.Name)
            .ToListAsync();
    }

    public async Task<Course?> GetByIdAsync(string id)
    {
        return await _db.Courses
            .Include(c => c.Terms)
            .Include(c => c.Faculty)
                .ThenInclude(f => f.Name)
            .Include(c => c.Name)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
