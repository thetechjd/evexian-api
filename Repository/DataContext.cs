using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using api.Models;

namespace api.Repository;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Receipt> Receipts { get; set; }
    public DbSet<Record> Records {get; set;}

    public DbSet<Tag> Tags {get; set;}

    public DbSet<Folder> Folders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Ensure Identity configurations are applied
       

    // Map the IdentityUser table to "Users"
    modelBuilder.Entity<User>(b =>
    {
        b.ToTable("Users");
    });

        // Normalize table names to lowercase
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
    {
        entity.SetTableName(entity.GetTableName().ToLowerInvariant());

        foreach (var property in entity.GetProperties())
        {
            property.SetColumnName(property.GetColumnName().ToLowerInvariant());
        }
    }

      // 🧾 Receipt - User (One-to-Many)
        modelBuilder.Entity<Receipt>()
            .HasOne(r => r.User)
            .WithMany(u => u.Receipts)
            .HasForeignKey(r => r.UserId);

        // 📄 Record - User (One-to-Many)
        modelBuilder.Entity<Record>()
            .HasOne(r => r.User)
            .WithMany(u => u.Records)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 🏷 Record - Tag (Many-to-Many)
        modelBuilder.Entity<Record>()
            .HasMany(r => r.Tags)
            .WithMany(t => t.Records)
            .UsingEntity<Dictionary<string, object>>(
                "RecordTag",
                r => r.HasOne<Tag>().WithMany().HasForeignKey("TagId"),
                t => t.HasOne<Record>().WithMany().HasForeignKey("RecordId")
            );

        // 🗂 Folder - User (One-to-Many)
        modelBuilder.Entity<Folder>()
            .HasOne(f => f.User)
            .WithMany(u => u.Folders)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 📄 Record - Folder (One-to-Many)
        modelBuilder.Entity<Record>()
            .HasOne(r => r.Folder)
            .WithMany(f => f.Records)
            .HasForeignKey(r => r.FolderId)
            .OnDelete(DeleteBehavior.SetNull); // records persist if folder is deleted
    }

    
}
