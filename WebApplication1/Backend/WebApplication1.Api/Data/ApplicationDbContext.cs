using Microsoft.EntityFrameworkCore;
using WebApplication1.Api.Models.Entities;

namespace WebApplication1.Api.Data;

/// <summary>
/// Database context for the maintenance application
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }
    
    // DbSets for entities
    public DbSet<User> Users { get; set; }
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply entity configurations
        modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
        modelBuilder.ApplyConfiguration(new MaintenanceRequestEntityConfiguration());
        modelBuilder.ApplyConfiguration(new NotificationEntityConfiguration());
        
        // Configure global query filters for soft delete
        modelBuilder.Entity<User>().HasQueryFilter(u => u.IsActive);
        modelBuilder.Entity<MaintenanceRequest>().HasQueryFilter(r => r.IsActive);
        modelBuilder.Entity<Notification>().HasQueryFilter(n => n.IsActive);
        
        // Seed data
        SeedData(modelBuilder);
    }
    
    private void SeedData(ModelBuilder modelBuilder)
    {
        // Create default admin user (password: Admin@123)
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            FullName = "System Administrator",
            Email = "admin@maintenance.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        });
        
        // Create default categories
        modelBuilder.Entity<MaintenanceRequest>().HasData(
            new MaintenanceRequest
            {
                Id = 1,
                UserId = 1,
                Title = "Sample Request - Lighting Issue",
                Description = "Sample maintenance request for demonstration purposes",
                Category = RequestCategory.Electrical,
                Priority = RequestPriority.Medium,
                Status = RequestStatus.Pending,
                Location = "Building A, Room 101",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            }
        );
    }
}

/// <summary>
/// Entity configuration for User
/// </summary>
public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(u => u.Id);
        
        builder.HasIndex(u => u.Email).IsUnique();
        
        builder.Property(u => u.FullName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(u => u.Role)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(UserRole.User);
        
        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(20);
        
        builder.Property(u => u.Address)
            .HasMaxLength(500);
        
        // Relationships
        builder.HasMany(u => u.MaintenanceRequests)
            .WithOne(r => r.User)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>
/// Entity configuration for MaintenanceRequest
/// </summary>
public class MaintenanceRequestEntityConfiguration : IEntityTypeConfiguration<MaintenanceRequest>
{
    public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
    {
        builder.ToTable("MaintenanceRequests");
        
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Title)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(r => r.Description)
            .IsRequired()
            .HasColumnType("TEXT");
        
        builder.Property(r => r.Category)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(r => r.Priority)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(RequestPriority.Medium);
        
        builder.Property(r => r.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(RequestStatus.Pending);
        
        builder.Property(r => r.Location)
            .HasMaxLength(255);
        
        builder.Property(r => r.ImageUrl)
            .HasMaxLength(500);
        
        builder.Property(r => r.Notes)
            .HasMaxLength(1000);
        
        builder.Property(r => r.Feedback)
            .HasMaxLength(1000);
        
        // Relationships
        builder.HasOne(r => r.User)
            .WithMany(u => u.MaintenanceRequests)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(r => r.AssignedToUser)
            .WithMany()
            .HasForeignKey(r => r.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasOne(r => r)
            .WithMany()
            .HasForeignKey(r => r.MaintenanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes for common queries
        builder.HasIndex(r => r.UserId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.Priority);
        builder.HasIndex(r => r.Category);
        builder.HasIndex(r => r.CreatedAt);
    }
}

/// <summary>
/// Entity configuration for Notification
/// </summary>
public class NotificationEntityConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        
        builder.HasKey(n => n.Id);
        
        builder.Property(n => n.Subject)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(n => n.Message)
            .IsRequired()
            .HasColumnType("TEXT");
        
        builder.Property(n => n.Channel)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue(NotificationChannel.Telegram);
        
        builder.Property(n => n.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(NotificationStatus.Pending);
        
        builder.Property(n => n.Recipient)
            .HasMaxLength(500);
        
        builder.Property(n => n.ErrorMessage)
            .HasMaxLength(1000);
        
        builder.Property(n => n.ExternalId)
            .HasMaxLength(100);
        
        // Relationships
        builder.HasOne(n => n.MaintenanceRequest)
            .WithMany()
            .HasForeignKey(n => n.MaintenanceRequestId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Indexes
        builder.HasIndex(n => n.MaintenanceRequestId);
        builder.HasIndex(n => n.UserId);
        builder.HasIndex(n => n.Status);
        builder.HasIndex(n => n.Channel);
    }
}

