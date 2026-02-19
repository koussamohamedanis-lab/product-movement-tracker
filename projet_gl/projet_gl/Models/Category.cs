namespace projet_gl.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        public override string ToString()
        {
            return Libelle;
        }
    }
}
