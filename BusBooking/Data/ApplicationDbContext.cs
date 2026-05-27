using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BusBooking.Models;

namespace BusBooking.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bus> Buses { get; set; }
        public DbSet<BusSeat> BusSeats { get; set; }
        public DbSet<TransportRoute> Routes { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripSeat> TripSeats { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trip>()
    .HasOne(t => t.CharterRequest)
    .WithMany()
    .HasForeignKey(t => t.CharterRequestId)
    .OnDelete(DeleteBehavior.SetNull);
        }
        public DbSet<CharterRequest> CharterRequests { get; set; }

    }
}