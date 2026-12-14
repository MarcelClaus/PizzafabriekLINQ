# Mini-workshop: LINQ en EF Core met de Pizzafabriek

Je begint met een lijst in het geheugen en eindigt met een **Web API** en een **MVC-website** die via **LINQ** en **EF Core** met de SQL Server-database **Pizzafabriek** praten.

| Niveau | Wat je doet | Projecttype in VS2026 | Projectnaam | Tijd |
|---|---|---|---|---|
| 1 en 2 | LINQ op een lijst | **Console App** + **Class Library** (solution `PizzafabriekLINQ`) | `PizzaOefenenMetLINQ` en `PizzaEntiteitenClassLibrary` | 60 min |
| 3 | EF Core met SQLite | **Console App** | `PizzafabriekLINQ.Sqlite` | 60 min |
| 4 | EF Core op SQL Server | **Class Library** en **Console App** | `PizzafabriekLINQ.Data` en `PizzafabriekLINQ.Queries` | 75 min |
| 5 | Web API | **ASP.NET Core Web API** | `PizzafabriekLINQ.Api` | 90 min |
| 6 | MVC | **ASP.NET Core Web App (Model-View-Controller)** | `PizzafabriekLINQ.Mvc` | 60 min |

Je begint met de solution **PizzafabriekLINQ**: die download je van GitHub of maak je zelf (zie niveau 1). De projecten van niveau 3 tot en met 6 voeg je aan die solution toe.

**Wat heb je nodig**

- **Visual Studio 2026** met de workload *ASP.NET and web development*.
- **.NET 10**.
- Vanaf niveau 4: SQL Server op `localhost` met de database **Pizzafabriek** uit het SQL-script van week 1.

---

## Zo werk je: eerst SQL, dan LINQ

Bij elke opdracht met data doe je drie stappen:

1. **SQL** - Bedenk eerst welke query je in SQL zou schrijven. Welke tabellen heb je nodig? Wat filter, sorteer of groepeer je?
2. **LINQ** - Vertaal je SQL daarna naar LINQ.
3. **Vergelijk** - Komt hetzelfde eruit? Vanaf niveau 3 vergelijk je ook jouw SQL met de SQL die EF Core maakt.

Begin niet aan de LINQ voordat je SQL er staat. Bewaar je SQL: klik met rechts op de solution, kies **Add > New Item**, maak een bestand `queries.sql` en zet boven elke query het opdrachtnummer.

Bij **Controleer** staat wat eruit moet komen. Een **Tip** noemt alleen de operator die je nodig hebt.

### Moeilijkheid

| Teken | Betekenis |
|---|---|
| ⭐ Basis | Iedereen maakt deze |
| ⭐⭐ Gemiddeld | Iedereen probeert deze |
| ⭐⭐⭐ Uitdaging | **Optioneel voor beginners**. Combineert meerdere stappen of een query in een query |

Begin je net? Maak eerst alle ⭐ en ⭐⭐ van een niveau en ga door naar het volgende. De ⭐⭐⭐ kun je later doen.

### Uitwerkingen

Onder elke opdracht staat **Uitwerking**. Klik erop om hem open te klappen. Kijk pas nadat je zelf SQL en LINQ hebt geschreven. Een andere oplossing met dezelfde uitkomst is ook goed.

---

## Niveau 1 - LINQ op een lijst

### De solution `PizzafabriekLINQ`

Je werkt in één solution met vier projecten:

| Project | Type | Wat staat erin | Database |
|---|---|---|---|
| `PizzaEntiteitenClassLibrary` | **Class Library** | De classes (map `Models`) en de oefendata (map `Data`) | geen |
| `PizzaOefenenMetLINQ` | **Console App** | Hier maak je de opdrachten van niveau 1 en 2 | geen |
| `PizzaClient` | **Console App** | Gegevens ophalen met ADO.NET | Pizzafabriek |
| `PizzaEF` | **Console App** | Gegevens ophalen met EF Core, zonder navigatieproperties | Pizzafabriek |

`PizzaClient` en `PizzaEF` gebruik je bij het lesvoorbeeld *ADO.NET naast EF Core*. Voor niveau 1 tot en met 3 heb je ze niet nodig, en dus ook geen SQL Server.

Kies **A** of **B**.

### A - Downloaden van GitHub

De link krijg je in de les.

1. Open de link en kies **Code > Download ZIP**, en pak het bestand uit. Of gebruik in VS2026 **Clone a repository** en plak de link.
2. Open `PizzafabriekLINQ.slnx`.
3. Klik met rechts op `PizzaOefenenMetLINQ` > **Set as Startup Project**.
4. Start met **Ctrl+F5**.

In `Program.cs` van `PizzaOefenenMetLINQ` staan al een paar voorbeelden. Lees ze, en controleer of ze doen wat de tekst erboven belooft.

### B - Zelf maken

**Stap 1 - De solution**

**Create a new project** > **Blank Solution**, naam `PizzafabriekLINQ`. Projecten voeg je daarna toe met een rechtermuisklik op de solution > **Add > New Project**. Kies steeds **.NET 10**. Vink bij elke Console App **Do not use top-level statements** aan.

**Stap 2 - De Class Library**

1. Voeg een **Class Library** toe met de naam `PizzaEntiteitenClassLibrary`. Verwijder `Class1.cs`.
2. Maak de mappen `Models` en `Data`.
3. Voeg met **Add > Class** de vier bestanden toe en vervang steeds de hele inhoud.

<details>
<summary>De classes van de Class Library</summary>

`Models/Pizza.cs`:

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

`Models/Bestelregel.cs`:

```csharp
namespace PizzaEntiteitenClassLibrary.Models
{
    public class Bestelregel
    {
        public int BestellingId { get; set; }
        public int PizzaId { get; set; }
        public int Aantal { get; set; }

        public Bestelregel(int bestellingId, int pizzaId, int aantal)
        {
            BestellingId = bestellingId;
            PizzaId = pizzaId;
            Aantal = aantal;                
        }
    }
}
```

`Models/Bodem.cs`:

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

`Data/OefenData.cs`:

```csharp
using PizzaEntiteitenClassLibrary.Models;

namespace PizzaEntiteitenClassLibrary.Data
{
    public class OefenData
    {
        public static List<Pizza> Pizzas() => new()
        {
            new(1, "Margherita",       "Klassiek",    8.50m,  true,  false),
            new(2, "Funghi",           "Klassiek",    9.50m,  true,  false),
            new(3, "Salami",           "Klassiek",    10.50m, false, false),
            new(4, "Quattro Formaggi", "Kaas",        11.50m, true,  false),
            new(5, "Hawaii",           "Speciaal",    10.50m, false, false),
            new(6, "Pepperoni",        "Klassiek",    11.00m, false, true),
            new(7, "Tonno",            "Vis",         11.50m, false, false),
            new(8, "Vegetariana",      "Vegetarisch", 11.00m, true,  false),
            new(9, "Shoarma",          "Speciaal",    12.50m, false, true),
        };

        public static List<Bestelregel> Regels() => new()
        {
            new(1, 1, 2), new(1, 6, 1), new(2, 5, 2), new(3, 4, 1), new(3, 8, 1),
            new(4, 1, 1), new(4, 3, 2), new(5, 9, 2), new(5, 2, 1),
        };
    }
}
```

</details>

**Stap 3 - `PizzaOefenenMetLINQ`**

1. Voeg een **Console App** toe met de naam `PizzaOefenenMetLINQ`.
2. **Add > Project Reference** > `PizzaEntiteitenClassLibrary`.

`Program.cs` komt er zo uit te zien, zie *Waar schrijf je je code?* hieronder.

**Stap 4 - `PizzaClient`** (pas nodig bij het lesvoorbeeld)

1. Voeg een **Console App** toe met de naam `PizzaClient`.
2. **Manage NuGet Packages** > installeer `Microsoft.Data.SqlClient`. Krijg je de waarschuwing `NU1903` over `Microsoft.Bcl.Cryptography`, installeer dan ook de nieuwste versie van dat package.

<details>
<summary>Program.cs van PizzaClient</summary>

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

</details>

**Stap 5 - `PizzaEF`** (pas nodig bij het lesvoorbeeld)

1. Voeg een **Console App** toe met de naam `PizzaEF`.
2. **Add > Project Reference** > `PizzaEntiteitenClassLibrary`.
3. **Manage NuGet Packages** > installeer `Microsoft.EntityFrameworkCore.SqlServer`, versie **10.x**.
4. Maak de map `Data` en voeg daarin `PizzaContext.cs` toe.

Maak **geen** navigatieproperties: dat doe je later zelf.

<details>
<summary>PizzaContext.cs en Program.cs van PizzaEF</summary>

`Data/PizzaContext.cs`:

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

</details>

<details>
<summary>Liever de terminal? Alle projecten in één keer</summary>

```powershell
dotnet new sln -n PizzafabriekLINQ
```

```powershell
dotnet new classlib -n PizzaEntiteitenClassLibrary -f net10.0
```

```powershell
dotnet new console -n PizzaOefenenMetLINQ -f net10.0 --use-program-main
```

```powershell
dotnet new console -n PizzaClient -f net10.0 --use-program-main
```

```powershell
dotnet new console -n PizzaEF -f net10.0 --use-program-main
```

```powershell
dotnet sln add PizzaEntiteitenClassLibrary PizzaOefenenMetLINQ PizzaClient PizzaEF
```

```powershell
dotnet add PizzaOefenenMetLINQ reference PizzaEntiteitenClassLibrary
```

```powershell
dotnet add PizzaEF reference PizzaEntiteitenClassLibrary
```

```powershell
dotnet add PizzaClient package Microsoft.Data.SqlClient
```

```powershell
dotnet add PizzaEF package Microsoft.EntityFrameworkCore.SqlServer --version "10.*"
```

</details>

### Waar schrijf je je code?

In `Program.cs`, binnen `Main`:

```csharp
using PizzaEntiteitenClassLibrary.Data;

namespace PizzaOefenenMetLINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var pizzas = OefenData.Pizzas();
            var regels = OefenData.Regels();

            // jouw opdrachten komen hier
        }
    }
}
```

Alle opdrachten staan in dezelfde `Main`. Geef elke variabele daarom een eigen naam.

### SQL zonder database

In niveau 1 en 2 is er nog geen database. Schrijf je SQL alsof deze twee tabellen bestaan:

| Tabel | Kolommen |
|---|---|
| `Pizzas` | `Id`, `Naam`, `Categorie`, `Prijs`, `Vegetarisch`, `Pikant` |
| `Bestelregels` | `BestellingId`, `PizzaId`, `Aantal` |

## LINQ stap voor stap ⭐ Basis

Lees dit voordat je aan opdracht 1.1 begint. Typ de voorbeelden na in `Program.cs`.

### Wat doet `Select`?

`Select` bepaalt **wat je van elk item wilt hebben**, net als het stuk achter `SELECT` in SQL.

