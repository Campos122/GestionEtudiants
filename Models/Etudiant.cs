namespace GestionEtudiant.Models
{
    public class Etudiant
    {
        public int Id { get; set; }
        public string Matricule { get; set; } = string.Empty;
        public int anne_naissance { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Filiere? Filiere { get; set; } 
        public List<Note> Notes { get; set; } = new List<Note>();

        public double Moyenne => Notes.Any() ? Math.Round(Notes.Average(n => n.Valeur), 2) : 0;

        public override string ToString()
        {   
            string nomFiliere = Filiere != null ? Filiere.Libelle : "Nom définie";
            return $"[{Id}] {Matricule} - {Nom.ToUpper()} {Prenom} | Filière : {nomFiliere} | " + 
            " Moyenne : {Moyenne}/20 ({Notes.Count} notes)";
        }
    }
}