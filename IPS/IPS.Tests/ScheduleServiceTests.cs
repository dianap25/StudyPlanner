using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPS.Data;
using IPS.Models;
using IPS.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ScheduleServiceTests
{
    private ApplicationDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var ctx = new ApplicationDbContext(options);
        
        ctx.Set<ScheduleCourse>().RemoveRange(ctx.Set<ScheduleCourse>());
        ctx.Set<Note>().RemoveRange(ctx.Set<Note>());
        ctx.Set<Schedule>().RemoveRange(ctx.Set<Schedule>());
        ctx.Set<User>().RemoveRange(ctx.Set<User>());

        ctx.Set<Course>().RemoveRange(ctx.Set<Course>());
        ctx.Set<Term>().RemoveRange(ctx.Set<Term>());
        ctx.Set<Faculty>().RemoveRange(ctx.Set<Faculty>());
        ctx.Set<LocalizedName>().RemoveRange(ctx.Set<LocalizedName>());

        ctx.SaveChanges();

        SeedCoreData(ctx);
        return ctx;
    }

    private static LocalizedName Ln(string pl, string en)
        => new LocalizedName { Pl = pl, En = en };

    private void SeedCoreData(ApplicationDbContext ctx)
    {
        var t2025Z = new Term { Name = "2025Z" };
        var t2025L = new Term { Name = "2025L" };
        ctx.AddRange(t2025Z, t2025L);
        
        var fName = Ln("EITI", "EITI");
        var f1 = new Faculty { Id = "1", Name = fName, NameId = fName.Id };
        ctx.AddRange(fName, f1);
        
        var nCs101 = Ln("Programowanie 1", "Programming 1");
        var nCs102 = Ln("Algorytmy", "Algorithms");
        ctx.AddRange(nCs101, nCs102);

        ctx.SaveChanges();
        
        var cs101 = new Course
        {
            Id = "CS101",
            Name = nCs101,
            NameId = nCs101.Id,
            FacultyId = "1",
            Faculty = f1,
            Ects = 6,
            Active = true,
            Terms = new List<Term> { t2025Z }
        };

        var cs102 = new Course
        {
            Id = "CS102",
            Name = nCs102,
            NameId = nCs102.Id,
            FacultyId = "1",
            Faculty = f1,
            Ects = 5,
            Active = true,
            Terms = new List<Term> { t2025L }
        };

        ctx.AddRange(cs101, cs102);
        ctx.SaveChanges();
    }

    private static void SeedUser(ApplicationDbContext ctx, int userId, string authId)
    {
        ctx.UserProfiles.Add(new User
        {
            Id = userId,
            Name = $"User {userId}",
            UserAuthId = authId,
            SemesterNumber = 1
        });
    }

    private static void SeedSchedule(ApplicationDbContext ctx, int scheduleId, int userId)
    {
        ctx.Schedules.Add(new Schedule
        {
            Id = scheduleId,
            UserId = userId,
            Name = $"S{scheduleId}",
            SemesterNumber = 1
        });
    }

    [Fact]
    public async Task GetUserByAuthIdAsync_ReturnsUserId_WhenExists()
    {
        using var ctx = CreateContext(nameof(GetUserByAuthIdAsync_ReturnsUserId_WhenExists));
        SeedUser(ctx, userId: 1, authId: "auth-1");
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var id = await service.GetUserByAuthIdAsync("auth-1");

        Assert.Equal(1, id);
    }

    [Fact]
    public async Task GetUserByAuthIdAsync_ReturnsNull_WhenNotExists()
    {
        using var ctx = CreateContext(nameof(GetUserByAuthIdAsync_ReturnsNull_WhenNotExists));
        var service = new ScheduleService(ctx, new CourseService(ctx));

        var id = await service.GetUserByAuthIdAsync("missing");

        Assert.Null(id);
    }

    [Fact]
    public async Task GetCourseIds_ReturnsEmpty_WhenScheduleNotOwnedOrMissing()
    {
        using var ctx = CreateContext(nameof(GetCourseIds_ReturnsEmpty_WhenScheduleNotOwnedOrMissing));
        SeedUser(ctx, userId: 1, authId: "a1");
        SeedSchedule(ctx, scheduleId: 10, userId: 1);
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var idsWrongUser = await service.GetCourseIds(scheduleId: 10, userId: 999);
        var idsMissingSchedule = await service.GetCourseIds(scheduleId: 999, userId: 1);

        Assert.Empty(idsWrongUser);
        Assert.Empty(idsMissingSchedule);
    }

    [Fact]
    public async Task GetCourseIds_ReturnsDistinctIds_WhenScheduleOwned()
    {
        using var ctx = CreateContext(nameof(GetCourseIds_ReturnsDistinctIds_WhenScheduleOwned));
        SeedUser(ctx, userId: 1, authId: "a1");
        SeedSchedule(ctx, scheduleId: 10, userId: 1);
        
        ctx.ScheduleCourses.AddRange(
            new ScheduleCourse { ScheduleId = 10, CourseId = "CS101" },
            new ScheduleCourse { ScheduleId = 10, CourseId = "CS101" },
            new ScheduleCourse { ScheduleId = 10, CourseId = "CS102" }
        );

        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ids = (await service.GetCourseIds(scheduleId: 10, userId: 1)).ToList();

        Assert.Equal(2, ids.Count);
        Assert.Contains("CS101", ids);
        Assert.Contains("CS102", ids);
    }

    [Fact]
    public async Task AddCourseToSchedule_ReturnsFalse_WhenCourseDoesNotExist()
    {
        using var ctx = CreateContext(nameof(AddCourseToSchedule_ReturnsFalse_WhenCourseDoesNotExist));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, 10, 1);
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.AddCourseToSchedule(scheduleId: 10, courseId: "NOPE", userId: 1);

        Assert.False(ok);
        Assert.Empty(ctx.ScheduleCourses);
    }

    [Fact]
    public async Task AddCourseToSchedule_ReturnsFalse_WhenScheduleNotOwnedOrMissing()
    {
        using var ctx = CreateContext(nameof(AddCourseToSchedule_ReturnsFalse_WhenScheduleNotOwnedOrMissing));
        SeedUser(ctx, 1, "a1");
        
        SeedSchedule(ctx, 10, userId: 2);

        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.AddCourseToSchedule(scheduleId: 10, courseId: "CS101", userId: 1);

        Assert.False(ok);
        Assert.Empty(ctx.ScheduleCourses);
    }

    [Fact]
    public async Task AddCourseToSchedule_ReturnsFalse_WhenAlreadyExists()
    {
        using var ctx = CreateContext(nameof(AddCourseToSchedule_ReturnsFalse_WhenAlreadyExists));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, 10, 1);

        ctx.ScheduleCourses.Add(new ScheduleCourse { ScheduleId = 10, CourseId = "CS101" });
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.AddCourseToSchedule(scheduleId: 10, courseId: "CS101", userId: 1);

        Assert.False(ok);
        Assert.Single(ctx.ScheduleCourses);
    }

    [Fact]
    public async Task AddCourseToSchedule_AddsScheduleCourse_WhenValid()
    {
        using var ctx = CreateContext(nameof(AddCourseToSchedule_AddsScheduleCourse_WhenValid));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, 10, 1);
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.AddCourseToSchedule(scheduleId: 10, courseId: "CS101", userId: 1);

        Assert.True(ok);

        var sc = await ctx.ScheduleCourses.FirstOrDefaultAsync(x => x.ScheduleId == 10 && x.CourseId == "CS101");
        Assert.NotNull(sc);
    }

    [Fact]
    public async Task AddCourseToSchedule_CopiesNote_FromParentSchedule_WhenParentProvidedAndNoteExists()
    {
        using var ctx = CreateContext(nameof(AddCourseToSchedule_CopiesNote_FromParentSchedule_WhenParentProvidedAndNoteExists));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, scheduleId: 10, userId: 1);
        SeedSchedule(ctx, scheduleId: 11, userId: 1);

        var parentNote = new Note { Type = "Normal", Value = "Keep an eye" };
        ctx.Notes.Add(parentNote);

        ctx.ScheduleCourses.Add(new ScheduleCourse
        {
            ScheduleId = 10,
            CourseId = "CS101",
            Note = parentNote
        });

        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.AddCourseToSchedule(scheduleId: 11, courseId: "CS101", userId: 1, parentScheduleId: 10);

        Assert.True(ok);

        var childSc = await ctx.ScheduleCourses
            .Include(x => x.Note)
            .FirstOrDefaultAsync(x => x.ScheduleId == 11 && x.CourseId == "CS101");

        Assert.NotNull(childSc);
        Assert.NotNull(childSc!.Note);
        
        Assert.NotEqual(parentNote.Id, childSc.Note!.Id);
        Assert.Equal("Normal", childSc.Note.Type);
        Assert.Equal("Keep an eye", childSc.Note.Value);
    }

    [Fact]
    public async Task RemoveCourseFromSchedule_ReturnsFalse_WhenScheduleNotOwned()
    {
        using var ctx = CreateContext(nameof(RemoveCourseFromSchedule_ReturnsFalse_WhenScheduleNotOwned));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, scheduleId: 10, userId: 2);

        ctx.ScheduleCourses.Add(new ScheduleCourse { ScheduleId = 10, CourseId = "CS101" });
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.RemoveCourseFromSchedule(scheduleId: 10, courseId: "CS101", userId: 1);

        Assert.False(ok);
        Assert.Single(ctx.ScheduleCourses);
    }

    [Fact]
    public async Task RemoveCourseFromSchedule_ReturnsFalse_WhenScheduleCourseMissing()
    {
        using var ctx = CreateContext(nameof(RemoveCourseFromSchedule_ReturnsFalse_WhenScheduleCourseMissing));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, 10, 1);
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.RemoveCourseFromSchedule(scheduleId: 10, courseId: "CS101", userId: 1);

        Assert.False(ok);
    }

    [Fact]
    public async Task RemoveCourseFromSchedule_RemovesScheduleCourse_AndDeletesNote_WhenNoteExists()
    {
        using var ctx = CreateContext(nameof(RemoveCourseFromSchedule_RemovesScheduleCourse_AndDeletesNote_WhenNoteExists));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, 10, 1);

        var note = new Note { Type = "Warning", Value = "Hard" };
        ctx.Notes.Add(note);

        ctx.ScheduleCourses.Add(new ScheduleCourse
        {
            ScheduleId = 10,
            CourseId = "CS101",
            Note = note
        });

        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var ok = await service.RemoveCourseFromSchedule(scheduleId: 10, courseId: "CS101", userId: 1);

        Assert.True(ok);

        Assert.Empty(ctx.ScheduleCourses);
        Assert.Empty(ctx.Notes);
    }

    [Fact]
    public async Task GetScheduleById_ReturnsScheduleWithIncludedGraph_WhenExists()
    {
        using var ctx = CreateContext(nameof(GetScheduleById_ReturnsScheduleWithIncludedGraph_WhenExists));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, scheduleId: 10, userId: 1);

        var note = new Note { Type = "Normal", Value = "Note" };
        ctx.Notes.Add(note);

        ctx.ScheduleCourses.Add(new ScheduleCourse
        {
            ScheduleId = 10,
            CourseId = "CS101",
            Note = note
        });

        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var schedule = await service.GetScheduleById(scheduleId: 10, userId: 1);

        Assert.NotNull(schedule);
        Assert.Equal(10, schedule.Id);
        Assert.NotNull(schedule.ScheduleCourses);
        Assert.Single(schedule.ScheduleCourses);

        var sc = schedule.ScheduleCourses.First();
        Assert.Equal("CS101", sc.CourseId);
        Assert.NotNull(sc.Course);
        
        Assert.NotNull(sc.Course.Name);
        Assert.NotNull(sc.Course.Faculty);
        Assert.NotNull(sc.Course.Faculty!.Name);
        Assert.NotNull(sc.Course.Terms);
    }

    [Fact]
    public async Task GetScheduleById_ReturnsNull_WhenNotOwnedOrMissing()
    {
        using var ctx = CreateContext(nameof(GetScheduleById_ReturnsNull_WhenNotOwnedOrMissing));
        SeedUser(ctx, 1, "a1");
        SeedSchedule(ctx, scheduleId: 10, userId: 2);
        await ctx.SaveChangesAsync();

        var service = new ScheduleService(ctx, new CourseService(ctx));

        var schedule = await service.GetScheduleById(scheduleId: 10, userId: 1);

        Assert.Null(schedule);
    }
}
