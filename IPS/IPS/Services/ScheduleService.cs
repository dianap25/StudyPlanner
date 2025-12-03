namespace IPS.Services;

using IPS.Data;
using IPS.Models;
using IPS.Models.Test;
using Microsoft.EntityFrameworkCore;

public class ScheduleService
{
    private readonly ApplicationDbContext _db;
    private readonly CourseService _courseService;

    public ScheduleService(ApplicationDbContext db, CourseService courseService)
    {
        this._db = db;
        this._courseService = courseService;
    }

    public async Task<Schedule> GetScheduleById(int scheduleId)
        {
            var schedule = await this._db.Schedules
                .FirstOrDefaultAsync(s => s.Id == scheduleId)
                .ConfigureAwait(false);

            if (schedule == null)
            {
                return null;
            }

            schedule.ScheduleCourses = TestSavedCourses.SavedCourses
                .Where(sc => sc.ScheduleId == scheduleId)
                .ToList();

            return schedule;
        }

    public async Task<bool> AddCourseToSchedule(int scheduleId, string courseId)
    {
        var course = this._courseService.GetById(courseId);
        if (course == null)
        {
            return false;
        }

        var schedule = await this._db.Schedules
            .FirstOrDefaultAsync(s => s.Id == scheduleId)
            .ConfigureAwait(false);

        if (schedule == null)
        {
            return false;
        }

        if (TestSavedCourses.SavedCourses.Any(sc => sc.ScheduleId == scheduleId && sc.CourseId == courseId))
        {
            return false;
        }

        var scheduleCourse = new ScheduleCourse
        {
            ScheduleId = scheduleId,
            Schedule = schedule,
            CourseId = courseId,
            Course = course,
        };

        TestSavedCourses.SavedCourses.Add(scheduleCourse);
        return true;
    }

    public async Task<bool> RemoveCourseFromSchedule(int scheduleId, string courseId)
    {
        var scheduleCourse = TestSavedCourses.SavedCourses
            .FirstOrDefault(sc => sc.ScheduleId == scheduleId && sc.CourseId == courseId);

        if (scheduleCourse == null)
        {
            return false;
        }

        TestSavedCourses.SavedCourses.Remove(scheduleCourse);
        return true;
    }
}
