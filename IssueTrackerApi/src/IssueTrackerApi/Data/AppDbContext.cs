using IssueTrackerApi.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Attachment> Attachments => Set<Attachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- User ----
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(50);
            entity.Property(u => u.Email).HasMaxLength(256);
        });

        // ---- Issue ----
        modelBuilder.Entity<Issue>(entity =>
        {
            // Sargable filters on Status/Priority are common in the issue list —
            // index them since that's the highest-traffic read path.
            entity.HasIndex(i => i.Status);
            entity.HasIndex(i => i.Priority);
            entity.HasIndex(i => i.AssigneeId);

            entity.HasOne(i => i.Reporter)
                  .WithMany(u => u.ReportedIssues)
                  .HasForeignKey(i => i.ReporterId)
                  .OnDelete(DeleteBehavior.Restrict); // don't cascade-delete a user's reported issues

            entity.HasOne(i => i.Assignee)
                  .WithMany(u => u.AssignedIssues)
                  .HasForeignKey(i => i.AssigneeId)
                  .OnDelete(DeleteBehavior.SetNull); // unassign instead of deleting the issue
        });

        // ---- Comment ----
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasIndex(c => c.IssueId);

            entity.HasOne(c => c.Issue)
                  .WithMany(i => i.Comments)
                  .HasForeignKey(c => c.IssueId)
                  .OnDelete(DeleteBehavior.Cascade); // deleting an issue removes its comments

            entity.HasOne(c => c.User)
                  .WithMany(u => u.Comments)
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Attachment ----
        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.HasOne(a => a.Issue)
                  .WithMany(i => i.Attachments)
                  .HasForeignKey(a => a.IssueId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is IAuditableEntity && (
                    e.State == EntityState.Added 
                    || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            var auditable = (IAuditableEntity)entityEntry.Entity;
            
            if (entityEntry.State == EntityState.Added)
            {
                auditable.CreatedAt = DateTime.UtcNow;
            }
            else if (entityEntry.State == EntityState.Modified)
            {
                auditable.UpdatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
