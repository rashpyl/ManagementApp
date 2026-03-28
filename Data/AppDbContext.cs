using Microsoft.EntityFrameworkCore;
using ManagementSystemApp.Models;

namespace ManagementSystemApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Worker> Workers { get; set; }
    
    public DbSet<WorkLog> WorkLogs { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectWorker> ProjectWorkers { get; set; }

    public DbSet<Assignment> Assignments { get; set; } = default!;

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProjectWorker>()
            .HasOne(pw => pw.Worker)
            .WithMany() // You can use .WithMany(w => w.Allocations) if Worker has navigation property
            .HasForeignKey(pw => pw.WorkerId);

        modelBuilder.Entity<ProjectWorker>()
            .HasOne(pw => pw.Project)
            .WithMany(p => p.ProjectWorkers)
            .HasForeignKey(pw => pw.ProjectId);
        
        // ✅ Seed Workers
        modelBuilder.Entity<Worker>().HasData(
            new Worker { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Phone = "1234567890", Position = "Developer", Salary = 5000 },
            new Worker { Id = 2, Name = "Bob Smith", Email = "bob@example.com", Phone = "9876543210", Position = "Manager", Salary = 7000 },
            new Worker { Id = 3, Name = "Charlie Brown", Email = "charlie@example.com", Phone = "5551112222", Position = "Designer", Salary = 4500 }
        );

        // ✅ Seed Projects (now with Currency; LeaderId optional)
        modelBuilder.Entity<Project>().HasData(
            new Project { Id = 1, Name = "E-Commerce Website", Budget = 15000m, Currency = "CZK", Status = "Active",   LeaderId = 1 },
            new Project { Id = 2, Name = "Mobile App",          Budget = 20000m, Currency = "EUR", Status = "Planned", LeaderId = 2 },
            new Project { Id = 3, Name = "Internal CRM",        Budget = 10000m, Currency = "USD", Status = "Completed", LeaderId = 3 }
        );

        modelBuilder.Entity<Assignment>()
            .HasOne(t => t.ProjectWorker)
            .WithMany() // (or add List<AssignmentTask> Tasks to ProjectWorker if you prefer)
            .HasForeignKey(t => t.ProjectWorkerId)
            .OnDelete(DeleteBehavior.Cascade);
    }           
}
