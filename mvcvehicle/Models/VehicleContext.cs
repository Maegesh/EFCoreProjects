using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace mvcvehicle.Models;

public partial class VehicleContext : DbContext
{
    public VehicleContext()
    {
    }

    public VehicleContext(DbContextOptions<VehicleContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bike> Bikes { get; set; }

    public virtual DbSet<Car> Cars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=MAGPC;database=Vehicle;integrated security=true;trustservercertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bike>(entity =>
        {
            entity.HasKey(e => e.BikeId).HasName("PK__Bike__7DC817217893FFB1");

            entity.ToTable("Bike");

            entity.Property(e => e.BikeBrand).HasMaxLength(100);
            entity.Property(e => e.BikeName).HasMaxLength(100);
            entity.Property(e => e.BikePrice).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.CarId).HasName("PK__Car__68A0342E09CBA71F");

            entity.ToTable("Car");

            entity.Property(e => e.CarBrand).HasMaxLength(100);
            entity.Property(e => e.CarName).HasMaxLength(100);
            entity.Property(e => e.CarPrice).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