> In deze lijst heet de eigenschap `Naam`. In de database (vanaf niveau 4) heet de kolom `PizzaNaam`, dus `SELECT PizzaNaam FROM Pizzas` wordt daar `db.Pizzas.Select(p => p.PizzaNaam)`.

```sql
SELECT Naam FROM Pizzas
```

```csharp
var namen = pizzas.Select(p => p.Naam);

foreach (var naam in namen)
    Console.WriteLine(naam);
```

| Onderdeel | Betekenis | In SQL |
|---|---|---|
| `pizzas` | De lijst waar je mee begint | `FROM Pizzas` |
| `.Select(...)` | Kies wat je per item wilt | `SELECT` |
| `p` | Eén pizza uit de lijst. De naam mag je zelf kiezen | een alias |
| `=>` | Lees als: "geef voor deze `p` ..." | |
| `p.Naam` | Wat je terug wilt | `Naam` |

### Stap voor stap uitbreiden

**Stap 1 - Eén kolom** ⭐

```sql
SELECT Naam FROM Pizzas
```

```csharp
pizzas.Select(p => p.Naam)
```

**Stap 2 - Alle kolommen** ⭐ Je hebt geen `Select` nodig: de lijst zelf bevat al alles.

```sql
SELECT * FROM Pizzas
```

```csharp
pizzas.ToList()
```

**Stap 3 - Meer kolommen** ⭐ Met `new { ... }` maak je ter plekke een object met precies die velden.

```sql
SELECT Naam, Prijs FROM Pizzas
```

```csharp
pizzas.Select(p => new { p.Naam, p.Prijs })
```

#### Wanneer gebruik je `new`?

`Select` geeft per pizza precies **één ding** terug. Dat bepaalt of je `new` nodig hebt.

| Wat wil je | Code | Elk resultaat is |
|---|---|---|
| Eén waarde | `Select(p => p.Naam)` | een `string`: **geen** `new` |
| Het hele object | geen `Select` | een `Pizza`: **geen** `new` |
| Twee of meer waarden | `Select(p => new { p.Naam, p.Prijs })` | een nieuw object met `Naam` en `Prijs`: **wel** `new` |

`new { ... }` maakt een object zonder class (een **anoniem type**). Je pakt de waarden met de naam: `r.Naam`, `r.Prijs`. Wil je een veld anders noemen of iets uitrekenen, dan schrijf je de naam erbij: `new { p.Naam, InclFooi = p.Prijs + 1m }`.

SQL doet dit vanzelf met `SELECT Naam, Prijs`. In C# zeg je zelf dat die twee waarden samen één resultaat zijn.

**Stap 4 - Filteren** ⭐

```sql
SELECT Naam FROM Pizzas
WHERE Categorie = 'Klassiek'
```

```csharp
pizzas
    .Where(p => p.Categorie == "Klassiek")
    .Select(p => p.Naam)
```

Uitkomst: Margherita, Funghi, Salami, Pepperoni.

**Stap 5 - Twee voorwaarden** ⭐ `AND` wordt `&&`, `OR` wordt `||`, `=` wordt `==`.

```sql
SELECT Naam FROM Pizzas
WHERE Categorie = 'Klassiek' AND Prijs > 9
```

```csharp
pizzas
    .Where(p => p.Categorie == "Klassiek" && p.Prijs > 9m)
    .Select(p => p.Naam)
```

**Stap 6 - Sorteren** ⭐

```sql
SELECT Naam FROM Pizzas
WHERE Categorie = 'Klassiek'
ORDER BY Naam DESC
```

```csharp
pizzas
    .Where(p => p.Categorie == "Klassiek")
    .OrderByDescending(p => p.Naam)
    .Select(p => p.Naam)
```

**Stap 7 - Alleen de eerste paar** ⭐⭐

```sql
SELECT TOP 2 Naam FROM Pizzas
WHERE Categorie = 'Klassiek'
ORDER BY Naam DESC
```

```csharp
pizzas
    .Where(p => p.Categorie == "Klassiek")
    .OrderByDescending(p => p.Naam)
    .Select(p => p.Naam)
    .Take(2)
```

Uitkomst: Salami, Pepperoni.

### Wat is chaining?

Chaining is **methodes achter elkaar zetten met een punt**. Elke methode krijgt de uitkomst van de vorige, als een lopende band:

```mermaid
flowchart LR
    A["pizzas<br/>9 pizza's"] -->|"Where"| B["4 klassieke pizza's"]
    B -->|"OrderByDescending"| C["4 pizza's, gesorteerd"]
    C -->|"Select"| D["4 namen (string)"]
    D -->|"Take(2)"| E["2 namen"]
```

Dit is precies hetzelfde, maar dan met tussenstappen:

```csharp
var klassiek   = pizzas.Where(p => p.Categorie == "Klassiek");
var gesorteerd = klassiek.OrderByDescending(p => p.Naam);
var namen      = gesorteerd.Select(p => p.Naam);
var eersteTwee = namen.Take(2);
```

Onthoud:

- **De volgorde telt.** Na `Select(p => p.Naam)` heb je alleen nog teksten. Een `Where(p => p.Prijs > 9m)` kan daarna niet meer. Daarom staat `Select` meestal achteraan.
- **De oorspronkelijke lijst verandert niet.** Je krijgt steeds een nieuwe uitkomst.
- **Sommige methodes sluiten de ketting af**, omdat ze geen lijst teruggeven: `Count()` en `Sum()` geven een getal, `First()` geeft één item, `Any()` geeft `true` of `false`. `ToList()` maakt er een echte lijst van.

Loop je vast? Schrijf eerst de tussenstappen en kijk na elke stap wat erin zit.

### Spiekbriefje

| SQL | LINQ |
|---|---|
| `WHERE` | `Where` |
| `SELECT kolom` | `Select` |
| `ORDER BY ... DESC` | `OrderBy`, `OrderByDescending`, `ThenBy` |
| `TOP 4` | `Take(4)` |
| `TOP 1` | `First`, `FirstOrDefault` |
| `EXISTS` | `Any` |
| `COUNT`, `SUM`, `AVG` | `Count`, `Sum`, `Average` |
| `GROUP BY` | `GroupBy` |
| `HAVING` | `Where` ná `GroupBy` |
| `JOIN` | `Join`, of in EF een navigatieproperty |

> Let op de volgorde: in SQL staat `SELECT` vooraan, in LINQ zet je `Select` meestal **achteraan**.

### Opdracht 1.1 - Vegetarisch

**Moeilijkheid:** ⭐ Basis

Toon de namen van alle vegetarische pizza's.

**SQL** en daarna **LINQ**. **Tip:** `Where`, `Select`.

**Controleer:** Margherita, Funghi, Quattro Formaggi, Vegetariana.

<details>
<summary><b>Uitwerking 1.1</b></summary>

**SQL**

```sql
SELECT Naam FROM Pizzas WHERE Vegetarisch = 1;
```

**LINQ**

```csharp
var vegetarisch = pizzas
    .Where(p => p.Vegetarisch)
    .Select(p => p.Naam);

Console.WriteLine(string.Join(", ", vegetarisch));
```

</details>

### Opdracht 1.2 - Budget

**Moeilijkheid:** ⭐ Basis

Toon naam en prijs van alle pizza's van **€ 10,50 of minder**. Sorteer op prijs, en bij gelijke prijs op naam.

**Controleer:** Margherita, Funghi, Hawaii, Salami.

<details>
<summary><b>Uitwerking 1.2</b></summary>

**SQL**

```sql
SELECT Naam, Prijs FROM Pizzas WHERE Prijs <= 10.50 ORDER BY Prijs, Naam;
```

**LINQ**

```csharp
var budget = pizzas
    .Where(p => p.Prijs <= 10.50m)
    .OrderBy(p => p.Prijs)
    .ThenBy(p => p.Naam)
    .Select(p => new { p.Naam, p.Prijs });

foreach (var p in budget)
    Console.WriteLine($"{p.Naam} {p.Prijs}");
```

</details>

### Opdracht 1.3 - De duurste

**Moeilijkheid:** ⭐ Basis

Toon de naam van de duurste pizza.

**Controleer:** Shoarma.

<details>
<summary><b>Uitwerking 1.3</b></summary>

**SQL**

```sql
SELECT TOP 1 Naam FROM Pizzas ORDER BY Prijs DESC;
```

**LINQ**

```csharp
var duurste = pizzas
    .OrderByDescending(p => p.Prijs)
    .Select(p => p.Naam)
    .First();

Console.WriteLine(duurste);
```

**Alle pizza's met de hoogste prijs** (handig als er meer dan één de duurste is)

```csharp
var hoogstePrijs = pizzas.Max(p => p.Prijs);
var duurstePizzas = pizzas.Where(p => p.Prijs == hoogstePrijs).ToList();
```

</details>

### Opdracht 1.4 - Vragen met ja, nee of een getal

**Moeilijkheid:** ⭐⭐ Gemiddeld

1. Is er een pizza die pikant én vegetarisch is?
2. Kosten alle pizza's minder dan € 15?
3. Hoeveel pikante pizza's zijn er?

In LINQ is elk antwoord **één** regel. Hoe doe je vraag 2 in SQL?

**Tip:** `Any`, `All`, `Count`.

**Controleer:** nee, ja, 2.

<details>
<summary><b>Uitwerking 1.4</b></summary>

**SQL**

```sql
SELECT COUNT(*) FROM Pizzas WHERE Pikant = 1 AND Vegetarisch = 1;   -- groter dan 0 = ja
SELECT COUNT(*) FROM Pizzas WHERE Prijs >= 15;                      -- 0 = ja, alles is goedkoper
SELECT COUNT(*) FROM Pizzas WHERE Pikant = 1;
```

**LINQ**

```csharp
bool pikantEnVega = pizzas.Any(p => p.Pikant && p.Vegetarisch);
bool allesOnder15 = pizzas.All(p => p.Prijs < 15m);
int aantalPikant  = pizzas.Count(p => p.Pikant);

Console.WriteLine($"{pikantEnVega} {allesOnder15} {aantalPikant}");
```

In SQL bestaat `All` niet. Je draait de vraag om: tel de pizza's die **niet** voldoen. Is dat 0, dan voldoen ze allemaal.

</details>

### Opdracht 1.5 - Gemiddelde

**Moeilijkheid:** ⭐ Basis

Bereken de gemiddelde prijs, afgerond op twee decimalen.

**Controleer:** 10,72.

<details>
<summary><b>Uitwerking 1.5</b></summary>

**SQL**

```sql
SELECT CAST(AVG(Prijs) AS DECIMAL(6,2)) FROM Pizzas;
```

**LINQ**

```csharp
decimal gemiddeld = pizzas.Average(p => p.Prijs);

Console.WriteLine(gemiddeld.ToString("F2"));
```

</details>

---

## Niveau 2 - Groeperen en combineren

Werk verder in `PizzaOefenenMetLINQ`.

### Uitleg: query syntax ⭐⭐

LINQ kun je op twee manieren schrijven. Tot nu toe gebruikte je **method syntax** (punten en `=>`). **Query syntax** lijkt meer op SQL. Ze doen precies hetzelfde.

