using Microsoft.EntityFrameworkCore;
using Vets.Entities;

namespace Vets
{
	public class VetDbContext : DbContext
	{
		public DbSet<Pet> Pets { get; set; }
		public DbSet<Owner> Owners { get; set; }
		public DbSet<Note> Notes { get; set; }
		public DbSet<Vet> Vets { get; set; }

		private const string ConnectionString = @"Host=localhost;Port=5432;Username=postgres;Password=mysecretpassword;Database=vetsnpets";

		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			options.UseNpgsql(ConnectionString);
		}
	}
}
