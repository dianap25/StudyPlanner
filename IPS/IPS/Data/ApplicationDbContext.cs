namespace IPS.Data;

using IPS.Models;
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
        .HasOne(u => u.Major)
        .WithMany()
        .HasForeignKey(u => u.MajorId)
        .OnDelete(DeleteBehavior.SetNull);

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
    }
}
