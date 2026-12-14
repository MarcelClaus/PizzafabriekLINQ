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
