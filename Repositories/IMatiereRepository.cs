using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public interface IMatiereRepository
    {
        void Ajouter(Matiere matiere);
        List<Matiere> ListerTout();
        Matiere? RechercherParId(int id);
        void Supprimer(int id);
    }
}
