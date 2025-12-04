using DemoG01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.DatabaseContext
{
	internal class CompanyDbContext :DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=.;Database=CompanyG01;Trusted_Connection=true;TrustServerCertificate=true");
		

		}

		public DbSet<Employee> Employees { get; set; }


	}
}
