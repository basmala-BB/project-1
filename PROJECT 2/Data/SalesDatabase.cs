using Microsoft.EntityFrameworkCore;
using PROJECT_2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT_2.Data
{
    public class SalesDatabase : DbContext
    {

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\ProjectModels;Initial Catalog=master;Integrated" +
                " Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application" +
                " Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .HasDefaultValueSql("GETDATE()");


                   modelBuilder.Entity<Product>()
                   .Property(p => p.Description)
                   .HasMaxLength(250)
                   .HasDefaultValue("No description");

        }



    }
}
