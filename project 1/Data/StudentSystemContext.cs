using Microsoft.EntityFrameworkCore;
using project_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace project_1.Data
{
    public class StudentSystemContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\ProjectModels;Initial Catalog=master;Integrated" +
                " Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application" +
                " Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });


            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<Student>()
                .Property(s => s.PhoneNumber)
                .HasMaxLength(10)
                .IsUnicode(false);


            modelBuilder.Entity<Course>()
                .Property(c => c.Name)
                .HasMaxLength(80);


            modelBuilder.Entity<Resource>()
                .Property(r => r.Name)
                .HasMaxLength(50);


            modelBuilder.Entity<Homework>()
                .Property(h => h.Content)
                .IsUnicode(false);
        }

    }

   

}