using EFCore02G03.Cofigurations;
using EFCore02G03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EFCore03G02;Trusted_Connection=True;TrustServerCertificate=True;");

            //optionsBuilder.LogTo(Console.WriteLine);

        }


        public DbSet<Employee> Employees { get; set; }
        public DbSet<Car> Cars { get; set; }

        public DbSet<Department> Departments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {













            //modelBuilder.Entity<Employee>().ToTable("Emps");//, "Edu");

            //modelBuilder.Entity<Employee>().HasKey(e => new { e.EmpId, e.Address });

            //modelBuilder.Entity<Employee>().Property(e => e.Address).HasColumnType("NVarchar()").HasMaxLength(100);
            //modelBuilder.Entity<Employee>().Property(e => e.Name).HasColumnType("NVarchar()").HasMaxLength(100);

            //modelBuilder.Entity<Employee>(entity =>
            //{
            //    entity.Property(e => e.Address).HasColumnType("NVarchar()").HasMaxLength(100);
            //    entity.Property(e => e.Name).HasColumnType("NVarchar()").HasMaxLength(100);
            //    entity.Property(e => e.CreatedAt).HasDefaultValueSql("GetDate()");
            //});

            modelBuilder.ApplyConfiguration(new EmployeeConfigurations());
            //modelBuilder.Entity<Car>().ToTable("Cars");

            //modelBuilder.Entity<Employee>().HasOne(e => e.Car).WithOne().HasForeignKey<Car>(c => c.EmployeeId);

            modelBuilder.Entity<EmpCar>().HasKey(c => new { c.CarId, c.EmployeeId });

            modelBuilder.Entity<Department>().HasMany(d => d.Employees).WithOne(e => e.Department);

            modelBuilder.Entity<TakenCourses>().HasKey(k => new { k.CourseId, k.EmployeeId });

            modelBuilder.Entity<Employee>().HasOne(e => e.Manager).WithMany(m => m.EmployeesISupervise).HasForeignKey(e => e.ManagerId).OnDelete(DeleteBehavior.NoAction);


        }


    }
}
