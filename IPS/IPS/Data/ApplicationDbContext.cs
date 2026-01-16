using IPS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IPS.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Programme> Programmes { get; set; }
    public DbSet<User> UserProfiles { get; set; } = null!;

    public DbSet<LocalizedName> LocalizedName { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<Term> Terms { get; set; }

    public DbSet<ScheduleCourse> ScheduleCourses { get; set; }
    
    public DbSet<Note> Notes { get; set; }

    public DbSet<ProgrammeClass> ProgrammeClasses { get; set; } = null!;
    public DbSet<Requirement> Requirements { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        
        base.OnModelCreating(builder);

        builder.Entity<User>()
        .HasOne(u => u.Major)
        .WithMany()
        .HasForeignKey(u => u.MajorId)
        .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<User>()
            .ToTable("Users")
            .HasIndex(u => u.UserAuthId)
            .IsUnique();

        builder.Entity<Course>()
        .HasOne(c => c.Faculty)
        .WithMany()
        .HasForeignKey(c => c.FacultyId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Programme>()
        .HasOne(p => p.Faculty)
        .WithMany()
        .HasForeignKey(p => p.FacultyId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Term>()
            .Property(t => t.Name)
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Entity<Course>()
        .HasMany(c => c.Terms)
        .WithMany(t => t.Courses)
        .UsingEntity<Dictionary<string, object>>(
            "CourseTerms",
            j => j
                .HasOne<Term>()
                .WithMany()
                .HasForeignKey("TermId")
                .OnDelete(DeleteBehavior.Cascade),
            j => j
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Cascade),
            j =>
            {
                j.HasKey("CourseId", "TermId");
                j.ToTable("CourseTerms");
            });

        builder.Entity<LocalizedName>().HasData(
            new LocalizedName { Id = 10, En = "Computer Architecture", Pl = "Architektura komputerów"},
            new LocalizedName { Id = 11, En = "Calculus", Pl = "Analiza matematyczna"},
            new LocalizedName { Id = 12, En = "EITI", Pl = "EITI"}
        );

        builder.Entity<Faculty>().HasData(
            new Faculty { Id = "1" , NameId = 12 }
        );

        builder.Entity<Course>().HasData(
            new Course { Id = "CS101", NameId = 10, Ects = 6, FacultyId = "1", Active = true },
            new Course { Id = "CS102", NameId = 11, Ects = 5, FacultyId = "1", Active = true }
        );

        builder.Entity<Term>().HasData(
            new Term { Id = 5 ,Name = "2025Z" },
            new Term { Id = 6 ,Name = "2025L" }
        );

        builder.Entity("CourseTerms").HasData(
            new { CourseId = "CS101", TermId = 5 },
            new { CourseId = "CS102", TermId = 5 },
            new { CourseId = "CS102", TermId = 6 }
        );
        
        builder.Entity<Note>(entity =>
        {
            entity.ToTable("Notes", t =>
            {
                t.HasCheckConstraint("CK_Notes_Type", "\"Type\" IN ('Normal','Warning')");
            });

            entity.Property(n => n.Type)
                .HasColumnType("varchar(255)")
                .IsRequired()
                .HasDefaultValue("Normal");

            entity.Property(n => n.Value)
                .HasColumnType("varchar(255)")
                .IsRequired();
        });
        
        builder.Entity<ScheduleCourse>(entity =>
        {
            entity.ToTable("ScheduleCourses");

            entity.HasOne(sc => sc.Note)
                .WithMany(n => n.ScheduleCourses)
                .HasForeignKey(sc => sc.NoteId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