```csharp
// method syntax
var a = pizzas.Where(p => p.Vegetarisch).Select(p => p.Naam);

// query syntax
var b = from p in pizzas
        where p.Vegetarisch
        select p.Naam;
```

| SQL | Query syntax |
|---|---|
| `FROM Pizzas p` | `from p in pizzas` (staat **vooraan**) |
| `JOIN Bestelregels r ON r.PizzaId = p.Id` | `join r in regels on p.Id equals r.PizzaId` |
| `WHERE` | `where` |
| `ORDER BY x DESC` | `orderby x descending` |
| `GROUP BY p.Categorie` | `group p by p.Categorie into g` |
| `SELECT` | `select` (staat **achteraan**) |

Goed om te weten:

- `select` is verplicht (of de query eindigt op `group`).
- Voor `new` geldt dezelfde regel: `select p.Naam` zonder, `select new { p.Naam, p.Prijs }` met.
- Bij `join` gebruik je `equals`, niet `==`. Links staat de sleutel van de eerste lijst.
- `Take`, `Count`, `First` en `ToList` bestaan niet in query syntax. Zet de query tussen haakjes: `(from ... select ...).Take(4)`.

Vuistregel: bij een simpele filter is method syntax korter, bij `join` en `group by` leest query syntax vaak makkelijker.

### Uitleg: groeperen ⭐⭐

`GroupBy` maakt stapeltjes. Elke groep heeft een `Key` (waarop je groepeert) en bevat de pizza's van dat stapeltje.

```sql
SELECT Vegetarisch, COUNT(*) FROM Pizzas GROUP BY Vegetarisch
```

```csharp
var groepen = pizzas.GroupBy(p => p.Vegetarisch);

foreach (var groep in groepen)
    Console.WriteLine($"{groep.Key}: {groep.Count()}");
```

Uitkomst: `True: 4` en `False: 5`.

### Opdracht 2.1 - Per categorie

**Moeilijkheid:** ⭐⭐ Gemiddeld

Toon per categorie het aantal pizza's en de gemiddelde prijs.

**Tip:** `GroupBy`. Elke groep heeft een `Key` en is zelf weer een lijst.

**Controleer:**

| Categorie | Aantal | Gemiddeld |
|---|---|---|
| Kaas | 1 | 11,50 |
| Klassiek | 4 | 9,88 |
| Speciaal | 2 | 11,50 |
| Vegetarisch | 1 | 11,00 |
| Vis | 1 | 11,50 |

<details>
<summary><b>Uitwerking 2.1</b></summary>

**SQL**

```sql
SELECT Categorie, COUNT(*) AS Aantal, CAST(AVG(Prijs) AS DECIMAL(6,2)) AS Gemiddeld
FROM Pizzas GROUP BY Categorie ORDER BY Categorie;
```

**LINQ**

```csharp
var perCategorie = pizzas
    .GroupBy(p => p.Categorie)
    .OrderBy(g => g.Key)
    .Select(g => new
    {
        Categorie = g.Key,
        Aantal = g.Count(),
        Gemiddeld = g.Average(p => p.Prijs)
    });

foreach (var c in perCategorie)
    Console.WriteLine($"{c.Categorie} {c.Aantal} {c.Gemiddeld:F2}");
```

**Hetzelfde in query syntax**

```csharp
var perCategorie =
    from p in pizzas
    group p by p.Categorie into g
    orderby g.Key
    select new
    {
        Categorie = g.Key,
        Aantal = g.Count(),
        Gemiddeld = g.Average(p => p.Prijs)
    };
```

</details>

### Uitleg: twee lijsten koppelen ⭐⭐

`Join` werkt als `JOIN ... ON` in SQL. Je geeft vier dingen mee:

```csharp
eersteLijst.Join(
    tweedeLijst,
    a => a.Sleutel,            // ON: sleutel uit de eerste lijst
    b => b.Sleutel,            //     sleutel uit de tweede lijst
    (a, b) => new { ... });    // SELECT: wat wil je van beide hebben
```

### Opdracht 2.2 - Bestelregels met namen

**Moeilijkheid:** ⭐⭐ Gemiddeld

Een bestelregel kent alleen een `PizzaId`. Toon per regel het bestelnummer, de pizzanaam, het aantal en het bedrag (aantal × prijs). Toon daaronder het totaal van alle regels.

**Tip:** `Join`.

**Controleer:** 9 regels, totaal € 135,50.

<details>
<summary><b>Uitwerking 2.2</b></summary>

**SQL**

```sql
SELECT r.BestellingId, p.Naam, r.Aantal, r.Aantal * p.Prijs AS Bedrag
FROM Bestelregels r JOIN Pizzas p ON p.Id = r.PizzaId;
SELECT SUM(r.Aantal * p.Prijs) FROM Bestelregels r JOIN Pizzas p ON p.Id = r.PizzaId;
```

**LINQ**

```csharp
var metNaam = regels
    .Join(pizzas,
          r => r.PizzaId,      // sleutel in de regel
          p => p.Id,           // sleutel in de pizza
          (r, p) => new
          {
              r.BestellingId,
              p.Naam,
              r.Aantal,
              Bedrag = r.Aantal * p.Prijs
          })
    .ToList();

foreach (var r in metNaam)
    Console.WriteLine($"{r.BestellingId} {r.Naam} {r.Aantal} {r.Bedrag}");

Console.WriteLine($"Totaal: {metNaam.Sum(r => r.Bedrag)}");
```

**Hetzelfde in query syntax**

```csharp
var metNaam =
    from r in regels
    join p in pizzas on r.PizzaId equals p.Id
    select new
    {
        r.BestellingId,
        p.Naam,
        r.Aantal,
        Bedrag = r.Aantal * p.Prijs
    };
```

</details>

### Opdracht 2.3 - Toppers

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Toon de 4 meest verkochte pizza's (som van `Aantal`). Sorteer bij een gelijk aantal op naam.

**Controleer:** Margherita 3, Hawaii 2, Salami 2, Shoarma 2.

<details>
<summary><b>Uitwerking 2.3</b></summary>

**SQL**

```sql
SELECT TOP 4 p.Naam, SUM(r.Aantal) AS Totaal
FROM Bestelregels r JOIN Pizzas p ON p.Id = r.PizzaId
GROUP BY p.Naam ORDER BY Totaal DESC, p.Naam;
```

**LINQ**

```csharp
var toppers = regels
    .Join(pizzas, r => r.PizzaId, p => p.Id, (r, p) => new { p.Naam, r.Aantal })
    .GroupBy(x => x.Naam)
    .Select(g => new { Naam = g.Key, Totaal = g.Sum(x => x.Aantal) })
    .OrderByDescending(x => x.Totaal)
    .ThenBy(x => x.Naam)
    .Take(4);

foreach (var t in toppers)
    Console.WriteLine($"{t.Naam} {t.Totaal}");
```

Lees van boven naar beneden: koppelen, groeperen, optellen, sorteren, de eerste 4 pakken.

**Hetzelfde in query syntax**

```csharp
var toppers = (
    from r in regels
    join p in pizzas on r.PizzaId equals p.Id
    group r.Aantal by p.Naam into g
    orderby g.Sum() descending, g.Key
    select new { Naam = g.Key, Totaal = g.Sum() }
).Take(4);
```

`group r.Aantal by p.Naam` betekent: maak stapeltjes per naam en leg in elk stapeltje alleen de aantallen.

**Eenvoudiger, zonder `Join` en `GroupBy`:** tel per pizza de aantallen uit de regels op.

```csharp
var besteld = pizzas
    .Select(p => new
    {
        p.Naam,
        Totaal = regels.Where(r => r.PizzaId == p.Id).Sum(r => r.Aantal)
    })
    .OrderByDescending(x => x.Totaal)
    .ThenBy(x => x.Naam)
    .Take(4)
    .ToList();
```

</details>

### Uitleg: een query in een query ⭐⭐⭐

Met `Any` binnen een `Where` stel je per pizza een extra vraag aan een andere lijst. In SQL is dat `EXISTS`.

```sql
-- pizza's die een keer met meer dan 1 tegelijk besteld zijn
SELECT Naam FROM Pizzas p
WHERE EXISTS (SELECT 1 FROM Bestelregels r WHERE r.PizzaId = p.Id AND r.Aantal > 1)
```

```csharp
pizzas
    .Where(p => regels.Any(r => r.PizzaId == p.Id && r.Aantal > 1))
    .Select(p => p.Naam)
```

Uitkomst: Margherita, Salami, Hawaii, Shoarma.

### Opdracht 2.4 - Winkeldochter

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Welke pizza is nooit besteld?

**Controleer:** Tonno.

<details>
<summary><b>Uitwerking 2.4</b></summary>

**SQL**

```sql
SELECT p.Naam FROM Pizzas p
WHERE NOT EXISTS (SELECT 1 FROM Bestelregels r WHERE r.PizzaId = p.Id);
```

**LINQ**

```csharp
var nooitBesteld = pizzas
    .Where(p => !regels.Any(r => r.PizzaId == p.Id))
    .Select(p => p.Naam);

Console.WriteLine(string.Join(", ", nooitBesteld));
```

Lees het zo: "geef de pizza's waarvoor **geen** bestelregel bestaat". De `Any` binnen de `Where` is de subquery.

</details>

### Opdracht 2.5 - Voorspel eerst, draai daarna

**Moeilijkheid:** ⭐⭐ Gemiddeld

Hier hoef je geen SQL te schrijven. Schrijf op wat je verwacht, en voer dan pas uit:

```csharp
var goedkoop = pizzas.Where(p => p.Prijs < 10m);
var lijst = goedkoop.ToList();

pizzas.Add(new(10, "Marinara", "Klassiek", 7.00m, true, false));

Console.WriteLine($"{goedkoop.Count()} {lijst.Count}");
```

Leg in één of twee zinnen uit waarom de twee getallen verschillen.

<details>
<summary><b>Uitwerking 2.5</b></summary>

De uitvoer is `3 2`.

`goedkoop` is alleen een **query** (een recept). Bij `Count()` wordt hij opnieuw uitgevoerd, en dan staat Marinara er ook in. `lijst` is door `ToList()` al vastgelegd vóórdat Marinara werd toegevoegd.

</details>

---

## Niveau 3 - EF Core zonder SQL Server

Nu staat de data in een **SQLite**-database: een gewoon bestand. Je LINQ blijft bijna gelijk, maar EF Core vertaalt hem naar SQL.

### Project aanmaken in VS2026

1. Klik met rechts op de **solution** > **Add > New Project**.
2. Kies **Console App**, naam `PizzafabriekLINQ.Sqlite`, **.NET 10**.
3. Klik met rechts op het nieuwe project > **Add > Project Reference** > vink `PizzaEntiteitenClassLibrary` aan.
4. Klik met rechts op het nieuwe project > **Manage NuGet Packages** > **Browse**, zoek `Microsoft.EntityFrameworkCore.Sqlite` en installeer de nieuwste **10.x**-versie.
5. Klik met rechts op het project > **Set as Startup Project**.

