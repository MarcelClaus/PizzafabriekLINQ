using Microsoft.EntityFrameworkCore;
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

            //foreach (var pizza in pizzas)
            //{
            //    Console.WriteLine($"{pizza.Naam} - {pizza.BodemNaam}");
            //}

            //Maak commentaar van bovenstaande pizzas en gebruik nu Include om pizzas op te halen;

            var pizzas2 = db.Pizzas.Include(p => p.Bodem);

            foreach (var p in pizzas2)
            {
                Console.WriteLine($"{p.Naam}, {p.Bodem.BodemNaam}");
            }

            Console.WriteLine();
            Console.WriteLine("Welke klanten hebben pizza Hawaii besteld?");

            // SELECT DISTINCT K.Voornaam, K.Achternaam
            // FROM Klanten K
            // JOIN Bestellingen B ON B.KlantID = K.KlantID
            // JOIN Bestelregels BR ON BR.BestellingID = B.BestellingID
            // JOIN Pizzas P ON P.PizzaID = BR.PizzaID
            // WHERE P.PizzaNaam = 'Hawaii'

            // Where bepaalt WELKE klanten terugkomen (wordt een WHERE EXISTS in SQL).
            // Include en ThenInclude bepalen welke gerelateerde data meekomt:
            // klant -> bestellingen -> regels -> pizza.
            var hawaiiKlanten = db.Klanten
                .Include(k => k.Bestellingen)
                    .ThenInclude(b => b.Regels)
                        .ThenInclude(r => r.Pizza)
                .Where(k => k.Bestellingen.Any(b => b.Regels.Any(r => r.Pizza.Naam == "Hawaii")))
                .ToList();

            foreach (var klant in hawaiiKlanten)
            {
                Console.WriteLine($"{klant.Voornaam} {klant.Achternaam}: {klant.Bestellingen.Count} bestelling(en)");
            }

        }
    }
}
