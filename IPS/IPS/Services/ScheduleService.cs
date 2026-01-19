using IPS.Data;
using IPS.Models;
using IPS.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace IPS.Services;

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
            .AsNoTracking()
            .Where(s => s.Id == scheduleId && s.UserId == userId)
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.Name)
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.Course)
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.Terms)
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.Note)
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.ProgrammeClass)
            .AsSplitQuery()
            .FirstOrDefaultAsync();

        return schedule;
    }
    public async Task<List<ScheduleSummaryDto>> GetScheduleClassSummary(int scheduleId, int userId)
    {
        return await _db.ScheduleCourses
        .Where(sc =>
            sc.ScheduleId == scheduleId &&
            sc.Schedule.UserId == userId &&
            sc.CourseGroupId != null)
        .GroupBy(sc => new
        {
            sc.CourseGroupId,
            sc.ProgrammeClass!.Name
        })
        .Select(g => new ScheduleSummaryDto
        {
            ProgrammeClassId = g.Key.CourseGroupId!.Value,
            ProgrammeClassName = g.Key.Name,

            SumEcts = g.Sum(x => x.Course.Ects ?? 0f),

            RequiredEcts = _db.Requirements
                .Where(r =>
                    r.ScheduleId == scheduleId &&
                    r.ProgrammeClass.Id == g.Key.CourseGroupId)
                .Select(r => r.Ects ?? 0)
                .FirstOrDefault(),

            IsRequirementMet =
                g.Sum(x => x.Course.Ects) >=
                _db.Requirements
                    .Where(r =>
                        r.ScheduleId == scheduleId &&
                        r.ProgrammeClass.Id == g.Key.CourseGroupId)
                    .Select(r => r.Ects ?? 0)
                    .FirstOrDefault()
        })
        .ToListAsync();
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
                .FirstOrDefaultAsync(x => x.ScheduleId == parentScheduleId && x.CourseId == courseId);

            if (sc != null && sc.Note != null)
            {
                Console.WriteLine();
                var newNote = new Note
                {
                    Type = sc.Note.Type,
                    Value = sc.Note.Value
                };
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


    public async Task<bool> CopySchedule(int sourceScheduleId, int newScheduleId, int userId)
    {
        using var tx = await _db.Database.BeginTransactionAsync();

        var sourceProgrammeClasses = await _db.ProgrammeClasses
            .Where(pc => pc.UserId == userId)
            .Where(pc => _db.Requirements.Any(r =>
                r.ScheduleId == sourceScheduleId && r.ProgrammeClass.Id == pc.Id))
            .ToListAsync();

        var programmeClassMap = new Dictionary<int, int>();
        foreach (var pc in sourceProgrammeClasses)
        {
            var newPc = new ProgrammeClass
            {
                Name = pc.Name,
                UserId = userId
            };

            _db.ProgrammeClasses.Add(newPc);
            await _db.SaveChangesAsync();

            programmeClassMap[pc.Id] = newPc.Id;
        }

        var sourceRequirements = await _db.Requirements
            .Include(r => r.ProgrammeClass)
            .Where(r => r.ScheduleId == sourceScheduleId)
            .ToListAsync();

        var newRequirements = sourceRequirements.Select(r => new Requirement
        {
            ScheduleId = newScheduleId,
            Ects = r.Ects,
            ProgrammeClass = _db.ProgrammeClasses.Find(programmeClassMap[r.ProgrammeClass.Id])!
        }).ToList();

        await _db.Requirements.AddRangeAsync(newRequirements);

        var sourceCourses = await _db.ScheduleCourses
            .Where(sc => sc.Schedule.UserId == userId && sc.ScheduleId == sourceScheduleId)
            .Include(sc => sc.Note)
            .ToListAsync();

        var newScheduleCourses = sourceCourses.Select(sc => new ScheduleCourse
        {
            ScheduleId = newScheduleId,
            CourseId = sc.CourseId,
            Note = sc.Note != null ? new Note { Type = sc.Note.Type, Value = sc.Note.Value } : null,
            CourseGroupId = sc.CourseGroupId.HasValue ? programmeClassMap.GetValueOrDefault(sc.CourseGroupId.Value) : null,
        }).ToList();

        await _db.ScheduleCourses.AddRangeAsync(newScheduleCourses);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return true;
    }

    public async Task<bool> DeleteSchedule(int scheduleId, int userId)
    {
        using var tx = await _db.Database.BeginTransactionAsync();

        var schedule = await _db.Schedules
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.UserId == userId);

        if (schedule == null)
            return false;

        var scheduleCourses = await _db.ScheduleCourses
            .Where(sc => sc.Schedule.UserId == userId && sc.ScheduleId == scheduleId)
            .Include(sc => sc.Note)
            .ToListAsync();

        var notesToDelete = scheduleCourses.Where(sc => sc.Note != null).Select(sc => sc.Note!).ToList();
        _db.Notes.RemoveRange(notesToDelete);
        _db.ScheduleCourses.RemoveRange(scheduleCourses);

        var requirements = await _db.Requirements
            .Where(r => r.ScheduleId == scheduleId)
            .Include(r => r.ProgrammeClass)
            .ToListAsync();
        _db.Requirements.RemoveRange(requirements);

        var programmeClassIds = requirements
            .Select(r => r.ProgrammeClass.Id)
            .Distinct()
            .ToList();

        var programmeClassesToDelete = await _db.ProgrammeClasses
            .Where(pc =>
                programmeClassIds.Contains(pc.Id) &&
                pc.UserId == userId)
            .ToListAsync();

        _db.ProgrammeClasses.RemoveRange(programmeClassesToDelete);

        _db.Schedules.Remove(schedule);

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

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


    public async Task<Schedule?> GetScheduleWithRequirementsAsync(int scheduleId, int userId)
    {
        return await _db.Schedules
            .Where(s => s.Id == scheduleId)
            .Include(s => s.Requirements)
                .ThenInclude(r => r.ProgrammeClass)
            .FirstOrDefaultAsync();
    }


    public async Task UpdateRequirementsAsync(int scheduleId, int userId, Collection<RequirementInput> requirements)
    {
        var schedule = await this.GetScheduleWithRequirementsAsync(scheduleId, userId).ConfigureAwait(false);

        if (schedule == null) return;

        var currRequirements = schedule.Requirements;
        var newRequirements = new List<Requirement>();
        if(requirements != null){
            foreach (var r in requirements)
            {
                var progClass = await _db.ProgrammeClasses
                    .FirstOrDefaultAsync(c => c.UserId == userId && c.Name == r.ClassName);

                if (progClass == null)
                {
                    progClass = new ProgrammeClass
                    {
                        Name = r.ClassName,
                        UserId = userId
                    };
                    _db.ProgrammeClasses.Add(progClass);
                    await _db.SaveChangesAsync();
                }

                var existingReq = currRequirements.FirstOrDefault(er => er.ProgrammeClass.Id == progClass.Id);

                if (existingReq != null)
                {
                    existingReq.Ects = r.Ects;
                    newRequirements.Add(existingReq);
                }
                else
                {
                    var req = new Requirement
                    {
                        ScheduleId = scheduleId,
                        ProgrammeClass = progClass,
                        Ects = r.Ects
                    };
                    newRequirements.Add(req);
                    _db.Requirements.Add(req);
                }
            }
        }

        var toRemove = currRequirements
            .Where(er => !newRequirements.Any(nr => nr.Id == er.Id))
            .ToList();

        var programmeClassesToCheck = toRemove
            .Select(r => r.ProgrammeClass)
            .Distinct()
            .ToList();

        if (toRemove.Count != 0)
        {
            _db.Requirements.RemoveRange(toRemove);
            await _db.SaveChangesAsync();
        }

        foreach (var prog in programmeClassesToCheck)
        {
            var stillUsed = await _db.Requirements
                .AnyAsync(r => r.ProgrammeClass.Id == prog.Id);

            if (!stillUsed)
            {
                _db.ProgrammeClasses.Remove(prog);
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task CopyRequirementsAsync(int scheduleId, int userId, Collection<RequirementInput> requirements)
    {
        var schedule = await this.GetScheduleWithRequirementsAsync(scheduleId, userId).ConfigureAwait(false);

        if (schedule == null) return;

        var currRequirements = schedule.Requirements;
        var newRequirements = new List<Requirement>();
        if(requirements != null){
            foreach (var r in requirements)
            {
                var progClass = await _db.ProgrammeClasses
                    .FirstOrDefaultAsync(c => c.UserId == userId && c.Name == r.ClassName);

                if (progClass == null)
                {
                    progClass = new ProgrammeClass
                    {
                        Name = r.ClassName,
                        UserId = userId
                    };
                    _db.ProgrammeClasses.Add(progClass);
                    await _db.SaveChangesAsync();
                }

                var existingReq = currRequirements.FirstOrDefault(er => er.ProgrammeClass.Id == progClass.Id);

                if (existingReq != null)
                {
                    existingReq.Ects = r.Ects;
                    newRequirements.Add(existingReq);
                }
                else
                {
                    var req = new Requirement
                    {
                        ScheduleId = scheduleId,
                        ProgrammeClass = progClass,
                        Ects = r.Ects
                    };
                    newRequirements.Add(req);
                    _db.Requirements.Add(req);
                }
            }
        }
        await _db.SaveChangesAsync();
    }

    public async Task<List<BrowseScheduleDto>> GetSimilarSchedules(int scheduleId, int userId)
    {
        var currSchedule = await _db.Schedules
            .Where(s => s.Id == scheduleId && s.UserId == userId)
            .Include(s => s.User)
            .FirstOrDefaultAsync();
       

        if (currSchedule == null) return new List<BrowseScheduleDto>();

        var schedules = await _db.Schedules
            .Where(s =>
                s.Id != scheduleId &&
                s.User.MajorId == currSchedule.User.MajorId &&
                s.SemesterNumber == currSchedule.SemesterNumber)
            .Select(s => new BrowseScheduleDto {
                Id = s.Id,
                Username = s.User.Name,
                Name = s.Name,
                DateCreated = s.DateCreated,
            })
            .ToListAsync();

        return schedules;
    }

}
