namespace PizzaEntiteitenClassLibrary.Models
{
    public class Bestelling
    {
        public int BestellingId { get; set; }
        public int KlantId { get; set; }
        public Klant Klant { get; set; } = null!;
        public string Status { get; set; } = "";
        public List<Bestelregel> Regels { get; set; } = new();
    }
}
