# Lesvoorbeeld: ADO.NET naast EF Core

Twee console-apps met **dezelfde vraag**: toon elke pizza met de naam van de bodem. Eerst met ADO.NET, daarna met EF Core, **nog zonder navigatieproperties**. Die voeg je daarna zelf toe.

## De solution

| Project | Type | Waarvoor | Database |
|---|---|---|---|
| `PizzaEntiteitenClassLibrary` | Class Library | Classes en oefendata | geen |
| `PizzaOefenenMetLINQ` | Console App | LINQ oefenen op lijsten | geen |
| `PizzaClient` | Console App | Ophalen met ADO.NET | Pizzafabriek |
| `PizzaEF` | Console App | Ophalen met EF Core | Pizzafabriek |

`PizzaClient` en `PizzaEF` gebruiken SQL Server op `localhost` met de database **Pizzafabriek**. Een project starten: klik er met rechts op > **Set as Startup Project**, daarna **Ctrl+F5**.

## De vraag

```mermaid
erDiagram
    Bodems ||--o{ Pizzas : "heeft"
    Bodems {
        int BodemID PK
        nvarchar BodemNaam
    }
    Pizzas {
        int PizzaID PK
        nvarchar PizzaNaam
        int BodemID FK
    }
```

Schrijf **eerst zelf de SQL**, voordat je verder leest.

<details>
<summary><b>De SQL</b></summary>

```sql
SELECT p.PizzaNaam, b.BodemNaam
FROM Pizzas p
JOIN Bodems b ON b.BodemID = p.BodemID
ORDER BY p.PizzaNaam;
```

</details>

---

## Stap 1 - ADO.NET (`PizzaClient`)

Package: `Microsoft.Data.SqlClient`.

`Program.cs`:

```csharp
using Microsoft.Data.SqlClient;

namespace PizzaClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var connectionString =
                "Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True";

            var sql = """
                SELECT p.PizzaNaam, b.BodemNaam
                FROM Pizzas p
                JOIN Bodems b ON b.BodemID = p.BodemID
                ORDER BY p.PizzaNaam
                """;

            using var connection = new SqlConnection(connectionString);
            connection.Open();

            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                string pizza = reader.GetString(0);
                string bodem = reader.GetString(1);
                Console.WriteLine($"{pizza} - {bodem}");
            }
        }
    }
}
```

**Wijs op:**

- De `JOIN` schrijf je zelf.
- De query is tekst: een typfout merk je pas bij het uitvoeren.
- Je leest elke kolom op positie en type uit.

---

## Stap 2 - EF Core zonder navigatieproperties (`PizzaEF`)

### Project toevoegen in VS2026

1. Klik met rechts op de solution > **Add > New Project** > **Console App**, naam `PizzaEF`, **.NET 10**. Vink **Do not use top-level statements** aan.
2. Klik met rechts op `PizzaEF` > **Manage NuGet Packages** > installeer `Microsoft.EntityFrameworkCore.SqlServer`, versie **10.x**.
3. Klik met rechts op `PizzaEF` > **Add > Project Reference** > vink `PizzaEntiteitenClassLibrary` aan.
4. Maak in `PizzaEF` de map `Data`.

### De classes

`PizzaEF` gebruikt dezelfde `Pizza` als je LINQ-oefeningen. In de Class Library heeft `Pizza` daarvoor een extra property `BodemId` en staat er een class `Bodem`.

`PizzaEntiteitenClassLibrary/Models/Pizza.cs`:

```csharp
namespace PizzaEntiteitenClassLibrary.Models
{
    public class Pizza
    {
        public Pizza(int id, string naam, string categorie, decimal prijs, bool vegetarisch, bool pikant)
            => (Id, Naam, Categorie, Prijs, Vegetarisch, Pikant) = (id, naam, categorie, prijs, vegetarisch, pikant);

        public int Id { get; set; }
        public string Naam { get; set; }
        public string Categorie { get; set; }
        public decimal Prijs { get; set; }
        public bool Vegetarisch { get; set; }
        public bool Pikant { get; set; }
        public int BodemId { get; set; }
    }
}
```

`PizzaEntiteitenClassLibrary/Models/Bodem.cs`:

```csharp
namespace PizzaEntiteitenClassLibrary.Models
{
    public class Bodem
    {
        public int BodemId { get; set; }
        public string BodemNaam { get; set; } = "";
    }
}
```

### De PizzaContext

`PizzaEF/Data/PizzaContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PizzaEntiteitenClassLibrary.Models;

namespace PizzaEF.Data
{
    public class PizzaContext : DbContext
    {
        public DbSet<Pizza> Pizzas => Set<Pizza>();
        public DbSet<Bodem> Bodems => Set<Bodem>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlServer("Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True")
                   // toont elke SQL-opdracht in de console
                   .LogTo(Console.WriteLine,
                          new[] { DbLoggerCategory.Database.Command.Name },
                          LogLevel.Information);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Bestelregel gebruiken we in deze context niet
            modelBuilder.Ignore<Bestelregel>();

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
```

