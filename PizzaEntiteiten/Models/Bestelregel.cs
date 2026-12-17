namespace PizzaEntiteitenClassLibrary.Models
{
    public class Bestelregel
    {
        public int BestellingId { get; set; }
        public int PizzaId { get; set; }
        public int Aantal { get; set; }
        public Pizza Pizza { get; set; } = null!;

        public Bestelregel(int bestellingId, int pizzaId, int aantal)
        {
            BestellingId = bestellingId;
            PizzaId = pizzaId;
            Aantal = aantal;                
        }
    }
}
