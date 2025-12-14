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
}
