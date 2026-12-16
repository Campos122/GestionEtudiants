using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public interface IFiliereRepository
    {
        void Ajouter(Filiere filiere);
        List<Filiere> ListerTout();
        Filiere? RechercherParId(int id);
        void Supprimer(int id);
    }
}
