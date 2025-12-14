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
        IQueryable<Course> query = _db.Courses;

        if (!string.IsNullOrWhiteSpace(filter.FacultyId))
        {
            query = query.Where(c => c.FacultyId == filter.FacultyId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Term))
        {
            query = query.Where(c => c.Terms.Any(t => t.Name == filter.Term));
        }

        if (filter.MinEcts.HasValue)
        {
            query = query.Where(c => c.ECTS >= filter.MinEcts.Value);
        }

        if (filter.MaxEcts.HasValue)
        {
            query = query.Where(c => c.ECTS <= filter.MaxEcts.Value);
        }
        return await query.ToListAsync();
    }
    public IEnumerable<Course> GetAll() => TestCourses.Courses;

    public Course? GetById(string id) => TestCourses.Courses.FirstOrDefault(c => c.Id == id);
}
