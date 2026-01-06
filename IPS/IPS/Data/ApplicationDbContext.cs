namespace IPS.Data;

using IPS.Models;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Programme> Programmes { get; set; }
    public DbSet<User> Users { get; set; }

    public DbSet<LocalizedName> LocalizedName { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<Term> Terms { get; set; }

    public DbSet<ScheduleCourse> ScheduleCourses { get; set; }
    
    public DbSet<Note> Notes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
        .HasOne(u => u.Major)
        .WithMany()
        .HasForeignKey(u => u.MajorId)
        .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserAuthId)
            .IsUnique();

        modelBuilder.Entity<Course>()
        .HasOne(c => c.Faculty)
        .WithMany()
        .HasForeignKey(c => c.FacultyId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Programme>()
        .HasOne(p => p.Faculty)
        .WithMany()
        .HasForeignKey(p => p.FacultyId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Term>()
            .Property(t => t.Name)
            .HasColumnType("varchar(20)")
            .IsRequired();

        modelBuilder.Entity<Course>()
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

        modelBuilder.Entity<LocalizedName>().HasData(
            new LocalizedName { Id = 10, En = "Computer Architecture", Pl = "Architektura komputerów"},
            new LocalizedName { Id = 11, En = "Calculus", Pl = "Analiza matematyczna"},
            new LocalizedName { Id = 12, En = "EITI", Pl = "EITI"}
        );

        modelBuilder.Entity<Faculty>().HasData(
            new Faculty { Id = "1" , NameId = 12 }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = "CS101", NameId = 10, ECTS = 6, FacultyId = "1", Active = true },
            new Course { Id = "CS102", NameId = 11, ECTS = 5, FacultyId = "1", Active = true }
        );

        modelBuilder.Entity<Term>().HasData(
            new Term { Id = 5 ,Name = "2025Z" },
            new Term { Id = 6 ,Name = "2025L" }
        );

        modelBuilder.Entity("CourseTerms").HasData(
            new { CourseId = "CS101", TermId = 5 },
            new { CourseId = "CS102", TermId = 5 },
            new { CourseId = "CS102", TermId = 6 }
        );
        
        modelBuilder.Entity<Note>(entity =>
        {
            entity.ToTable("Notes");

            entity.Property(n => n.Type)
                .HasColumnType("varchar(255)")
                .IsRequired()
                .HasDefaultValue("Normal");

            entity.Property(n => n.Value)
                .HasColumnType("varchar(255)")
                .IsRequired();
            
            entity.HasCheckConstraint("CK_Notes_Type", "\"Type\" IN ('Normal','Warning')");
        });
        
        modelBuilder.Entity<ScheduleCourse>(entity =>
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
