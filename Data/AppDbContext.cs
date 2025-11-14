using Microsoft.EntityFrameworkCore;
using DewHotel4.Data.Models;

namespace DewHotel4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships
            modelBuilder.Entity<Reservation>()
                        .HasOne(r => r.Employee)
                        .WithMany()
                        .HasForeignKey(r => r.EmployeeId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                        .HasOne(t => t.Reservation)
                        .WithMany()
                        .HasForeignKey(t => t.ReservationId)
                        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