<details>
<summary>Liever de terminal?</summary>

```powershell
dotnet new console -n PizzafabriekLINQ.Sqlite -f net10.0
```

```powershell
dotnet sln add PizzafabriekLINQ.Sqlite
```

```powershell
dotnet add PizzafabriekLINQ.Sqlite reference PizzaEntiteitenClassLibrary
```

```powershell
dotnet add PizzafabriekLINQ.Sqlite package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"
```

</details>

De classes en de oefendata hoef je niet te kopiëren: je gebruikt ze uit de Class Library.

Voeg een class `PizzaContext.cs` toe en vervang de inhoud door:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PizzaEntiteitenClassLibrary.Models;

public class PizzaContext : DbContext
{
    public DbSet<Pizza> Pizzas => Set<Pizza>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite("Data Source=pizza.db")
               // toont elke SQL-opdracht in de console
               .LogTo(Console.WriteLine,
                      new[] { DbLoggerCategory.Database.Command.Name },
                      LogLevel.Information);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Bodem hoort bij de SQL Server-database, niet bij deze oefening
        modelBuilder.Ignore<Bodem>();
    }
}
```

Begin `Program.cs` zo:

```csharp
using PizzaEntiteitenClassLibrary.Data;
using PizzaEntiteitenClassLibrary.Models;

using var db = new PizzaContext();

db.Database.EnsureDeleted();     // alleen om te oefenen: elke start een schone database
db.Database.EnsureCreated();
db.Pizzas.AddRange(OefenData.Pizzas());
db.SaveChanges();
db.ChangeTracker.Clear();
```

### Opdracht 3.1 - Jouw SQL tegen die van EF

**Moeilijkheid:** ⭐ Basis

Pak je SQL van opdracht 1.1, 1.2, 1.3 en 1.5 erbij. Voer de LINQ opnieuw uit, nu op `db.Pizzas`, en zoek in de console de SQL op.

**Controleer:** dezelfde uitkomsten als in niveau 1. Je ziet in de SQL ook de kolom `BodemId`; die is hier altijd 0. Welke verschillen zie je tussen jouw SQL en die van EF Core?

<details>
<summary><b>Uitwerking 3.1</b></summary>

**LINQ**

```csharp
db.Pizzas.Where(p => p.Vegetarisch).Select(p => p.Naam).ToList();
db.Pizzas.Where(p => p.Prijs <= 10.50m).OrderBy(p => p.Prijs).ThenBy(p => p.Naam).ToList();
db.Pizzas.OrderByDescending(p => p.Prijs).Select(p => p.Naam).First();
db.Pizzas.Average(p => p.Prijs);
```

EF Core zet namen tussen aanhalingstekens, gebruikt een alias (`"p"`), gebruikt parameters (`@p0`) en schrijft `LIMIT 1` in plaats van `TOP 1`, omdat dit SQLite is.

</details>

### Opdracht 3.2 - Waar wordt er gefilterd?

**Moeilijkheid:** ⭐⭐ Gemiddeld

Schrijf eerst op welke SQL je bij `a` en bij `b` verwacht. Voer dan uit:

```csharp
var a = db.Pizzas.Where(p => p.Pikant).ToList();
var b = db.Pizzas.AsEnumerable().Where(p => p.Pikant).ToList();
```

Welke haalt alle rijen op? Waarom maakt dat uit bij 100.000 pizza's?

<details>
<summary><b>Uitwerking 3.2</b></summary>

Bij `a` staat het filter in de SQL (`WHERE "p"."Pikant"`): de database doet het werk. Bij `b` haalt EF Core **alle** rijen op en filtert C# daarna. Bij 100.000 pizza's gaat dan alles onnodig over de lijn en het geheugen in.

</details>

### Opdracht 3.3 - Wanneer gaat de query weg?

**Moeilijkheid:** ⭐⭐ Gemiddeld

Voorspel na welke letter de SQL verschijnt:

```csharp
var query = db.Pizzas.Where(p => p.Prijs > 10);
Console.WriteLine("A");
query = query.OrderBy(p => p.Naam);
Console.WriteLine("B");
var lijst = query.ToList();
Console.WriteLine("C");
```

<details>
<summary><b>Uitwerking 3.3</b></summary>

De SQL verschijnt **na `B` en vóór `C`**, bij `ToList()`. Daarvoor bouw je de query alleen op.

</details>

### Opdracht 3.4 - Wijzigen

**Moeilijkheid:** ⭐⭐ Gemiddeld

Schrijf eerst de `INSERT`, `UPDATE` en `DELETE` in SQL voor:

1. De pizza Marinara toevoegen (€ 7,00, vegetarisch).
2. De prijs van Margherita verhogen naar € 9,00.
3. Marinara weer verwijderen.

Doe daarna hetzelfde met EF Core. Geef bij het toevoegen `0` als id. Roep na elke stap `SaveChanges()` aan en vergelijk de SQL.

**Controleer:** er zijn weer 9 pizza's en Margherita kost € 9,00.

<details>
<summary><b>Uitwerking 3.4</b></summary>

**SQL**

```sql
INSERT INTO Pizzas (Naam, Categorie, Prijs, Vegetarisch, Pikant) VALUES ('Marinara', 'Klassiek', 7.00, 1, 0);
UPDATE Pizzas SET Prijs = 9.00 WHERE Naam = 'Margherita';
DELETE FROM Pizzas WHERE Naam = 'Marinara';
```

**EF Core**

```csharp
var marinara = new Pizza(0, "Marinara", "Klassiek", 7.00m, true, false);
db.Pizzas.Add(marinara);
db.SaveChanges();

var margherita = db.Pizzas.Single(p => p.Naam == "Margherita");
margherita.Prijs = 9.00m;
db.SaveChanges();

