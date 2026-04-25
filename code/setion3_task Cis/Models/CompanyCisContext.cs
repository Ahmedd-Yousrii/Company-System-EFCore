using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace setion3_task_Cis.Models;

public partial class CompanyCisContext : DbContext
{
    public CompanyCisContext()
    {
    }

    public CompanyCisContext(DbContextOptions<CompanyCisContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Dependent> Dependents { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<WorksOn> WorksOns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=company(cis);Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentNumber).HasName("PK__Departme__B21CE968BE0D62F9");

            entity.Property(e => e.DepartmentNumber)
                .ValueGeneratedNever()
                .HasColumnName("Department_Number");
            entity.Property(e => e.DepartmentLocation)
                .HasMaxLength(50)
                .HasColumnName("Department_Location");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(50)
                .HasColumnName("Department_Name");
            entity.Property(e => e.HiringDate).HasColumnName("Hiring_Date");
            entity.Property(e => e.ManagerSsn).HasColumnName("ManagerSSN");

            entity.HasOne(d => d.ManagerSsnNavigation).WithMany(p => p.Departments)
                .HasForeignKey(d => d.ManagerSsn)
                .HasConstraintName("FK_Dept_Manager");
        });

        modelBuilder.Entity<Dependent>(entity =>
        {
            entity.HasKey(e => e.DependentName).HasName("PK__Dependen__92B432340AB7FB9F");

            entity.Property(e => e.DependentName)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("Dependent_Name");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.Ssn).HasColumnName("SSN");

            entity.HasOne(d => d.SsnNavigation).WithMany(p => p.Dependents)
                .HasForeignKey(d => d.Ssn)
                .HasConstraintName("FK__Dependents__SSN__52593CB8");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Ssn).HasName("PK__employee__CA1E8E3D0463600A");

            entity.ToTable("employees");

            entity.Property(e => e.Ssn)
                .ValueGeneratedNever()
                .HasColumnName("SSN");
            entity.Property(e => e.DepartmentNumber).HasColumnName("Department_Number");
            entity.Property(e => e.Fname).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.Lname).HasMaxLength(50);

            entity.HasOne(d => d.DepartmentNumberNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DepartmentNumber)
                .HasConstraintName("FK_employee_department");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectNumber).HasName("PK__Project__C7F006B19827D50F");

            entity.ToTable("Project");

            entity.Property(e => e.ProjectNumber)
                .ValueGeneratedNever()
                .HasColumnName("Project_Number");
            entity.Property(e => e.City).HasMaxLength(1);
            entity.Property(e => e.DepartmentNumber).HasColumnName("Department_Number");
            entity.Property(e => e.ProjectLocation)
                .HasMaxLength(50)
                .HasColumnName("Project_Location");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(50)
                .HasColumnName("Project_Name");

            entity.HasOne(d => d.DepartmentNumberNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.DepartmentNumber)
                .HasConstraintName("FK__Project__Departm__4F7CD00D");
        });

        modelBuilder.Entity<WorksOn>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Works_on");

            entity.Property(e => e.ProjectNumber).HasColumnName("Project_Number");
            entity.Property(e => e.Ssn).HasColumnName("SSN");

            entity.HasOne(d => d.ProjectNumberNavigation).WithMany()
                .HasForeignKey(d => d.ProjectNumber)
                .HasConstraintName("FK__Works_on__Projec__5535A963");

            entity.HasOne(d => d.SsnNavigation).WithMany()
                .HasForeignKey(d => d.Ssn)
                .HasConstraintName("FK__Works_on__SSN__5441852A");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
