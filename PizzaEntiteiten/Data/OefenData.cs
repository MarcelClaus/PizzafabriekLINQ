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

        public static List<Klant> Klanten() => new()
    {
        new() { KlantId = 1,  Voornaam = "Jan",    Achternaam = "Jansen" },
        new() { KlantId = 2,  Voornaam = "Marie",  Achternaam = "Pietersen" },
        new() { KlantId = 3,  Voornaam = "Peter",  Achternaam = "de Vries" },
        new() { KlantId = 4,  Voornaam = "Lisa",   Achternaam = "Bakker" },
        new() { KlantId = 5,  Voornaam = "Ahmed",  Achternaam = "Hassan" },
        new() { KlantId = 6,  Voornaam = "Sophie", Achternaam = "Vermeulen" },
        new() { KlantId = 7,  Voornaam = "Tom",    Achternaam = "Willems" },
        new() { KlantId = 8,  Voornaam = "Emma",   Achternaam = "de Jong" },
        new() { KlantId = 9,  Voornaam = "Lucas",  Achternaam = "van Dijk" },
        new() { KlantId = 10, Voornaam = "Sara",   Achternaam = "Mulder" },
    };

        // De bestellingen 1 t/m 5, passend bij de regels hierboven
        public static List<Bestelling> Bestellingen() => new()
    {
        new() { BestellingId = 1, KlantId = 1, Status = "Afgeleverd" },
        new() { BestellingId = 2, KlantId = 2, Status = "Afgeleverd" },
        new() { BestellingId = 3, KlantId = 3, Status = "Afgeleverd" },
        new() { BestellingId = 4, KlantId = 1, Status = "Afgeleverd" },
        new() { BestellingId = 5, KlantId = 4, Status = "Afgeleverd" },
    };

    }
}
