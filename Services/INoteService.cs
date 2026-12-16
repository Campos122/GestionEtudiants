using GestionEtudiant.Models;

namespace GestionEtudiant.Services
{
    public interface INoteService
    {
        void AttribuerNote(Etudiant etudiant, Matiere matiere, double valeur);
        List<Note> ListerToutesLesNotes();
        List<Note> ListerNotesParEtudiant(int etudiantId);
        void ModifierNote(int noteId, double nouvelleValeur);
        void SupprimerNote(int noteId);
        double CalculerMoyennePonderee(Etudiant etudiant);
        List<Etudiant> ObtenirEtudiantsAdmis(List<Etudiant> tousLesEtudiants);
        List<Etudiant> ClasserEtudiantsParMoyenne(List<Etudiant> tousLesEtudiants);
    }
}