db.Pizzas.Remove(marinara);
db.SaveChanges();
```

</details>

### Opdracht 3.5 - Niet vertaalbaar

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Zet onderaan `Program.cs`:

```csharp
public static class Hulp
{
    public static bool IsDuur(Pizza p) => p.Prijs > 11;
}
```

Voer `db.Pizzas.Where(p => Hulp.IsDuur(p)).ToList();` uit. Lees de foutmelding, leg uit wat er misgaat en los het op.

<details>
<summary><b>Uitwerking 3.5</b></summary>

Je krijgt een `InvalidOperationException`: EF Core kan niet in je eigen methode kijken en er dus geen SQL van maken. Schrijf de voorwaarde in de query zelf:

```csharp
db.Pizzas.Where(p => p.Prijs > 11).ToList();
```

</details>

### Opdracht 3.6 - Navigatieproperties

**Moeilijkheid:** ⭐⭐ Gemiddeld

In niveau 2 koppelde je bestelregels en pizza's met `Join`. EF Core kan dat voor je doen, als de classes van elkaar weten. Dat regel je met **navigatieproperties**:

```mermaid
erDiagram
    Pizza ||--o{ Bestelregel : "heeft"
    Pizza {
        int Id PK
        string Naam
    }
    Bestelregel {
        int BestellingId PK
        int PizzaId PK,FK
        int Aantal
    }
```

| Property | In class | Betekenis |
|---|---|---|
| `Pizza` | `Bestelregel` | Elke regel hoort bij **één** pizza |
| `Bestelregels` | `Pizza` | Een pizza komt voor in **veel** regels |

`PizzaId` is de **foreign key**. EF Core herkent die vanzelf aan de naam.

**Stap 1 - Open de classes**

De classes staan in `PizzaEntiteitenClassLibrary/Models`. `Bestelregel` en `Regels()` heb je daar al.

**Stap 2 - Voeg de navigatieproperties toe**

In `Pizza` (laat de rest staan):

```csharp
public List<Bestelregel> Bestelregels { get; set; } = new();
```

In `Bestelregel`:

```csharp
public Pizza Pizza { get; set; } = null!;
```

**Stap 3 - Vertel EF Core over de tabel**

Voeg in `PizzaContext` een `DbSet` toe:

```csharp
public DbSet<Bestelregel> Bestelregels => Set<Bestelregel>();
```

En voeg in de bestaande methode `OnModelCreating` deze regel toe:

```csharp
modelBuilder.Entity<Bestelregel>().HasKey(r => new { r.BestellingId, r.PizzaId });
```

Elke tabel heeft een primaire sleutel nodig. `Bestelregel` heeft geen `Id`, dus vertel je dat de sleutel uit twee kolommen bestaat. Haal deze regel eens weg en lees de foutmelding.

**Stap 4 - Vul de tabel**

Zet in `Program.cs`, vóór `db.SaveChanges()`:

```csharp
db.Bestelregels.AddRange(OefenData.Regels());
```

**Stap 5 - Query zonder `Join`**

Schrijf eerst de SQL, dan de LINQ:

1. Toon per bestelregel het bestelnummer, de pizzanaam en het aantal.
2. Toon de pizza's die nooit besteld zijn.

Vergelijk met jouw code van 2.2 en 2.4, en bekijk de SQL die EF Core maakt. Waar is de `JOIN` gebleven?

**Controleer:** 9 regels; alleen Tonno is nooit besteld.

<details>
<summary><b>Uitwerking 3.6</b></summary>

**SQL**

```sql
SELECT r.BestellingId, p.Naam, r.Aantal
FROM Bestelregels r JOIN Pizzas p ON p.Id = r.PizzaId;

SELECT p.Naam FROM Pizzas p
WHERE NOT EXISTS (SELECT 1 FROM Bestelregels r WHERE r.PizzaId = p.Id);
```

**LINQ**

```csharp
var regels = db.Bestelregels
    .Select(r => new { r.BestellingId, r.Pizza.Naam, r.Aantal })
    .ToList();

var nooitBesteld = db.Pizzas
    .Where(p => !p.Bestelregels.Any())
    .Select(p => p.Naam)
    .ToList();

Console.WriteLine($"{regels.Count} {string.Join(", ", nooitBesteld)}");
```

`r.Pizza.Naam` wordt in SQL een `JOIN`, `p.Bestelregels.Any()` wordt een `EXISTS`. Je hoeft zelf niet meer te zeggen welke kolommen bij elkaar horen.

</details>

---

## Niveau 4 - EF Core op de Pizzafabriek

Nu gebruik je de echte database. De EF-classes komen in een **Class Library**, zodat je ze in niveau 4, 5 en 6 alle drie kunt gebruiken.

Dit is een **tweede** Class Library, naast `PizzaEntiteitenClassLibrary`. In `PizzaEF` schreef je de context en de mapping zelf; hier laat je EF Core alles genereren. De classes in deze nieuwe library maak je niet zelf: EF Core genereert ze uit de database, en ze hebben de namen van de tabellen en kolommen.

```mermaid
flowchart LR
    A["PizzafabriekLINQ.Queries<br/>Console App"] --> D["PizzafabriekLINQ.Data<br/>Class Library"]
    B["PizzafabriekLINQ.Api<br/>Web API"] --> D
    C["PizzafabriekLINQ.Mvc<br/>MVC"] --> D
    D --> S[("SQL Server<br/>Pizzafabriek")]
```

### Stap 1 - De Class Library maken

1. Klik met rechts op de solution > **Add > New Project**.
2. Kies **Class Library** (C#), naam `PizzafabriekLINQ.Data`, **.NET 10**.
3. Verwijder `Class1.cs`.
4. **Manage NuGet Packages**: installeer in dit project, allebei versie **10.x**:
   - `Microsoft.EntityFrameworkCore.SqlServer`
   - `Microsoft.EntityFrameworkCore.Design`

<details>
<summary>Liever de terminal?</summary>

```powershell
dotnet new classlib -n PizzafabriekLINQ.Data -f net10.0
```

```powershell
dotnet sln add PizzafabriekLINQ.Data
```

```powershell
dotnet add PizzafabriekLINQ.Data package Microsoft.EntityFrameworkCore.SqlServer --version "10.*"
```

```powershell
dotnet add PizzafabriekLINQ.Data package Microsoft.EntityFrameworkCore.Design --version "10.*"
```

</details>

### Stap 2 - Scaffolden (database first)

Scaffolden doe je in de terminal. Klik met rechts op `PizzafabriekLINQ.Data` > **Open in Terminal**.

Heb je `dotnet ef` nog niet, installeer het dan eerst:

```powershell
dotnet tool install --global dotnet-ef --version "10.*"
```

Genereer daarna de classes:

```powershell
dotnet ef dbcontext scaffold "Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context-dir . --context PizzafabriekContext --no-onconfiguring --no-pluralize --table Bodems --table Pizzas --table Ingredienten --table PizzaIngredienten --table Klanten --table Bestellingen --table Bestelregels
```

Door `--no-pluralize` heten de classes precies zo als de tabellen: de class `Pizzas` is dus **één** pizza, en `db.Pizzas` is de hele tabel.

Open de classes en zoek de **navigatieproperties**. Teken op papier hoe je van een `Bestellingen`-object bij de namen van de bestelde pizza's komt.

### Stap 3 - De Console App

1. **Add > New Project** > **Console App**, naam `PizzafabriekLINQ.Queries`, **.NET 10**.
2. Klik met rechts op dit project > **Add > Project Reference** > vink `PizzafabriekLINQ.Data` aan.
3. Kies **Set as Startup Project**.

<details>
<summary>Liever de terminal?</summary>

```powershell
dotnet new console -n PizzafabriekLINQ.Queries -f net10.0
```

```powershell
dotnet sln add PizzafabriekLINQ.Queries
```

```powershell
dotnet add PizzafabriekLINQ.Queries reference PizzafabriekLINQ.Data
```

</details>

Begin `Program.cs` zo:

```csharp
using Microsoft.EntityFrameworkCore;
using PizzafabriekLINQ.Data;

var options = new DbContextOptionsBuilder<PizzafabriekContext>()
    .UseSqlServer("Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True")
    .Options;

using var db = new PizzafabriekContext(options);
```

### Je SQL uitvoeren

Vanaf nu kun je je SQL echt draaien. Dat kan in VS2026:

1. Kies **View > SQL Server Object Explorer**.
2. Voeg zo nodig `localhost` toe (**Add SQL Server**).
3. Klap **Databases** open, klik met rechts op **Pizzafabriek** > **New Query**.
4. Typ je query en voer hem uit met **Ctrl+Shift+E**.

SQL Server Management Studio mag ook.

Wil je de SQL van EF Core zien, zet dan `ToQueryString()` achter je query, vóór `ToList()`:

```csharp
var query = db.Pizzas.Where(p => p.Vegetarisch);
Console.WriteLine(query.ToQueryString());
```

> De uitkomsten hieronder gelden voor de database zoals het SQL-script hem aanmaakt. Heb je er al data in veranderd, dan kunnen ze afwijken.

Bij elke opdracht: **eerst SQL in een New Query, uitkomst controleren, dan LINQ.**

### Uitleg: navigatieproperties in plaats van `JOIN` ⭐⭐

In opdracht 3.6 schreef je ze zelf; bij het scaffolden maakt EF Core ze voor je. Je loopt met een punt van het ene object naar het andere:

| Je schrijft | Je krijgt | Soort |
|---|---|---|
| `pizza.Bodem.BodemNaam` | De naam van de bodem | één object |
| `bestelling.Klant.Voornaam` | De voornaam van de klant | één object |
| `pizza.PizzaIngredienten` | De ingrediëntregels van die pizza | een lijst |

Op zo'n lijst gebruik je weer LINQ, bijvoorbeeld `bestelling.Bestelregels.Count()`. EF Core maakt er zelf de `JOIN` van.

### Opdracht 4.1 - Pizza met bodem

**Moeilijkheid:** ⭐ Basis

Toon alle pizzanamen met de naam van de bodem, op alfabet. In SQL heb je een `JOIN` nodig. In LINQ niet: gebruik `Select` en de navigatie `Bodem`.

**Controleer:** 15 pizza's; de eerste is BBQ Chicken op Thick crust.

<details>
<summary><b>Uitwerking 4.1</b></summary>

**SQL**

```sql
SELECT p.PizzaNaam, b.BodemNaam
FROM Pizzas p JOIN Bodems b ON b.BodemID = p.BodemID
ORDER BY p.PizzaNaam;
```

**LINQ**

```csharp
var lijst = db.Pizzas
    .OrderBy(p => p.PizzaNaam)
    .Select(p => new { p.PizzaNaam, p.Bodem.BodemNaam })
    .ToList();
```

</details>

### Opdracht 4.2 - Wat zit er op een Hawaii?

**Moeilijkheid:** ⭐⭐ Gemiddeld

Toon de ingrediënten met hun hoeveelheid. Over welke drie tabellen gaat je SQL?

**Controleer:** Ananas 80, Ham 80, Mozzarella 150, Tomatensaus 80.

<details>
<summary><b>Uitwerking 4.2</b></summary>

**SQL**

```sql
SELECT i.IngredientNaam, pi.Hoeveelheid
FROM Pizzas p
JOIN PizzaIngredienten pi ON pi.PizzaID = p.PizzaID
JOIN Ingredienten i ON i.IngredientID = pi.IngredientID
WHERE p.PizzaNaam = 'Hawaii'
ORDER BY i.IngredientNaam;
```

**LINQ**

```csharp
var hawaii = db.PizzaIngredienten
    .Where(pi => pi.Pizza.PizzaNaam == "Hawaii")
    .OrderBy(pi => pi.Ingredient.IngredientNaam)
    .Select(pi => new { pi.Ingredient.IngredientNaam, pi.Hoeveelheid })
    .ToList();
```

</details>

### Opdracht 4.3 - Waar zit salami op?

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Toon alle pizza's met het ingrediënt `Salami`.

**Tip:** `EXISTS` in SQL wordt `Any` binnen `Where`.

**Controleer:** Calzone, Diavola, Quattro Stagioni, Salami.

<details>
<summary><b>Uitwerking 4.3</b></summary>

**SQL**

```sql
SELECT p.PizzaNaam FROM Pizzas p
WHERE EXISTS (SELECT 1 FROM PizzaIngredienten pi
              JOIN Ingredienten i ON i.IngredientID = pi.IngredientID
              WHERE pi.PizzaID = p.PizzaID AND i.IngredientNaam = 'Salami')
ORDER BY p.PizzaNaam;
```

**LINQ**

```csharp
var metSalami = db.Pizzas
    .Where(p => p.PizzaIngredienten.Any(pi => pi.Ingredient.IngredientNaam == "Salami"))
    .OrderBy(p => p.PizzaNaam)
    .Select(p => p.PizzaNaam)
    .ToList();
```

</details>

### Opdracht 4.4 - Openstaande bestellingen

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Toon van elke bestelling die niet `Afgeleverd` of `Geannuleerd` is: nummer, volledige klantnaam, status en het aantal pizza's.

**Controleer:**

| Nr | Klant | Status | Pizza's |
|---|---|---|---|
| 10 | Emma de Jong | Onderweg | 3 |
| 11 | Jan Jansen | In bereiding | 3 |
| 12 | Lucas van Dijk | In behandeling | 3 |

<details>
<summary><b>Uitwerking 4.4</b></summary>

**SQL**

```sql
SELECT b.BestellingID, k.Voornaam + ' ' + k.Achternaam AS Klant, b.Status, SUM(r.Aantal) AS Pizzas
FROM Bestellingen b
JOIN Klanten k ON k.KlantID = b.KlantID
JOIN Bestelregels r ON r.BestellingID = b.BestellingID
WHERE b.Status NOT IN ('Afgeleverd', 'Geannuleerd')
GROUP BY b.BestellingID, b.Besteldatum, k.Voornaam, k.Achternaam, b.Status
ORDER BY b.Besteldatum;
```

**LINQ**

```csharp
var open = db.Bestellingen
    .Where(b => b.Status != "Afgeleverd" && b.Status != "Geannuleerd")
    .OrderBy(b => b.Besteldatum)
    .Select(b => new
    {
        b.BestellingId,
        Klant = b.Klant.Voornaam + " " + b.Klant.Achternaam,
        b.Status,
        Aantal = b.Bestelregels.Sum(r => r.Aantal)
    })
    .ToList();
```

</details>

### Opdracht 4.5 - Top 5

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

De 5 meest verkochte pizza's, zonder geannuleerde bestellingen. Sorteer bij een gelijk aantal op naam.

**Controleer:** Margherita 6, Pepperoni 6, Parma 4, BBQ Chicken 2, Diavola 2.

<details>
<summary><b>Uitwerking 4.5</b></summary>

**SQL**

```sql
SELECT TOP 5 p.PizzaNaam, SUM(r.Aantal) AS Totaal
FROM Bestelregels r
JOIN Pizzas p ON p.PizzaID = r.PizzaID
JOIN Bestellingen b ON b.BestellingID = r.BestellingID
WHERE b.Status <> 'Geannuleerd'
GROUP BY p.PizzaNaam
ORDER BY Totaal DESC, p.PizzaNaam;
```

**LINQ**

```csharp
var top5 = db.Bestelregels
    .Where(r => r.Bestelling.Status != "Geannuleerd")
    .GroupBy(r => r.Pizza.PizzaNaam)
    .Select(g => new { PizzaNaam = g.Key, Totaal = g.Sum(r => r.Aantal) })
    .OrderByDescending(x => x.Totaal)
    .ThenBy(x => x.PizzaNaam)
    .Take(5)
    .ToList();
```

**Hetzelfde in query syntax**

```csharp
var top5 = (
    from r in db.Bestelregels
    where r.Bestelling.Status != "Geannuleerd"
    group r by r.Pizza.PizzaNaam into g
    select new { PizzaNaam = g.Key, Totaal = g.Sum(r => r.Aantal) } into x
    orderby x.Totaal descending, x.PizzaNaam
    select x
).Take(5).ToList();
```

`into x` geeft het resultaat van de `select` een naam, zodat je er daarna op kunt sorteren. Geen `join` nodig: de navigatie `r.Pizza` doet dat.

</details>

### Opdracht 4.6 - Beste klanten

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Toon **alle** klanten met het aantal afgeleverde bestellingen en het totaalbedrag daarvan. Hoogste bedrag eerst. Klanten zonder afgeleverde bestelling tonen € 0.

Welke `JOIN` heb je in SQL nodig, en waar zet je het filter op status?

**Controleer:** 10 klanten; bovenaan Jan met 2 bestellingen en € 60,50.

<details>
<summary><b>Uitwerking 4.6</b></summary>

**SQL**

```sql
SELECT k.Voornaam, COUNT(b.BestellingID) AS Aantal, COALESCE(SUM(b.Totaalbedrag), 0) AS Totaal
FROM Klanten k
LEFT JOIN Bestellingen b ON b.KlantID = k.KlantID AND b.Status = 'Afgeleverd'
GROUP BY k.KlantID, k.Voornaam
ORDER BY Totaal DESC;
```

**LINQ**

```csharp
var klanten = db.Klanten
    .Select(k => new
    {
        k.Voornaam,
        Aantal = k.Bestellingen.Count(b => b.Status == "Afgeleverd"),
        Totaal = k.Bestellingen
                  .Where(b => b.Status == "Afgeleverd")
                  .Sum(b => b.Totaalbedrag) ?? 0
    })
    .OrderByDescending(x => x.Totaal)
    .ToList();
```

</details>

### Opdracht 4.7 - Detective: klopt de kassa?

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Bereken per niet-geannuleerde bestelling: som van (aantal × prijs) + bezorgkosten − korting. Toon de bestellingen waarbij dit **niet** gelijk is aan `Totaalbedrag`.

**Controleer:** 10 van de 11 bestellingen wijken af. Welke klopt wel? Wat zegt dit over het opslaan van een totaalbedrag in een tabel?

<details>
<summary><b>Uitwerking 4.7</b></summary>

**SQL**

```sql
SELECT b.BestellingID, b.Totaalbedrag,
       SUM(r.Aantal * r.Prijs) + b.Bezorgkosten - COALESCE(b.Korting, 0) AS Berekend
FROM Bestellingen b
JOIN Bestelregels r ON r.BestellingID = b.BestellingID
WHERE b.Status <> 'Geannuleerd'
GROUP BY b.BestellingID, b.Totaalbedrag, b.Bezorgkosten, b.Korting
HAVING b.Totaalbedrag <> SUM(r.Aantal * r.Prijs) + b.Bezorgkosten - COALESCE(b.Korting, 0)
ORDER BY b.BestellingID;
```

**LINQ**

```csharp
var controle = db.Bestellingen
    .Where(b => b.Status != "Geannuleerd")
    .Select(b => new
    {
        b.BestellingId,
        b.Totaalbedrag,
        Berekend = b.Bestelregels.Sum(r => r.Aantal * r.Prijs)
                   + b.Bezorgkosten - (b.Korting ?? 0)
    })
    .ToList();

var fout = controle.Where(x => x.Totaalbedrag != x.Berekend).OrderBy(x => x.BestellingId).ToList();
```

Alleen bestelling 4 klopt. Een opgeslagen totaal kan uit de pas lopen met de regels: bereken het in de code, of werk het bij elke wijziging bij.

</details>

### Opdracht 4.8 - Marge

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

Bereken per pizza de kostprijs van de ingrediënten (hoeveelheid × prijs per eenheid) en de marge ten opzichte van de verkoopprijs. Laagste marge eerst.

**Controleer:** bovenaan Shoarma (marge € 1,20), onderaan Parma (€ 5,40).

<details>
<summary><b>Uitwerking 4.8</b></summary>

**SQL**

```sql
SELECT p.PizzaNaam, p.Verkoopprijs,
       SUM(pi.Hoeveelheid * i.PrijsPerEenheid) AS Kost,
       p.Verkoopprijs - SUM(pi.Hoeveelheid * i.PrijsPerEenheid) AS Marge
FROM Pizzas p
JOIN PizzaIngredienten pi ON pi.PizzaID = p.PizzaID
JOIN Ingredienten i ON i.IngredientID = pi.IngredientID
GROUP BY p.PizzaID, p.PizzaNaam, p.Verkoopprijs
ORDER BY Marge;
```

**LINQ**

```csharp
var marges = db.Pizzas
    .Select(p => new
    {
        p.PizzaNaam,
        p.Verkoopprijs,
        Kost = p.PizzaIngredienten.Sum(pi => pi.Hoeveelheid * pi.Ingredient.PrijsPerEenheid)
    })
    .ToList()
    .Select(x => new { x.PizzaNaam, x.Verkoopprijs, x.Kost, Marge = x.Verkoopprijs - x.Kost })
    .OrderBy(x => x.Marge)
    .ToList();
```

</details>

### Opdracht 4.9 - Include of Select?

**Moeilijkheid:** ⭐⭐ Gemiddeld

Haal de Hawaii op **met** bodem en ingrediënten via `Include` en `ThenInclude`. Vergelijk de SQL met die van jezelf en met die van opdracht 4.2. Welke haalt meer kolommen op? Wanneer kies je `Include`, en wanneer `Select`?

<details>
<summary><b>Uitwerking 4.9</b></summary>

**LINQ**

```csharp
var pizza = db.Pizzas
    .Include(p => p.Bodem)
    .Include(p => p.PizzaIngredienten)
        .ThenInclude(pi => pi.Ingredient)
    .AsNoTracking()
    .Single(p => p.PizzaNaam == "Hawaii");
```

`Include` haalt complete objecten op, met alle kolommen; handig als je ze gaat wijzigen. `Select` haalt alleen de gevraagde kolommen op; handig als je alleen leest.

</details>

---

## Niveau 5 - Web API

### Project aanmaken in VS2026

1. **Add > New Project** > **ASP.NET Core Web API**.
2. Naam `PizzafabriekLINQ.Api`.
3. Kies **.NET 10**, Authentication type **None**.
4. Vink **Use controllers** en **Enable OpenAPI support** aan. Vink **Configure for HTTPS** uit.
5. **Add > Project Reference** > `PizzafabriekLINQ.Data`.
6. Verwijder `WeatherForecast.cs` en `Controllers/WeatherForecastController.cs`.
7. **Set as Startup Project**.

<details>
<summary>Liever de terminal?</summary>

```powershell
dotnet new webapi -n PizzafabriekLINQ.Api -f net10.0 --use-controllers --no-https
```

```powershell
dotnet sln add PizzafabriekLINQ.Api
```

```powershell
dotnet add PizzafabriekLINQ.Api reference PizzafabriekLINQ.Data
```

</details>

### De database aanmelden

In `appsettings.json`:

```json
"ConnectionStrings": {
  "Pizzafabriek": "Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True"
}
```

In `Program.cs`, vóór `builder.Build()` (met `using Microsoft.EntityFrameworkCore;` en `using PizzafabriekLINQ.Data;` bovenaan):

```csharp
builder.Services.AddDbContext<PizzafabriekContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Pizzafabriek")));
```

Nieuwe controller: rechtsklik op `Controllers` > **Add > Controller** > **API Controller - Empty**. Je controller krijgt de context via de constructor:

```csharp
[ApiController]
[Route("api/[controller]")]
public class PizzasController(PizzafabriekContext db) : ControllerBase
{
}
```

> **Regel voor niveau 5:** geef nooit een EF-class terug. De navigatieproperties verwijzen heen en weer, waardoor het omzetten naar JSON vastloopt. Maak **DTO's** (kleine records met alleen wat de client nodig heeft) en vul die met `Select`.

> Mist VS2026 een `using`, zet je cursor op het rode woord en druk **Ctrl+.**. In de uitwerkingen zijn de `using`-regels weggelaten.

### Testen

Open het bestand `PizzafabriekLINQ.Api.http` in je project, vervang de `weatherforecast`-regel en klik op **Send request**:

```http
GET {{PizzafabriekLINQ.Api_HostAddress}}/api/pizzas
Accept: application/json
```

Ook hier geldt: **eerst de SQL**, dan het endpoint.

### Opdracht 5.1 - GET /api/pizzas

**Moeilijkheid:** ⭐ Basis

Geef id, naam, categorie en prijs, op naam gesorteerd. Gebruik `async` en `ToListAsync()`.

<details>
<summary><b>Uitwerking 5.1</b></summary>

**SQL**

```sql
SELECT PizzaID, PizzaNaam, Categorie, Verkoopprijs FROM Pizzas ORDER BY PizzaNaam;
```

**C#** (in `PizzasController`; de records zet je in een map `Dtos`)

```csharp
public record PizzaDto(int Id, string Naam, string Categorie, decimal Prijs);

[HttpGet]
public async Task<ActionResult<List<PizzaDto>>> Get()
{
    return await db.Pizzas
        .OrderBy(p => p.PizzaNaam)
        .Select(p => new PizzaDto(p.PizzaId, p.PizzaNaam, p.Categorie, p.Verkoopprijs))
        .ToListAsync();
}
```

</details>

### Opdracht 5.2 - Filteren

**Moeilijkheid:** ⭐⭐ Gemiddeld

Maak drie optionele queryparameters: `vegetarisch`, `maxPrijs` en `zoek`.

Bedenk eerst: hoe schrijf je in SQL een `WHERE` waarbij elk filter mag ontbreken? En wat gebruik je voor "naam bevat"? In LINQ bouw je de query stap voor stap op en voer je hem **pas aan het eind** uit:

```csharp
var query = db.Pizzas.AsQueryable();
// voeg hier per ingevulde parameter een Where toe
```

**Controleer:**

- `/api/pizzas?vegetarisch=true&maxPrijs=11` geeft Funghi, Margherita, Vegetariana.
- `/api/pizzas?zoek=quattro` geeft Quattro Formaggi en Quattro Stagioni.

<details>
<summary><b>Uitwerking 5.2</b></summary>

**SQL**

```sql
DECLARE @vegetarisch BIT = 1, @maxPrijs DECIMAL(6,2) = 11, @zoek NVARCHAR(50) = NULL;
SELECT PizzaID, PizzaNaam, Categorie, Verkoopprijs FROM Pizzas
WHERE (@vegetarisch IS NULL OR Vegetarisch = @vegetarisch)
  AND (@maxPrijs IS NULL OR Verkoopprijs <= @maxPrijs)
  AND (@zoek IS NULL OR PizzaNaam LIKE '%' + @zoek + '%')
ORDER BY PizzaNaam;
```

**C#** (vervangt de `Get` van 5.1)

```csharp
[HttpGet]
public async Task<ActionResult<List<PizzaDto>>> Get(bool? vegetarisch, decimal? maxPrijs, string? zoek)
{
    var query = db.Pizzas.AsQueryable();

    if (vegetarisch is not null)
        query = query.Where(p => p.Vegetarisch == vegetarisch);
    if (maxPrijs is not null)
        query = query.Where(p => p.Verkoopprijs <= maxPrijs);
    if (!string.IsNullOrWhiteSpace(zoek))
        query = query.Where(p => p.PizzaNaam.Contains(zoek));

    return await query
        .OrderBy(p => p.PizzaNaam)
        .Select(p => new PizzaDto(p.PizzaId, p.PizzaNaam, p.Categorie, p.Verkoopprijs))
        .ToListAsync();
}
```

</details>

### Opdracht 5.3 - GET /api/pizzas/{id}

**Moeilijkheid:** ⭐⭐ Gemiddeld

Geef naam, bodem, prijs en de lijst met ingrediëntnamen. Bestaat de pizza niet, geef dan `404`.

Hoeveel rijen geeft jouw SQL voor één pizza? En hoeveel objecten geeft je API terug?

**Controleer:** id 5 is Hawaii met 4 ingrediënten; id 999 geeft 404.

<details>
<summary><b>Uitwerking 5.3</b></summary>

**SQL**

```sql
SELECT p.PizzaNaam, b.BodemNaam, p.Verkoopprijs, i.IngredientNaam
FROM Pizzas p
JOIN Bodems b ON b.BodemID = p.BodemID
LEFT JOIN PizzaIngredienten pi ON pi.PizzaID = p.PizzaID
LEFT JOIN Ingredienten i ON i.IngredientID = pi.IngredientID
WHERE p.PizzaID = 5;
```

**C#**

```csharp
public record PizzaDetailDto(int Id, string Naam, string Bodem, decimal Prijs, List<string> Ingredienten);

[HttpGet("{id:int}")]
public async Task<ActionResult<PizzaDetailDto>> GetById(int id)
{
    var pizza = await db.Pizzas
        .Where(p => p.PizzaId == id)
        .Select(p => new PizzaDetailDto(
            p.PizzaId, p.PizzaNaam, p.Bodem.BodemNaam, p.Verkoopprijs,
            p.PizzaIngredienten.Select(pi => pi.Ingredient.IngredientNaam).ToList()))
        .FirstOrDefaultAsync();

    return pizza is null ? NotFound() : pizza;
}
```

SQL geeft één rij per ingrediënt (4 rijen voor Hawaii). Je API geeft **één** object met daarin een lijst van 4.

</details>

### Opdracht 5.4 - GET /api/bestellingen/{id}

**Moeilijkheid:** ⭐⭐ Gemiddeld

Geef klantnaam, status, totaalbedrag en de regels (pizzanaam, aantal, prijs).

<details>
<summary><b>Uitwerking 5.4</b></summary>

**SQL**

```sql
SELECT b.BestellingID, k.Voornaam + ' ' + k.Achternaam AS Klant, b.Status, b.Totaalbedrag,
       p.PizzaNaam, r.Aantal, r.Prijs
FROM Bestellingen b
JOIN Klanten k ON k.KlantID = b.KlantID
JOIN Bestelregels r ON r.BestellingID = b.BestellingID
JOIN Pizzas p ON p.PizzaID = r.PizzaID
WHERE b.BestellingID = 1
ORDER BY r.Regelnummer;
```

**C#** (in `BestellingenController`, met `using PizzafabriekLINQ.Data.Models;`)

```csharp
public record RegelDto(string Pizza, int Aantal, decimal Prijs);
public record BestellingDto(int Id, string Klant, string Status, decimal Totaalbedrag, List<RegelDto> Regels);

[HttpGet("{id:int}")]
public async Task<ActionResult<BestellingDto>> GetById(int id)
{
    var bestelling = await db.Bestellingen
        .Where(b => b.BestellingId == id)
        .Select(b => new BestellingDto(
            b.BestellingId,
            b.Klant.Voornaam + " " + b.Klant.Achternaam,
            b.Status,
            b.Totaalbedrag ?? 0,
            b.Bestelregels
                .OrderBy(r => r.Regelnummer)
                .Select(r => new RegelDto(r.Pizza.PizzaNaam, r.Aantal, r.Prijs))
                .ToList()))
        .FirstOrDefaultAsync();

    return bestelling is null ? NotFound() : bestelling;
}
```

</details>

### Opdracht 5.5 - POST /api/bestellingen

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

De client stuurt alleen dit:

```json
{
  "klantId": 1,
  "regels": [
    { "pizzaId": 1, "aantal": 2 },
    { "pizzaId": 6, "aantal": 1 }
  ]
}
```

**Eerst SQL:** welke `INSERT`s en `SELECT`s zijn nodig, en in welke volgorde? Test ze zonder iets te bewaren:

```sql
BEGIN TRANSACTION;
    -- jouw INSERTs en SELECTs
ROLLBACK;
```

(Het bestelnummer dat je zo gebruikt, slaat SQL Server daarna over. Dat is niet erg.)

**Dan C#:**

1. Controleer dat er minstens één regel is en dat elk aantal minimaal 1 is.
2. Controleer dat de klant en alle pizza's bestaan. Zo niet: `400`.
3. Haal de prijzen **uit de database**. Waarom mag de client geen prijs meesturen?
4. Status `In behandeling`, bezorgkosten € 2,50, regelnummers vanaf 1.
5. Bereken het totaalbedrag.
6. Bewaar bestelling en regels met **één** `SaveChangesAsync()`.
7. Geef `201 Created` terug met het bestelnummer.

**Controleer:** het voorbeeld hierboven geeft een totaalbedrag van € 30,50. Haal de bestelling daarna op met 5.4.

<details>
<summary><b>Uitwerking 5.5</b></summary>

**SQL**

```sql
BEGIN TRANSACTION;
  INSERT INTO Bestellingen (KlantID, Besteldatum, Status, Bezorgkosten, Korting)
  VALUES (1, GETDATE(), 'In behandeling', 2.50, 0);
  DECLARE @id INT = SCOPE_IDENTITY();
  INSERT INTO Bestelregels (BestellingID, Regelnummer, PizzaID, Aantal, Prijs)
  SELECT @id, v.Regel, p.PizzaID, v.Aantal, p.Verkoopprijs
  FROM (VALUES (1, 1, 2), (2, 6, 1)) AS v(Regel, PizzaID, Aantal)
  JOIN Pizzas p ON p.PizzaID = v.PizzaID;
  UPDATE Bestellingen
  SET Totaalbedrag = Bezorgkosten + (SELECT SUM(Aantal * Prijs) FROM Bestelregels WHERE BestellingID = @id)
  WHERE BestellingID = @id;
  SELECT Totaalbedrag FROM Bestellingen WHERE BestellingID = @id;
ROLLBACK;
```

**C#**

```csharp
public record NieuweRegelDto(int PizzaId, int Aantal);
public record NieuweBestellingDto(int KlantId, List<NieuweRegelDto> Regels);

[HttpPost]
public async Task<ActionResult> Post(NieuweBestellingDto dto)
{
    if (dto.Regels.Count == 0 || dto.Regels.Any(r => r.Aantal < 1))
        return BadRequest("Een bestelling heeft minimaal een regel en elk aantal is minimaal 1.");

    if (!await db.Klanten.AnyAsync(k => k.KlantId == dto.KlantId))
        return BadRequest("Onbekende klant.");

    var ids = dto.Regels.Select(r => r.PizzaId).Distinct().ToList();
    var prijzen = await db.Pizzas
        .Where(p => ids.Contains(p.PizzaId))
        .ToDictionaryAsync(p => p.PizzaId, p => p.Verkoopprijs);

    if (prijzen.Count != ids.Count)
        return BadRequest("Onbekende pizza.");

    var bestelling = new Bestellingen
    {
        KlantId = dto.KlantId,
        Besteldatum = DateTime.Now,
        Status = "In behandeling",
        Bezorgkosten = 2.50m,
        Korting = 0,
        Bestelregels = dto.Regels.Select((r, i) => new Bestelregels
        {
            Regelnummer = i + 1,
            PizzaId = r.PizzaId,
            Aantal = r.Aantal,
            Prijs = prijzen[r.PizzaId]
        }).ToList()
    };
    bestelling.Totaalbedrag =
        bestelling.Bestelregels.Sum(r => r.Aantal * r.Prijs) + bestelling.Bezorgkosten;

    db.Bestellingen.Add(bestelling);
    await db.SaveChangesAsync();

    return CreatedAtAction(nameof(GetById), new { id = bestelling.BestellingId },
        new { bestelling.BestellingId, bestelling.Totaalbedrag });
}
```

De client mag geen prijs meesturen: iedereen kan het request aanpassen en zo zelf de prijs bepalen.

</details>

### Opdracht 5.6 - PUT /api/bestellingen/{id}/status

**Moeilijkheid:** ⭐⭐ Gemiddeld

Schrijf eerst de `UPDATE`. Wat gebeurt er in SQL als het nummer niet bestaat? Wat moet je API dan doen?

Alleen deze waarden zijn geldig (de database dwingt dat ook af): `In behandeling`, `In bereiding`, `Onderweg`, `Afgeleverd`, `Geannuleerd`.

**Controleer:** `Onderweg` geeft `204`, `Kwijt` geeft `400`.

<details>
<summary><b>Uitwerking 5.6</b></summary>

**SQL**

```sql
BEGIN TRANSACTION;
  UPDATE Bestellingen SET Status = 'Onderweg' WHERE BestellingID = 12;
ROLLBACK;
```

Bestaat het nummer niet, dan wijzigt SQL 0 rijen zonder foutmelding. Je API moet dan `404` geven.

**C#**

```csharp
public record StatusDto(string Status);

private static readonly string[] Statussen =
    ["In behandeling", "In bereiding", "Onderweg", "Afgeleverd", "Geannuleerd"];

[HttpPut("{id:int}/status")]
public async Task<ActionResult> PutStatus(int id, StatusDto dto)
{
    if (!Statussen.Contains(dto.Status))
        return BadRequest("Ongeldige status.");

    var bestelling = await db.Bestellingen.FindAsync(id);
    if (bestelling is null)
        return NotFound();

    bestelling.Status = dto.Status;
    await db.SaveChangesAsync();
    return NoContent();
}
```

</details>

---

## Niveau 6 - MVC

Dezelfde database en dezelfde LINQ, maar nu als website.

### Project aanmaken in VS2026

1. **Add > New Project** > **ASP.NET Core Web App (Model-View-Controller)**.
2. Naam `PizzafabriekLINQ.Mvc`, **.NET 10**, Authentication type **None**.
3. **Add > Project Reference** > `PizzafabriekLINQ.Data`.
4. **Set as Startup Project**.

<details>
<summary>Liever de terminal?</summary>

```powershell
dotnet new mvc -n PizzafabriekLINQ.Mvc -f net10.0
```

```powershell
dotnet sln add PizzafabriekLINQ.Mvc
```

```powershell
dotnet add PizzafabriekLINQ.Mvc reference PizzafabriekLINQ.Data
```

</details>

Meld de database aan zoals in niveau 5. Controllers maak je met **Add > Controller > MVC Controller - Empty**, views met **Add > View > Razor View - Empty**. Gebruik **ViewModels** voor wat je aan een view geeft.

### Opdracht 6.1 - Menu

**Moeilijkheid:** ⭐⭐ Gemiddeld

`/Pizzas` toont een tabel met naam, bodem en prijs, plus het aantal gevonden pizza's. Daarboven een zoekveld en een vinkje **Alleen vegetarisch**. Het formulier gebruikt `method="get"`.

**Eerst SQL:** combineer je queries van 4.1 en 5.2.

**Controleer:** zonder filter 15 pizza's, met het vinkje 4.

<details>
<summary><b>Uitwerking 6.1</b></summary>

**ViewModel**

```csharp
public record MenuItem(int Id, string Naam, string Bodem, decimal Prijs, bool Vegetarisch);
```

**Controller** (`PizzasController`)

```csharp
public async Task<IActionResult> Index(string? zoek, bool vegetarisch = false)
{
    var query = db.Pizzas.AsQueryable();

    if (!string.IsNullOrWhiteSpace(zoek))
        query = query.Where(p => p.PizzaNaam.Contains(zoek));
    if (vegetarisch)
        query = query.Where(p => p.Vegetarisch);

    var menu = await query
        .OrderBy(p => p.PizzaNaam)
        .Select(p => new MenuItem(p.PizzaId, p.PizzaNaam, p.Bodem.BodemNaam, p.Verkoopprijs, p.Vegetarisch))
        .ToListAsync();

    ViewData["Zoek"] = zoek;
    ViewData["Vegetarisch"] = vegetarisch;
    return View(menu);
}
```

**View** (`Views/Pizzas/Index.cshtml`)

```cshtml
@model List<PizzafabriekLINQ.Mvc.ViewModels.MenuItem>

<h1>Menu</h1>

<form method="get">
    <input type="text" name="zoek" value="@ViewData["Zoek"]" placeholder="Zoek op naam" />
    <label>
        <input type="checkbox" name="vegetarisch" value="true" checked="@((bool)ViewData["Vegetarisch"]!)" />
        Alleen vegetarisch
    </label>
    <button type="submit">Zoek</button>
</form>

<p>@Model.Count pizza's</p>

<table class="table">
    <tr><th>Pizza</th><th>Bodem</th><th>Prijs</th></tr>
    @foreach (var pizza in Model)
    {
        <tr>
            <td><a asp-action="Details" asp-route-id="@pizza.Id">@pizza.Naam</a></td>
            <td>@pizza.Bodem</td>
            <td>€ @pizza.Prijs.ToString("0.00")</td>
        </tr>
    }
</table>
```

</details>

### Opdracht 6.2 - Details

**Moeilijkheid:** ⭐⭐ Gemiddeld

Klik op een pizzanaam en je ziet beschrijving, bodem, prijs en ingrediënten.

<details>
<summary><b>Uitwerking 6.2</b></summary>

**ViewModel**

```csharp
public record PizzaDetails(string Naam, string Bodem, string? Beschrijving, decimal Prijs, List<string> Ingredienten);
```

**Controller**

```csharp
public async Task<IActionResult> Details(int id)
{
    var pizza = await db.Pizzas
        .Where(p => p.PizzaId == id)
        .Select(p => new PizzaDetails(
            p.PizzaNaam, p.Bodem.BodemNaam, p.Beschrijving, p.Verkoopprijs,
            p.PizzaIngredienten.Select(pi => pi.Ingredient.IngredientNaam).ToList()))
        .FirstOrDefaultAsync();

    return pizza is null ? NotFound() : View(pizza);
}
```

**View** (`Views/Pizzas/Details.cshtml`)

```cshtml
@model PizzafabriekLINQ.Mvc.ViewModels.PizzaDetails

<h1>@Model.Naam</h1>
<p>@Model.Beschrijving</p>
<p>Bodem: @Model.Bodem. Prijs: € @Model.Prijs.ToString("0.00")</p>

<ul>
    @foreach (var ingredient in Model.Ingredienten)
    {
        <li>@ingredient</li>
    }
</ul>

<a asp-action="Index">Terug naar het menu</a>
```

</details>

### Opdracht 6.3 - Keukenscherm

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

`/Bestellingen` toont de openstaande bestellingen (je SQL van 4.4). Elke regel heeft een knop **Volgende status**:

`In behandeling` → `In bereiding` → `Onderweg` → `Afgeleverd`

Gebruik een `POST`-action met `[ValidateAntiForgeryToken]` en daarna `RedirectToAction`. Waarom is een gewone link (GET) hier geen goed idee?

**Controleer:** een bestelling die op `Afgeleverd` komt, verdwijnt uit de lijst.

<details>
<summary><b>Uitwerking 6.3</b></summary>

**ViewModel**

```csharp
public record OpenBestelling(int Id, string Klant, DateTime Besteldatum, string Status, int AantalPizzas);
```

**Controller** (`BestellingenController`)

```csharp
public async Task<IActionResult> Index()
{
    var open = await db.Bestellingen
        .Where(b => b.Status != "Afgeleverd" && b.Status != "Geannuleerd")
        .OrderBy(b => b.Besteldatum)
        .Select(b => new OpenBestelling(
            b.BestellingId,
            b.Klant.Voornaam + " " + b.Klant.Achternaam,
            b.Besteldatum,
            b.Status,
            b.Bestelregels.Sum(r => r.Aantal)))
        .ToListAsync();

    return View(open);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Volgende(int id)
{
    var bestelling = await db.Bestellingen.FindAsync(id);
    if (bestelling is null)
        return NotFound();

    bestelling.Status = bestelling.Status switch
    {
        "In behandeling" => "In bereiding",
        "In bereiding" => "Onderweg",
        "Onderweg" => "Afgeleverd",
        _ => bestelling.Status
    };
    await db.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
```

**View** (`Views/Bestellingen/Index.cshtml`)

```cshtml
@model List<PizzafabriekLINQ.Mvc.ViewModels.OpenBestelling>

<h1>Openstaande bestellingen</h1>

<table class="table">
    <tr><th>Nr</th><th>Klant</th><th>Besteld</th><th>Pizza's</th><th>Status</th><th></th></tr>
    @foreach (var b in Model)
    {
        <tr>
            <td>@b.Id</td>
            <td>@b.Klant</td>
            <td>@b.Besteldatum.ToString("dd-MM HH:mm")</td>
            <td>@b.AantalPizzas</td>
            <td>@b.Status</td>
            <td>
                <form asp-action="Volgende" asp-route-id="@b.Id" method="post">
                    <button type="submit">Volgende status</button>
                </form>
            </td>
        </tr>
    }
</table>
```

Een GET mag niets wijzigen: een link kan door verversen, vooraf laden of een crawler ongemerkt worden aangeroepen.

</details>

### Opdracht 6.4 - Rapport

**Moeilijkheid:** ⭐⭐⭐ Uitdaging (optioneel voor beginners)

`/Rapport` toont per pizzacategorie het aantal verkochte pizza's en de omzet (aantal × prijs van de regel), zonder geannuleerde bestellingen. Hoogste omzet eerst.

**Eerst SQL**, met `GROUP BY`.

**Controleer (schone database):** Klassiek 19 stuks, € 195,00; Speciaal 10 stuks, € 125,00.

<details>
<summary><b>Uitwerking 6.4</b></summary>

**SQL**

```sql
SELECT p.Categorie, SUM(r.Aantal) AS Aantal, SUM(r.Aantal * r.Prijs) AS Omzet
FROM Bestelregels r
JOIN Pizzas p ON p.PizzaID = r.PizzaID
JOIN Bestellingen b ON b.BestellingID = r.BestellingID
WHERE b.Status <> 'Geannuleerd'
GROUP BY p.Categorie
ORDER BY Omzet DESC;
```

**ViewModel**

```csharp
public record CategorieOmzet(string Categorie, int Aantal, decimal Omzet);
```

**Controller** (`RapportController`)

```csharp
public async Task<IActionResult> Index()
{
    var omzet = await db.Bestelregels
        .Where(r => r.Bestelling.Status != "Geannuleerd")
        .GroupBy(r => r.Pizza.Categorie)
        .Select(g => new
        {
            Categorie = g.Key,
            Aantal = g.Sum(r => r.Aantal),
            Omzet = g.Sum(r => r.Aantal * r.Prijs)
        })
        .OrderByDescending(x => x.Omzet)
        .ToListAsync();

    return View(omzet.Select(x => new CategorieOmzet(x.Categorie, x.Aantal, x.Omzet)).ToList());
}
```

**View** (`Views/Rapport/Index.cshtml`)

```cshtml
@model List<PizzafabriekLINQ.Mvc.ViewModels.CategorieOmzet>

<h1>Omzet per categorie</h1>

<table class="table">
    <tr><th>Categorie</th><th>Verkocht</th><th>Omzet</th></tr>
    @foreach (var regel in Model)
    {
        <tr>
            <td>@regel.Categorie</td>
            <td>@regel.Aantal</td>
            <td>€ @regel.Omzet.ToString("0.00")</td>
        </tr>
    }
</table>
```

**Hetzelfde in query syntax** (vervangt de query in de `Index`-action)

```csharp
var omzet = await (
    from r in db.Bestelregels
    where r.Bestelling.Status != "Geannuleerd"
    group r by r.Pizza.Categorie into g
    select new
    {
        Categorie = g.Key,
        Aantal = g.Sum(r => r.Aantal),
        Omzet = g.Sum(r => r.Aantal * r.Prijs)
    } into x
    orderby x.Omzet descending
    select x
).ToListAsync();
```

</details>

---

## Extra uitdagingen

- Laat het MVC-project de **Web API** aanroepen met `HttpClient`, in plaats van zelf de database te gebruiken. Wat wint en verlies je?
- Voeg paginering toe aan `GET /api/pizzas` met `Skip` en `Take`. Hoe doe je dat in SQL?
- Maak `GET /api/ingredienten/bijbestellen`: voorraad kleiner dan of gelijk aan 1,2 × de minimumvoorraad. Vergelijk met de view `vw_VoorraadWaarschuwingen`.
- Waarom is `AsNoTracking()` zinvol als je alleen leest, en waarom niet nodig als je met `Select` naar een DTO schrijft?

---

## Klaar als je dit kunt

- [ ] Ik kan bij een vraag eerst de SQL bedenken en die daarna naar LINQ vertalen.
- [ ] Ik kan filteren, sorteren, groeperen en combineren met LINQ.
- [ ] Ik kan uitleggen wanneer een query echt wordt uitgevoerd.
- [ ] Ik kan uitleggen wat het verschil is tussen `IEnumerable` en `IQueryable`.
- [ ] Ik kan met EF Core lezen, toevoegen, wijzigen en verwijderen.
- [ ] Ik kan uitleggen wat een navigatieproperty en een foreign key zijn.
- [ ] Ik kan gerelateerde data ophalen met `Select` of `Include`.
- [ ] Ik heb een Web API en/of MVC-site gebouwd op SQL Server.
