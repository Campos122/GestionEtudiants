namespace GestionEtudiant.Models
{
    public class Matiere
    {
        public int id { get; set; }
        public string code { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public int coefficient { get; set; } = 1;
    }
}