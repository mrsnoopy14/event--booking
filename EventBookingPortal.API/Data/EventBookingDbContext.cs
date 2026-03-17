using Microsoft.EntityFrameworkCore;
using EventBookingPortal.API.Models;

namespace EventBookingPortal.API.Data
{
    public class EventBookingDbContext : DbContext
    {
        public EventBookingDbContext(DbContextOptions<EventBookingDbContext> options)
            : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasMany(r => r.Users).WithOne(u => u.Role).HasForeignKey(u => u.RoleId);
            modelBuilder.Entity<User>().HasMany(u => u.Bookings).WithOne(b => b.User).HasForeignKey(b => b.UserId);
            modelBuilder.Entity<Event>().HasMany(e => e.Bookings).WithOne(b => b.Event).HasForeignKey(b => b.EventId);
            modelBuilder.Entity<Event>().HasOne(e => e.Creator).WithMany().HasForeignKey(e => e.CreatedBy);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Role>().Property(r => r.Name).IsRequired();
            modelBuilder.Entity<Booking>().Property(b => b.Status).HasDefaultValue("Confirmed");
        }
    }
}
