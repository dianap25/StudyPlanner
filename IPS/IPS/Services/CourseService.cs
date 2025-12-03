namespace IPS.Services;

using IPS.Models;
using IPS.Models.Test;

public class CourseService
{
    public IEnumerable<Course> GetAll() => TestCourses.Courses;

    public Course? GetById(string id) => TestCourses.Courses.FirstOrDefault(c => c.Id == id);
}
