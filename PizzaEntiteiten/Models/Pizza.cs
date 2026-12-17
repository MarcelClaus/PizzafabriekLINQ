namespace PizzaEntiteitenClassLibrary.Models
{
    public class Pizza
    {
        public Pizza(int id, string naam, string categorie, decimal prijs, bool vegetarisch, bool pikant)
            => (Id, Naam, Categorie, Prijs, Vegetarisch, Pikant) = (id, naam, categorie, prijs, vegetarisch, pikant);

        public int Id { get; set; }
        public string Naam { get; set; }
        public string Categorie { get; set; }
        public decimal Prijs { get; set; }
        public bool Vegetarisch { get; set; }
        public bool Pikant { get; set; }
        public int BodemId { get; set; }
        public Bodem Bodem { get; set; }


    }
}
