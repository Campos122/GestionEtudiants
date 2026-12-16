using GestionEtudiant.Models;

namespace GestionEtudiant.Services
{
    public interface IMatiereService
    {
        void AjouterMatiere(Matiere matiere);
        List<Matiere> ListerMatieres();
        Matiere RechercherParId(int id);
        void ModifierMatiere(int id, string code, string nom, int coef);
        void SupprimerMatiere(int id);
    }
}
