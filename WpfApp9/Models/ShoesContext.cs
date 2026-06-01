using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WpfApp9.Models;

public partial class ShoesContext : DbContext
{
    public ShoesContext()
    {
    }

    public ShoesContext(DbContextOptions<ShoesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Creator> Creators { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<Photo> Photos { get; set; }

    public virtual DbSet<Pvz> Pvzs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Supply> Supplies { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<TovarName> TovarNames { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-5RGECJ1;Database=Shoes;User Id=well_fuck;Password=1912Daka$;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Creator>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder);

            entity.Property(e => e.IdOrder)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID_order");
            entity.Property(e => e.Articul).HasMaxLength(50);
            entity.Property(e => e.DeliveryData).HasColumnName("Delivery_data");
            entity.Property(e => e.IdPzv).HasColumnName("ID_pzv");
            entity.Property(e => e.IdStatus).HasColumnName("ID_status");
            entity.Property(e => e.IdUser).HasColumnName("ID_user");
            entity.Property(e => e.OrderData).HasColumnName("Order_data");

            entity.HasOne(d => d.IdOrderNavigation).WithOne(p => p.Order)
                .HasForeignKey<Order>(d => d.IdOrder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Tovar");

            entity.HasOne(d => d.IdPzvNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdPzv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_PVZ");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Order_status");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Users");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.ToTable("Order_status");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Photo>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Pvz>(entity =>
        {
            entity.ToTable("PVZ");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.HouseNum).HasColumnName("House_num");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Supply>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.ToTable("Tovar");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Articul).HasMaxLength(50);
            entity.Property(e => e.CountInWarehouse).HasColumnName("Count_in_warehouse");
            entity.Property(e => e.EdIzm)
                .HasMaxLength(50)
                .HasColumnName("Ed_izm");
            entity.Property(e => e.IdCategory).HasColumnName("ID_category");
            entity.Property(e => e.IdCreator).HasColumnName("ID_creator");
            entity.Property(e => e.IdPhoto).HasColumnName("ID_photo");
            entity.Property(e => e.IdSupplier).HasColumnName("ID_supplier");
            entity.Property(e => e.IdTovarName).HasColumnName("ID_tovar_name");
            entity.Property(e => e.Price).HasColumnType("money");

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_Categories");

            entity.HasOne(d => d.IdCreatorNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdCreator)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_Creators");

            entity.HasOne(d => d.IdPhotoNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdPhoto)
                .HasConstraintName("FK_Tovar_Photos");

            entity.HasOne(d => d.IdSupplierNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdSupplier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_Supplies");

            entity.HasOne(d => d.IdTovarNameNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdTovarName)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_Tovar_name");
        });

        modelBuilder.Entity<TovarName>(entity =>
        {
            entity.ToTable("Tovar_name");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Fio)
                .HasMaxLength(50)
                .HasColumnName("FIO");
            entity.Property(e => e.IdRole).HasColumnName("ID_role");
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
