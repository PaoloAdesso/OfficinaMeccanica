using Microsoft.EntityFrameworkCore;
using Progetto_Adesso_Paolo.DAL.Entities;
using System;

namespace Progetto_Adesso_Paolo.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles { get; set; } = default!;
        public DbSet<Mechanic> Mechanics { get; set; } = default!;
        public DbSet<RepairOrder> RepairOrders { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RepairOrder>()
                .HasOne(a => a.Vehicle)
                .WithMany(p => p.RepairOrders)
                .HasForeignKey(a => a.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RepairOrder>()
                .HasOne(a => a.Mechanic)
                .WithMany(v => v.RepairOrders)
                .HasForeignKey(a => a.MechanicId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RepairOrder>()
                .Property(a => a.EstimatedCost)
                .HasPrecision(18, 2);
        }
    }
}
