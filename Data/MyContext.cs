using HotelManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementApi.Data
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Guest> guests { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Room> rooms { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<GuestStaff> GuestStaffs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest>()
                .HasMany(a => a.guestStaff)
                .WithOne(a => a.Guest)
                .HasForeignKey(a => a.GuestId);

            modelBuilder.Entity<Staff>()
                .HasMany(a => a.guestStaff)
                .WithOne(a => a.Staff)
                .HasForeignKey(a => a.StaffId);

            modelBuilder.Entity<Guest>()
                .HasOne(a => a.Room)
                .WithOne(a => a.Guest)
                .HasForeignKey<Room>(a => a.GuestId);

            modelBuilder.Entity<Department>()
                .HasMany(a => a.Staff)
                .WithOne(a => a.Department)
                .HasForeignKey(a => a.DepartmentId);

            modelBuilder.Entity<Room>()
                .HasIndex(a => a.RoomNumber)
                .IsUnique();
        }

    }
}
