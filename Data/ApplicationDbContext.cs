using FleetService.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace FleetService.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

		public DbSet<Fleet> Fleets { get; set; }
		public DbSet<Vehicle> Vehicles { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
