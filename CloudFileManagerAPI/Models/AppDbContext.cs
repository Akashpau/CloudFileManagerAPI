using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CloudFileManagerAPI.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Filemaster> Filemasters { get; set; }

    public virtual DbSet<Usermaster> Usermasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=kriash.database.windows.net;Initial Catalog=kriash0111;User ID=kriash;Password=Akash0111;Encrypt=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Filemaster>(entity =>
        {
            entity.HasKey(e => e.FileId);

            entity.ToTable("Filemaster");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.FileName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.FileUrl).IsUnicode(false);
        });

        modelBuilder.Entity<Usermaster>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("Usermaster");

            entity.Property(e => e.Password)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
