using DemoG01.Models;
using DemoG01.Models.AirLines;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.DatabaseContext
{
    internal class AirLinesDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirLinesG01;Trusted_Connection=true;TrustServerCertificate=true");
        }

        // DbSets for all AirLines entities
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Airline_Phones> Airline_Phones { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AirlineEmployee> Employees { get; set; }
        public DbSet<Emp_Qualifications> Emp_Qualifications { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Aircraft_Routes> Aircraft_Routes { get; set; }

    }
}
