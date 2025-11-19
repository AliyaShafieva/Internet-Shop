using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Internet_Shop;

public partial class InternetShopContext : DbContext
{
    public InternetShopContext()
    {
    }

    public InternetShopContext(DbContextOptions<InternetShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attribute> Attributes { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductAttribute> ProductAttributes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=InternetShop;Username=postgres;Password=12345");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attribute>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Atributes_pkey");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('\"Atributes_ID_seq\"'::regclass)")
                .HasColumnName("ID");
            entity.Property(e => e.NameAtribute)
                .HasColumnType("character varying")
                .HasColumnName("Name_Atribute");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Category_pkey");

            entity.ToTable("Category");

            entity.Property(e => e.NameCategory).HasColumnType("character varying");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Products_pkey");

            entity.Property(e => e.Brand).HasColumnType("character varying");
            entity.Property(e => e.Description).HasColumnType("character varying");
            entity.Property(e => e.IdCategory).HasColumnName("Id_Category");
            entity.Property(e => e.Model).HasColumnType("character varying");
            entity.Property(e => e.Image).HasColumnType("character varying");
        });

        modelBuilder.Entity<ProductAttribute>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ProductAttributes_pkey");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdAttribute).HasColumnName("ID_Attribute");
            entity.Property(e => e.IdProduct).HasColumnName("ID_Product");
            entity.Property(e => e.ValueStr).HasColumnType("character varying");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
