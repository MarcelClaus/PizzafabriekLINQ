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


            Console.WriteLine("Toon alleen de pizzanamen met LINQ");

            Console.WriteLine();
            Console.WriteLine("Toon alleen de vegetarische pizza's met LINQ");



            Console.WriteLine();
            Console.WriteLine("Toon alleen de duurste pizza's met LINQ");


        
        }
    }
}