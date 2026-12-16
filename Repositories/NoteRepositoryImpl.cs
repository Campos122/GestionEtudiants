using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public class NoteRepositoryImpl : INoteRepository
    {
        private readonly List<Note> _notes = new();
        private int _compteurId = 1;

        public void Ajouter(Note note)
        {
            note.Id = _compteurId++;
            _notes.Add(note);
        }

        public List<Note> ListerTout() => _notes;
        public Note? RechercherParId(int id) => _notes.FirstOrDefault(n => n.Id == id);

        public void Supprimer(int id)
        {
            var n = RechercherParId(id);
            if (n != null) _notes.Remove(n);
        }
    }
}
