using Microsoft.EntityFrameworkCore;
using TonySuccarBackendAssessment.Models;
using System;

namespace TonySuccarBackendAssessment.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tables
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Otp> Otps { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.ICNumber).IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email).IsUnique();

            // One-to-many relationship: User ↔ OTPs
            modelBuilder.Entity<Otp>()
                .HasOne(o => o.User)
                .WithMany(u => u.Otps)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Seed Data with static values ---
            var userId = Guid.Parse("11111111-1111-1111-1111-111111111111"); // static GUID

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = userId,
                    FullName = "Test User",
                    ICNumber = "IC123456",
                    Email = "testuser@example.com",
                    MobileNumber = "+12345678901",
                    PrivacyPolicyAccepted = true,
                    IsEmailVerified = true,
                    IsMobileVerified = true,
                    BiometricsEnabled = false,
                    CreatedAt = new DateTime(2025, 11, 28, 10, 0, 0), // static date
                    UpdatedAt = new DateTime(2025, 11, 28, 10, 0, 0)  // static date
                }
            );

            // Optional: Seed an OTP for this user
            var otpId = Guid.Parse("22222222-2222-2222-2222-222222222222"); // static GUID

            modelBuilder.Entity<Otp>().HasData(
                new Otp
                {
                    Id = otpId,
                    UserId = userId,
                    Code = "123456",
                    Type = Enums.OtpType.Email,
                    ExpiresAt = new DateTime(2025, 11, 28, 11, 0, 0), // static date
                    IsUsed = false,
                    Attempts = 0,
                    CreatedAt = new DateTime(2025, 11, 28, 10, 0, 0)
                }
            );
        }
    }
}
