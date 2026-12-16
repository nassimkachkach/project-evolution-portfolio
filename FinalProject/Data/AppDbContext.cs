using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FinalProject.Data;

// The EF Core "unit of work". It replaces Database.cs + schema.sql from Milestones 04-05:
// the tables are now described in C# and created by a migration (see Data/Migrations).
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // All DateTime values are saved in UTC. SQL Server does not store the "kind" of a date,
    // so when reading we mark them as UTC again (then the JSON shows the "Z" at the end).
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    private class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(toDb => toDb, fromDb => DateTime.SpecifyKind(fromDb, DateTimeKind.Utc))
        {
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("Users");
            user.HasKey(u => u.Id);
            user.Property(u => u.Username).HasMaxLength(20).IsRequired();
            user.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            user.Property(u => u.Role).HasMaxLength(20).IsRequired();

            // Same rule as the UNIQUE constraint in Milestone 04.
            // SQL Server compares text case-insensitively, so "Alice" = "alice".
            user.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Category>(category =>
        {
            category.ToTable("Categories");
            category.HasKey(c => c.Id);
            category.Property(c => c.Name).HasMaxLength(50).IsRequired();

            // One user can not have two categories with the same name.
            category.HasIndex(c => new { c.UserId, c.Name }).IsUnique();

            // Relationship: User 1 ---< * Category. Deleting a user deletes their categories.
            category.HasOne(c => c.User)
                .WithMany(u => u.Categories)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskItem>(task =>
        {
            // CHECK constraint, like in the SQLite schema of Milestone 04.
            task.ToTable("Tasks", table =>
                table.HasCheckConstraint("CK_Tasks_Priority", "[Priority] BETWEEN 1 AND 3"));

            task.HasKey(t => t.Id);
            task.Property(t => t.Title).HasMaxLength(100).IsRequired();
            task.Property(t => t.Description).HasMaxLength(500).IsRequired();
            task.Property(t => t.Priority).HasConversion<int>();

            // Relationship: User 1 ---< * Task. Deleting a user deletes their tasks.
            task.HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship: Category 1 ---< * Task (optional).
            // NoAction because SQL Server does not allow two cascade paths
            // (User -> Tasks and User -> Categories -> Tasks). When a category is deleted,
            // CategoryService first moves its tasks to "no category".
            task.HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            // Tasks are almost always loaded "for one user", often filtered by IsDone.
            task.HasIndex(t => new { t.UserId, t.IsDone });
        });
    }
}
