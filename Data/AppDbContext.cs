using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<StaffItem> StaffItems => Set<StaffItem>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<ReservationPreOrderItem> ReservationPreOrderItems => Set<ReservationPreOrderItem>();
        public DbSet<SystemSettings> SystemSettings => Set<SystemSettings>();
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Reservation>()
                .HasMany(r => r.PreOrderItems)
                .WithOne(p => p.Reservation!)
                .HasForeignKey(p => p.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.UserAccount)
                .WithMany()
                .HasForeignKey(r => r.UserAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<UserAccount>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Reservation>()
                .Property(r => r.DepositAmount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<UserAccount>()
                .Property(u => u.TotalSpent).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<SystemSettings>()
                .Property(s => s.DepositPerGuest).HasColumnType("decimal(18,2)");
        }
    }
}
