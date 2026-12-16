namespace GestionEtudiant.Models
{
    public class Note
    {
        public int Id { get; set; }
        public double Valeur { get; set; }
        public Matiere matiere { get; set; } = new Matiere();
        public Etudiant? Etudiant { get; set; }
    }
}
