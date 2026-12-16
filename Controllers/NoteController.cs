using GestionEtudiant.Models;
using GestionEtudiant.Services;

namespace GestionEtudiant.Controllers
{
    public class NoteController
    {
        private readonly INoteService _service;
        public NoteController(INoteService service) => _service = service;

        public void Attribuer(Etudiant e, Matiere m, double valeur) => _service.AttribuerNote(e, m, valeur);
        public List<Note> Lister() => _service.ListerToutesLesNotes();
        public List<Note> ListerParEtudiant(int etudiantId) => _service.ListerNotesParEtudiant(etudiantId);
        public void Modifier(int id, double valeur) => _service.ModifierNote(id, valeur);
        public void Supprimer(int id) => _service.SupprimerNote(id);
        public double MoyennePonderee(Etudiant e) => _service.CalculerMoyennePonderee(e);
        public List<Etudiant> Admis(List<Etudiant> etudiants) => _service.ObtenirEtudiantsAdmis(etudiants);
        public List<Etudiant> Classement(List<Etudiant> etudiants) => _service.ClasserEtudiantsParMoyenne(etudiants);
    }
}
