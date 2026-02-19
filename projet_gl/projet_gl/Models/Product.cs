namespace projet_gl.Models
{
    public class Product
    {
        public string Code { get; set; }
        public string Designation { get; set; }
        public double PrixUnitaire { get; set; }
        public int QuantiteStock { get; set; }
        public int SeuilAlerte { get; set; }
        public int IdCategorie { get; set; }

        // Navigation property (optional but helpful)
        public Category Categorie { get; set; }
    }
}
