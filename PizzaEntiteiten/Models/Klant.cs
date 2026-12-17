namespace PizzaEntiteitenClassLibrary.Models
{
    public class Klant
    {
        public int KlantId { get; set; }
        public string Voornaam { get; set; } = "";
        public string Achternaam { get; set; } = "";
        public List<Bestelling> Bestellingen { get; set; } = new();
    }
}
