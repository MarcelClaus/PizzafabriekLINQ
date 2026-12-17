using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PizzaEntiteitenClassLibrary.Models;

namespace PizzaEF.Data
{
    public class PizzaContext : DbContext
    {
        public DbSet<Pizza> Pizzas => Set<Pizza>();
        public DbSet<Bodem> Bodems => Set<Bodem>();
        public DbSet<Klant> Klanten => Set<Klant>();
        public DbSet<Bestelling> Bestellingen => Set<Bestelling>();
        public DbSet<Bestelregel> Bestelregels => Set<Bestelregel>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlServer("Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True")
                   // toont elke SQL-opdracht in de console
                   .LogTo(Console.WriteLine,
                          new[] { DbLoggerCategory.Database.Command.Name },
                          LogLevel.Information);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Een bestelregel heeft geen eigen Id: de sleutel bestaat uit twee kolommen
            modelBuilder.Entity<Bestelregel>()
                .HasKey(r => new { r.BestellingId, r.PizzaId });

            // De namen in de class wijken af van de kolommen in de database
            modelBuilder.Entity<Pizza>(pizza =>
            {
                pizza.Property(p => p.Id).HasColumnName("PizzaID");
                pizza.Property(p => p.Naam).HasColumnName("PizzaNaam");
                pizza.Property(p => p.Prijs).HasColumnName("Verkoopprijs");
            });
        }
    }
}
