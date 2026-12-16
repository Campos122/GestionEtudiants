using GestionEtudiant.Models;

namespace GestionEtudiant.Services
{
    public interface IFiliereService
    {
        void AjouterFiliere(Filiere filiere);
        List<Filiere> ListerFilieres();
        Filiere RechercherParId(int id);
        void ModifierFiliere(int id, string nouveauLibelle);
        void SupprimerFiliere(int id);
    }
}
