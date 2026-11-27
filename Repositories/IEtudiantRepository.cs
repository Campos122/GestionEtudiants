using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public interface IEtudiantRepository
    {
        void Ajouter(Etudiant etudiant);
        List<Etudiant> ListerTout();
        void Supprimer(int id);
    }
}