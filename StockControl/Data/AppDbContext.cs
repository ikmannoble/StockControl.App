using Microsoft.EntityFrameworkCore;
using StockControl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace StockControl.Data
{
    public class AppDbContext : DbContext
    {
       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=stock;Username=postgres;Password=master");


        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed roles
            builder.Entity<User>().HasData(
                new User { Id = 1, Username = "Admin", PasswordHash = "admin123", Role = "Admin" },
                new User { Id = 2, Username = "John", PasswordHash = "user123", Role = "User" } );
            // Seed roles
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Food Ingredients" },
                new Category { Id = 2, Name = "Agro Allied" },
                new Category { Id = 3, Name = "Specialty",   });
        }
        public DbSet<MyCustomer> Customers { get; set; }
        public DbSet<MyProduct> Products { get; set; }
        public DbSet<MyProductSupplier> Suppliers { get; set; }
        public DbSet<Myissuedstock> Myissuedstocks { get; set; }
        public DbSet<MyReceivedstock> MyReceivedstocks { get; set; }
        public DbSet<StockCard> StockCards { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PdfFile> PdfFiles { get; set; }


    }       
     
}
