using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public interface INoteRepository
    {
        void Ajouter(Note note);
        List<Note> ListerTout();
        Note? RechercherParId(int id);
        void Supprimer(int id);
    }
}
