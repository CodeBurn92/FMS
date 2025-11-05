using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FMS_SERVER.Models;

public partial class AccMstIndContext : DbContext
{
    public AccMstIndContext()
    {
    }

    public AccMstIndContext(DbContextOptions<AccMstIndContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-1NAAE42;Database=ACC_MST_IND;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmployeeMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EMPLOYEE_MASTER");

            entity.Property(e => e.Address).HasMaxLength(1);
            entity.Property(e => e.BaseCurrency)
                .HasMaxLength(1)
                .HasColumnName("Base_Currency");
            entity.Property(e => e.Country).HasMaxLength(1);
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(1)
                .HasColumnName("Employee_Code");
            entity.Property(e => e.EmployeeId).HasColumnName("Employee_ID");
            entity.Property(e => e.EmployeeName)
                .HasMaxLength(1)
                .HasColumnName("Employee_Name");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(1)
                .HasColumnName("Ip_Address");
            entity.Property(e => e.Password).HasMaxLength(1);
            entity.Property(e => e.UserId)
                .HasMaxLength(1)
                .HasColumnName("User_Id");
            entity.Property(e => e.UserName).HasMaxLength(1);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
