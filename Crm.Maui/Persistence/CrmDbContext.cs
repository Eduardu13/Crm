using Crm.Maui.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Maui.Percsistence
{
    public class CrmDbContext : DbContext
    {
        //Entidad
        public DbSet<Customer> Customers { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            string dbPath  = Path.Combine(FileSystem.AppDataDirectory, "crm.db");
            optionsBuilder.UseSqlite($"Filename= {dbPath}");

            base.OnConfiguring(optionsBuilder); 

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                    {
                        Id = 1,
                        FirstName = "Peter",
                        LastName = "Parker",
                        Email = "PP@gmail.com",

                    },
                new Customer
                    {
                        Id = 2,
                        FirstName = "Bruce",
                        LastName = "Wayne",
                        Email = "BW@gmail.com",

                    },
                new Customer
                    {
                        Id = 3,
                        FirstName = "Tony",
                        LastName = "Stary",
                        Email = "TS@gmail.com",

                    }
            );
        }



    }
}
