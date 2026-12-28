using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Ksd.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Courier> Couriers => Set<Courier>();
        public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
        public DbSet<CargoType> CargoTypes => Set<CargoType>();
        public DbSet<TransportType> TransportTypes => Set<TransportType>();
        public DbSet<Transport> Transports => Set<Transport>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderLine> OrderLines => Set<OrderLine>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<Setting> Settings => Set<Setting>();



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>(e =>
            {
                e.ToTable("roles");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Code).IsUnique();
            });

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("users");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
                e.Property(x => x.Password).HasColumnName("password").HasMaxLength(20).IsRequired();
                e.Property(x => x.Fullname).HasColumnName("fullname").HasMaxLength(90).IsRequired();
                e.Property(x => x.Active).HasColumnName("active");
                e.Property(x => x.RoleId).HasColumnName("role_id");

                e.HasIndex(x => x.Login).IsUnique();
                e.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId);
            });

            modelBuilder.Entity<Client>(e =>
            {
                e.ToTable("clients");
                e.HasKey(x => x.UserId);
                e.Property(x => x.UserId).HasColumnName("user_id");
                e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30);
                e.Property(x => x.Email).HasColumnName("email").HasMaxLength(100);
                e.Property(x => x.Address).HasColumnName("address").HasMaxLength(255);
                e.Property(x => x.DiscountPercent).HasColumnName("discount_percent").HasPrecision(5, 2);

                e.HasOne(x => x.User).WithOne(x => x.Client).HasForeignKey<Client>(x => x.UserId);
            });

            modelBuilder.Entity<Courier>(e =>
            {
                e.ToTable("couriers");
                e.HasKey(x => x.UserId);
                e.Property(x => x.UserId).HasColumnName("user_id");
                e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30);
                e.Property(x => x.Available).HasColumnName("available");
                e.HasOne(x => x.User).WithOne(x => x.Courier).HasForeignKey<Courier>(x => x.UserId);
            });

            modelBuilder.Entity<OrderStatus>(e =>
            {
                e.ToTable("order_statuses");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                e.HasIndex(x => x.Code).IsUnique();
            });

            modelBuilder.Entity<CargoType>(e =>
            {
                e.ToTable("cargo_types");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.Markup).HasColumnName("markup").HasPrecision(12, 2);
                e.Property(x =>x.PayCoefficient).HasColumnName("pay_coefficient");
            });

            modelBuilder.Entity<TransportType>(e =>
            {
                e.ToTable("transport_types");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                e.Property(x => x.Description).HasColumnName("description");
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Transport>(e =>
            {
                e.ToTable("transport");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.PlateNumber).HasColumnName("plate_number").HasMaxLength(20).IsRequired();
                e.Property(x => x.TransportTypeId).HasColumnName("transport_type_id");
                e.HasIndex(x => x.PlateNumber).IsUnique();
                e.HasOne(x => x.TransportType).WithMany(x => x.Transports).HasForeignKey(x => x.TransportTypeId);
            });

            modelBuilder.Entity<Contract>(e => {
                e.ToTable("contracts");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.OrderId).HasColumnName("order_id");
                e.Property(x => x.Number).HasColumnName("number").HasMaxLength(50).IsRequired();
                e.Property(x => x.IssueDate).HasColumnName("issue_date");
                e.Property(x => x.TotalSum).HasColumnName("total_sum").HasPrecision(12, 2);
                e.Property(x => x.Issued).HasColumnName("issued");
                e.Property(x => x.HandDate).HasColumnName("hand_date");
                e.HasIndex(x => x.OrderId).IsUnique();
                e.HasIndex(x => x.Number).IsUnique();
                e.HasOne(x => x.Order).WithOne(x => x.Contract).HasForeignKey<Contract>(x => x.OrderId);
            });

            modelBuilder.Entity<OrderLine>(e =>
            {
                e.ToTable("order_lines");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.OrderId).HasColumnName("order_id");
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.Quantity).HasColumnName("quantity");
                e.Property(x => x.Price).HasColumnName("price").HasPrecision(12, 2);
                e.Property(x => x.LineSum).HasColumnName("line_sum").HasPrecision(12, 2);
                e.Property(x => x.CargoTypeId).HasColumnName("cargo_type_id");
                e.HasOne(x => x.Order).WithMany(x => x.Lines).HasForeignKey(x => x.OrderId);
                e.HasOne(x => x.CargoType).WithMany(x => x.OrderLines).HasForeignKey(x => x.CargoTypeId);
                e.Property(x => x.Markup).HasColumnName("markup").HasPrecision(10, 2);
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("orders");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.ClientId).HasColumnName("client_id");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.PickupAddress).HasColumnName("pickup_address").HasMaxLength(255).IsRequired();
                e.Property(x => x.DeliveryAddress).HasColumnName("delivery_address").HasMaxLength(255).IsRequired();
                e.Property(x => x.DesiredTime).HasColumnName("desired_time");
                e.Property(x => x.Markup).HasColumnName("markup").HasPrecision(15, 2);
                e.Property(x => x.DiscountPercent).HasColumnName("discount_percent").HasPrecision(5, 2);
                e.Property(x => x.StatusId).HasColumnName("status_id");
                e.Property(x => x.TotalSum).HasColumnName("total_sum").HasPrecision(12, 2);
                e.Property(x => x.Comment).HasColumnName("comment");
                e.Property(x => x.CourierId).HasColumnName("courier_id");
                e.Property(x => x.TransportId).HasColumnName("transport_id");
                e.Property(x => x.DistanceKm).HasColumnName("distance_km").HasPrecision(5, 2);

                e.HasOne(x => x.Client).WithMany(x => x.Orders).HasForeignKey(x => x.ClientId);
                e.HasOne(x => x.Status).WithMany(x => x.Orders).HasForeignKey(x => x.StatusId);
                e.HasOne(x => x.Courier).WithMany(x => x.Orders).HasForeignKey(x => x.CourierId);
                e.HasOne(x => x.Transport).WithMany(x => x.Orders).HasForeignKey(x => x.TransportId);
            });

            modelBuilder.Entity<Setting>(e =>
            {
                e.ToTable("settings");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.KmRate).HasColumnName("km_rate").HasPrecision(10,2);
                e.Property(x => x.CargoRate).HasColumnName("cargo_rate");

            });
        }

    }
}