De class heet `Naam` en `Prijs`, de kolommen heten `PizzaNaam` en `Verkoopprijs`. Met `HasColumnName` vertel je EF Core welke bij elkaar horen. In je LINQ gebruik je de namen van de class, in je SQL de namen van de kolommen.

### De query

`Program.cs`:

```csharp
using PizzaEF.Data;

namespace PizzaEF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new PizzaContext();

            var pizzas =
                (from p in db.Pizzas
                 join b in db.Bodems on p.BodemId equals b.BodemId
                 orderby p.Naam
                 select new { p.Naam, b.BodemNaam })
                .ToList();

            foreach (var pizza in pizzas)
            {
                Console.WriteLine($"{pizza.Naam} - {pizza.BodemNaam}");
            }
        }
    }
}
```

<details>
<summary><b>Dezelfde query in method syntax</b></summary>

```csharp
var pizzas = db.Pizzas
    .Join(db.Bodems,
          p => p.BodemId,
          b => b.BodemId,
          (p, b) => new { p.Naam, b.BodemNaam })
    .OrderBy(x => x.Naam)
    .ToList();
```

Print daarna met `pizza.Naam` en `pizza.BodemNaam`, net als hierboven.

</details>

**Wijs op:**

- Je schrijft geen SQL-tekst meer, maar je zegt **nog wel zelf** welke kolommen bij elkaar horen (`on ... equals ...`).
- Een typfout in `Naam` geeft nu al bij het compileren een fout.
- In de console staat de SQL die EF Core maakt. Vergelijk die met jouw SQL.

---

## Stap 3 - Opdracht: voeg zelf de navigatieproperty toe

In stap 2 moest je de `JOIN` zelf opschrijven. Met een **navigatieproperty** weet EF Core hoe de classes bij elkaar horen.

1. Voeg aan `Pizza` een property toe waarmee je van een pizza bij zijn bodem komt. `BodemId` is de foreign key die daarbij hoort.
2. Pas de query aan: geen `join` meer. Gebruik `Include`.
3. Toon de bodemnaam via de pizza.
4. Vergelijk de SQL in de console met die van stap 2.

<details>
<summary><b>Uitwerking</b></summary>

In `PizzaEntiteitenClassLibrary/Models/Pizza.cs` voeg je onder `BodemId` toe:

```csharp
public Bodem Bodem { get; set; } = null!;   // navigatieproperty
```

In `Program.cs`, met bovenaan `using Microsoft.EntityFrameworkCore;`, vervang je de query en de `foreach`:

```csharp
var pizzas = db.Pizzas
    .Include(p => p.Bodem)
    .OrderBy(p => p.Naam)
    .ToList();

foreach (var pizza in pizzas)
{
    Console.WriteLine($"{pizza.Naam} - {pizza.Bodem.BodemNaam}");
}
```

EF Core herkent `BodemId` aan de naam als foreign key van `Bodem`. De `PizzaContext` hoef je niet te wijzigen. Omdat `Pizza` in de Class Library staat, zien ook de andere projecten de nieuwe property; daar blijft hij gewoon leeg. De SQL bevat weer een `JOIN`, maar die heeft EF Core zelf bedacht.

</details>

### Probeer daarna: haal `Include` weg

Start opnieuw. Je krijgt een `NullReferenceException`: EF Core haalt relaties **niet vanzelf** op, dus `pizza.Bodem` is `null`.

### Extra

Voeg ook de andere kant toe: in `Bodem` een `List<Pizza>`. Toon daarna per bodem hoeveel pizza's hem gebruiken.

<details>
<summary><b>Uitwerking</b></summary>

In `PizzaEntiteitenClassLibrary/Models/Bodem.cs`:

```csharp
public List<Pizza> Pizzas { get; set; } = new();
```

In `Program.cs`:

```csharp
var bodems = db.Bodems
    .Select(b => new { b.BodemNaam, Aantal = b.Pizzas.Count() })
    .ToList();

foreach (var bodem in bodems)
{
    Console.WriteLine($"{bodem.BodemNaam}: {bodem.Aantal}");
}
```

</details>

---

## Vragen aan de studenten

1. Waar zeg je in stap 1, 2 en 3 welke tabellen bij elkaar horen?
2. Wat gebeurt er als je in stap 1 `PizzaNaam` verkeerd typt, en in stap 2 `Naam`?
3. Waarvoor is `Include` nodig, en wat gebeurt er zonder?
