using APBD10.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD10.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<AppUser> AppUsers => Set<AppUser>();

    public DbSet<UserNote> UserNotes => Set<UserNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Email).UseCollation("NOCASE");
            entity.Property(user => user.Role).HasMaxLength(32);
            entity.Property(user => user.CreatedAt).IsRequired();
            entity.Property(user => user.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<UserNote>(entity =>
        {
            entity.Property(note => note.Title).HasMaxLength(120);
            entity.Property(note => note.Content).HasMaxLength(2000);
            entity.Property(note => note.CreatedAt).IsRequired();

            entity.HasOne(note => note.AppUser)
                .WithMany(user => user.Notes)
                .HasForeignKey(note => note.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
