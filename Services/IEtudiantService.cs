using GestionEtudiant.Models;

namespace GestionEtudiant.Services
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(Etudiant etudiant);
        List<Etudiant> ListerEtudiants();
        Etudiant RechercherParId(int id);
        List<Etudiant> RechercherEtudiants(string? motCle = null, int? ageMinimum = null);
        void SupprimerEtudiant(int id);
    }
}