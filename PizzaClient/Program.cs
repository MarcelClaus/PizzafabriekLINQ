using Microsoft.Data.SqlClient;

namespace PizzaClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var connectionString =
                "Server=localhost;Database=Pizzafabriek;Trusted_Connection=True;TrustServerCertificate=True";

            var sql =  """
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
