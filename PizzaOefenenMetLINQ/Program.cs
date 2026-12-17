using PizzaEntiteitenClassLibrary.Data;

namespace PizzaOefenenMetLINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var pizzas = OefenData.Pizzas();
            var regels = OefenData.Regels();

            Console.WriteLine("Is pizza Hawaii besteld?");
            var result = pizzas.Any(p => p.Naam == "Hawaii");

            Console.WriteLine("Toon alleen de pizzanamen met LINQ");

            Console.WriteLine();
            Console.WriteLine("Toon alleen de vegetarische pizza's met LINQ");
            var veggies = pizzas.Where(p => p.Vegetarisch == true);


            Console.WriteLine();
            Console.WriteLine("Toon alleen de duurste pizza's met LINQ");

            Console.WriteLine();
            Console.WriteLine("Welke klanten hebben pizza Hawaii besteld?");

            // Eerst de SQL: welke tabellen heb je nodig en hoe zitten ze aan elkaar?
            //
            // SELECT DISTINCT K.Voornaam, K.Achternaam
            // FROM Klanten K
            // JOIN Bestellingen B ON B.KlantID = K.KlantID
            // JOIN Bestelregels BR ON BR.BestellingID = B.BestellingID
            // JOIN Pizzas P ON P.PizzaID = BR.PizzaID
            // WHERE P.PizzaNaam = 'Hawaii'
            //
            // In de database heten de kolommen PizzaID en PizzaNaam. In onze class
            // heten ze Id en Naam, dus in LINQ schrijf je p.Id en p.Naam.
            //
            // Elke JOIN wordt in LINQ een "join ... on ... equals ...".
            // WHERE wordt "where" en SELECT wordt "select". De volgorde is anders:
            // in LINQ begin je met "from" en eindig je met "select".

            var klanten = OefenData.Klanten();
            var bestellingen = OefenData.Bestellingen();

            var hawaiiKlanten =
                (from k in klanten
                 join b in bestellingen on k.KlantId equals b.KlantId
                 join br in regels on b.BestellingId equals br.BestellingId
                 join p in pizzas on br.PizzaId equals p.Id
                 where p.Naam == "Hawaii"
                 select $"{k.Voornaam} {k.Achternaam}")
                .Distinct()
                .ToList();

            foreach (var klant in hawaiiKlanten)
            {
                Console.WriteLine(klant);
            }

        }
    }
}