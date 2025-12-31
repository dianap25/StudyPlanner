using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using Microsoft.EntityFrameworkCore;
using IPS.Models.Test;

namespace IPS.Services;

public class CourseService
{
    private readonly ApplicationDbContext _db;

    public CourseService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Course>> GetCoursesFiltered(CourseFilterDto filter)
    {
        IQueryable<Course> query = _db.Courses
            .AsNoTracking()
            .Include(c => c.Terms)
            .Include(c => c.Faculty) .ThenInclude(f => f.Name)
            .Include(c => c.Name);

        if (!string.IsNullOrWhiteSpace(filter.FacultyId))
        {
            var q = filter.FacultyId.Trim().ToLower();

            query = query.Where(c =>
                _db.Faculties.Any(f =>
                    f.Id == c.FacultyId &&
                    EF.Functions.Like(f.Name.Pl.ToLower(), $"%{q}%"))
            );
        }

        if (!string.IsNullOrWhiteSpace(filter.Term))
        {
            switch (filter.Term)
            {
                case "Winter":
                    query = query.Where(c => c.Terms.Any(t => t.Name.EndsWith("Z")));
                    break;

                case "Summer":
                    query = query.Where(c => c.Terms.Any(t => t.Name.EndsWith("L")));
                    break;

                case "All Year":
                    query = query.Where(c =>
                        c.Terms.Any(t => t.Name.EndsWith("Z")) &&
                        c.Terms.Any(t => t.Name.EndsWith("L")));
                    break;
            }
        }

        if (filter.Ects.HasValue)
        {
            query = query.Where(c => c.ECTS == filter.Ects.Value);
        }

        return await query.ToListAsync();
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
