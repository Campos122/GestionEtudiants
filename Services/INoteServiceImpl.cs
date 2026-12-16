using GestionEtudiant.Models;
using GestionEtudiant.Repositories;

namespace GestionEtudiant.Services
{
    public class NoteServiceImpl : INoteService
    {
        private readonly INoteRepository _repo;
        public NoteServiceImpl(INoteRepository repo) => _repo = repo;

        public void AttribuerNote(Etudiant etudiant, Matiere matiere, double valeur)
        {
            if (valeur < 0 || valeur > 20)
                throw new ArgumentOutOfRangeException(nameof(valeur), "La note doit être comprise entre 0 et 20.");

            if (etudiant.Notes.Any(n => n.matiere.id == matiere.id))
                throw new InvalidOperationException($"Cet étudiant a déjà une note en {matiere.Nom}. Utilisez la modification.");

            var note = new Note
            {
                Valeur = valeur,
                matiere = matiere,
                Etudiant = etudiant
            };

            _repo.Ajouter(note);
            etudiant.Notes.Add(note);
        }

        public List<Note> ListerToutesLesNotes() => _repo.ListerTout();

        public List<Note> ListerNotesParEtudiant(int etudiantId) =>
            _repo.ListerTout().Where(n => n.Etudiant?.Id == etudiantId).ToList();

        public void ModifierNote(int noteId, double nouvelleValeur)
        {
            if (nouvelleValeur < 0 || nouvelleValeur > 20)
                throw new ArgumentOutOfRangeException(nameof(nouvelleValeur), "La note doit être entre 0 et 20.");

            var note = _repo.RechercherParId(noteId) ?? throw new KeyNotFoundException($"Note ID {noteId} introuvable.");
            note.Valeur = nouvelleValeur;
        }

        public void SupprimerNote(int noteId)
        {
            var note = _repo.RechercherParId(noteId) ?? throw new KeyNotFoundException($"Note ID {noteId} introuvable.");
            note.Etudiant?.Notes.Remove(note);
            _repo.Supprimer(noteId);
        }

        public double CalculerMoyennePonderee(Etudiant etudiant)
        {
            if (!etudiant.Notes.Any()) return 0;
            double sommePoints = etudiant.Notes.Sum(n => n.Valeur * n.matiere.coefficient);
            int sommeCoefs = etudiant.Notes.Sum(n => n.matiere.coefficient);
            return Math.Round(sommePoints / sommeCoefs, 2);
        }

        public List<Etudiant> ObtenirEtudiantsAdmis(List<Etudiant> tousLesEtudiants) =>
            tousLesEtudiants.Where(e => e.Notes.Any() && CalculerMoyennePonderee(e) >= 10).ToList();

        public List<Etudiant> ClasserEtudiantsParMoyenne(List<Etudiant> tousLesEtudiants) =>
            tousLesEtudiants.OrderByDescending(e => CalculerMoyennePonderee(e)).ToList();
    }
}
