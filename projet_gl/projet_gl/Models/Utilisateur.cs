namespace projet_gl.Models
{
    public abstract class Utilisateur
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } 

        public abstract string Role { get; }
    }
}
