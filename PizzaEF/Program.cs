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

            foreach (var pizza in pizzas)
            {
                Console.WriteLine($"{pizza.Naam} - {pizza.BodemNaam}");
            }

            //Maak commentaar van bovenstaande pizzas en gebruik nu Include om pizzas op te halen;

        }
    }
}
