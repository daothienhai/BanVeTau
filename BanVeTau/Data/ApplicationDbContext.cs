using BanVeTau.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BanVeTau.Data
{
    /// <summary>
    /// DbContext của ứng dụng. Kế thừa IdentityDbContext để tích hợp các bảng Identity
    /// (AspNetUsers, AspNetRoles, AspNetUserRoles...) vào cùng CSDL với các bảng nghiệp vụ.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Station> Stations => Set<Station>();
        public DbSet<Train> Trains => Set<Train>();
        public DbSet<TrainRoute> TrainRoutes => Set<TrainRoute>();
        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Bắt buộc gọi base để Identity cấu hình các bảng của nó
            base.OnModelCreating(builder);

            // ===== Station =====
            builder.Entity<Station>(e =>
            {
                e.HasIndex(s => s.Code).IsUnique();
            });

            // ===== Train =====
            builder.Entity<Train>(e =>
            {
                e.HasIndex(t => t.Code).IsUnique();
            });

            // ===== TrainRoute: 2 khóa ngoại cùng trỏ tới bảng Station =====
            builder.Entity<TrainRoute>(e =>
            {
                e.HasIndex(r => r.Code).IsUnique();

                e.HasOne(r => r.DepartureStation)
                 .WithMany(s => s.DepartureRoutes)
                 .HasForeignKey(r => r.DepartureStationId)
                 .OnDelete(DeleteBehavior.Restrict);   // Không cho xóa ga khi còn tuyến sử dụng

                e.HasOne(r => r.ArrivalStation)
                 .WithMany(s => s.ArrivalRoutes)
                 .HasForeignKey(r => r.ArrivalStationId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Trip =====
            builder.Entity<Trip>(e =>
            {
                e.HasIndex(t => t.TripCode).IsUnique();
                e.HasIndex(t => t.DepartureTime);
                e.Property(t => t.TicketPrice).HasPrecision(18, 0);

                e.HasOne(t => t.TrainRoute)
                 .WithMany(r => r.Trips)
                 .HasForeignKey(t => t.TrainRouteId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(t => t.Train)
                 .WithMany(tr => tr.Trips)
                 .HasForeignKey(t => t.TrainId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Ticket =====
            builder.Entity<Ticket>(e =>
            {
                e.HasIndex(t => t.TicketCode).IsUnique();
                e.Property(t => t.Price).HasPrecision(18, 0);

                // Một ghế trên một chuyến chỉ có 1 vé còn hiệu lực (Status = 0: Đã thanh toán).
                // Chỉ mục duy nhất có điều kiện chống bán trùng ghế ở mức CSDL.
                e.HasIndex(t => new { t.TripId, t.SeatNumber })
                 .IsUnique()
                 .HasFilter("[Status] = 0");

                e.HasOne(t => t.Trip)
                 .WithMany(tr => tr.Tickets)
                 .HasForeignKey(t => t.TripId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(t => t.Customer)
                 .WithMany(u => u.Tickets)
                 .HasForeignKey(t => t.CustomerId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(t => t.SoldBy)
                 .WithMany()
                 .HasForeignKey(t => t.SoldById)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
