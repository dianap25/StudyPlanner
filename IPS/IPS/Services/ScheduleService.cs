namespace IPS.Services;

using IPS.Data;
using IPS.Models;
using IPS.Models.Test;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

public class ScheduleService
{
    private readonly ApplicationDbContext _db;
    private readonly CourseService _courseService;

    public ScheduleService(ApplicationDbContext db, CourseService courseService)
    {
        this._db = db;
        this._courseService = courseService;
    }

    public async Task<int?> GetUserByAuthIdAsync(string authId)
    {
        return await _db.UserProfiles
            .Where(u => u.UserAuthId == authId)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<Schedule?> GetScheduleById(int scheduleId, int userId)
        {
            var schedule = await _db.Schedules
                .Include(s => s.ScheduleCourses)
                    .ThenInclude(sc => sc.Course)
                        .ThenInclude(c => c.Name)
                .Include(s => s.ScheduleCourses)
                    .ThenInclude(sc => sc.Course)
                        .ThenInclude(c => c.Faculty)
                            .ThenInclude(f => f.Name)
                .Include(s => s.ScheduleCourses)
                    .ThenInclude(sc => sc.Course)
                        .ThenInclude(c => c.Terms)
                .Include(s => s.ScheduleCourses)
                        .ThenInclude(n => n.Note)
                .FirstOrDefaultAsync(s => s.Id == scheduleId && s.UserId == userId);

            return schedule;
        }

    public async Task<bool> AddCourseToSchedule(int scheduleId, string courseId, int userId, int? parentScheduleId = null)
    {

        var course = await this._courseService.GetByIdAsync(courseId);
        if (course == null)
        {
            return false;
        }

        var schedule = await this._db.Schedules
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.UserId == userId)
            .ConfigureAwait(false);

        if (schedule == null)
        {
            return false;
        }

        var exists = await _db.ScheduleCourses
            .AnyAsync(sc => sc.ScheduleId == scheduleId && sc.CourseId == courseId);

        if (exists)
        {
            return false;
        }
        
        
        var scheduleCourse = new ScheduleCourse
        {
            ScheduleId = scheduleId,
            CourseId = courseId
        };
        
        //copy note if exist 
        if (parentScheduleId != null)
        {
            var sc = await _db.ScheduleCourses
                .Include(x => x.Note)
                .FirstOrDefaultAsync(x =>  x.ScheduleId == parentScheduleId && x.CourseId == courseId);
            
            if (sc != null && sc.Note != null)
            {
                Console.WriteLine();
                var newNote = new Note{
                    Type = sc.Note.Type,
                    Value = sc.Note.Value};
                await _db.Notes.AddAsync(newNote);
                scheduleCourse.Note = newNote;
            }
        }

        await _db.ScheduleCourses.AddAsync(scheduleCourse);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveCourseFromSchedule(int scheduleId, string courseId, int userId)
    {
        var isScheduleOwned = await this._db.Schedules
            .AnyAsync(s => s.Id == scheduleId && s.UserId == userId)
            .ConfigureAwait(false);
        if (!isScheduleOwned)
        {
            return false;
        }

        var scheduleCourse = await _db.ScheduleCourses
            .Include(x => x.Note)
            .FirstOrDefaultAsync(sc => sc.ScheduleId == scheduleId && sc.CourseId == courseId);

        if (scheduleCourse == null)
        {
            return false;
        }

        if (scheduleCourse.Note != null)
        {
            _db.Notes.Remove(scheduleCourse.Note);
            await _db.SaveChangesAsync();
        }

        _db.ScheduleCourses.Remove(scheduleCourse);
        await _db.SaveChangesAsync();
        return true;
    }
    

    public async Task<IEnumerable<string>> GetCourseIds(int scheduleId, int userId)
    {
        var schedule = await this._db.Schedules
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.UserId == userId)
            .ConfigureAwait(false);
        if (schedule == null)
        {
            return Enumerable.Empty<string>();
        }

        var addedCourseIds = await _db.ScheduleCourses
            .Where(sc => sc.ScheduleId == scheduleId)
            .Select(sc => sc.CourseId)
            .Distinct()
            .ToListAsync();

        return addedCourseIds;
    }
}
