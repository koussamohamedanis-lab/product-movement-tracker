using System;

namespace projet_gl.Models
{
    public class Movement
    {
        public int Id { get; set; }
        public DateTime DateMvt { get; set; }
        public int Quantite { get; set; }
        public string TypeMvt { get; set; } // "ENTREE" or "SORTIE"
        public string CodeProduit { get; set; }
        public double PrixUnitaire { get; set; } // Product price at time of movement

        // Specific fields (flattened for simplicity in model, split in DB)
        public string Fournisseur { get; set; } // For Entry
        public string Motif { get; set; }       // For Exit

        public string DisplayDate => DateMvt.ToShortDateString();
        public double MontantTotal => Quantite * PrixUnitaire; // Total amount of movement
    }
}
