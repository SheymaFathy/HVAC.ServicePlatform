using HVAC.ServicePlatform.Entities;
using Microsoft.EntityFrameworkCore;

namespace HVAC.ServicePlatform.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users => Set<User>();
        public DbSet<Engineer> Engineers => Set<Engineer>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUser(modelBuilder);
            ConfigureEngineer(modelBuilder);
            ConfigureService(modelBuilder);
            ConfigureServiceRequest(modelBuilder);
            ConfigureReview(modelBuilder);
            ConfigureNotification(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.Phone)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(u => u.PasswordHash)
                    .IsRequired();

                entity.Property(u => u.Role)
                    .IsRequired();
            });
        }

        private void ConfigureEngineer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Engineer>(entity =>
            {
                entity.Property(e => e.City)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Specialization)
                    .IsRequired()
                    .HasMaxLength(100);

                // User ↔ Engineer (1 : 1)
                entity.HasOne(e => e.User)
                    .WithOne(u => u.Engineer)
                    .HasForeignKey<Engineer>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });
        }

        private void ConfigureService(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Service>(entity =>
            {
                entity.Property(s => s.Code)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(s => s.Code)
                    .IsUnique();

                entity.Property(s => s.NameAr)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(s => s.NameEn)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(s => s.BasePrice)
                    .HasPrecision(10, 2)
                    .IsRequired();
            });
        }

        private void ConfigureServiceRequest(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ServiceRequest>(entity =>
            {
                // Customer ServiceRequest
                entity.HasOne(r => r.Customer)
                    .WithMany(u => u.CustomerServiceRequests)
                    .HasForeignKey(r => r.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Engineer ServiceRequest
                entity.HasOne(r => r.Engineer)
                    .WithMany(e => e.ServiceRequests)
                    .HasForeignKey(r => r.EngineerId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Service ServiceRequest
                entity.HasOne(r => r.Service)
                    .WithMany(s => s.ServiceRequests)
                    .HasForeignKey(r => r.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Decimal precision
                entity.Property(r => r.EstimatedPrice)
                    .HasPrecision(10, 2)
                    .IsRequired();

                entity.Property(r => r.FinalPrice)
                    .HasPrecision(10, 2);

                entity.Property(r => r.Status)
                    .IsRequired();

                entity.Property(r => r.PreferredDateTime)
                    .IsRequired();
            });
        }


        private void ConfigureReview(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Review>(entity =>
            {
                entity.Property(r => r.Rating)
                    .IsRequired();

                entity.HasOne(r => r.ServiceRequest)
                    .WithOne(sr => sr.Review)
                    .HasForeignKey<Review>(r => r.ServiceRequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Engineer)
                    .WithMany()
                    .HasForeignKey(r => r.EngineerId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(r => r.Customer)
                    .WithMany()
                    .HasForeignKey(r => r.CustomerId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }

        private void ConfigureNotification(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(n => n.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(n => n.Message)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.HasOne(n => n.User)
                    .WithMany()
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(n => n.ServiceRequest)
                    .WithMany()
                    .HasForeignKey(n => n.ServiceRequestId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
