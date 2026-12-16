using GestionEtudiant.Models;
using GestionEtudiant.Services;

namespace GestionEtudiant.Controllers
{
    public class FiliereController
    {
        private readonly IFiliereService _service;
        public FiliereController(IFiliereService service) => _service = service;

        public void Ajouter(Filiere f) => _service.AjouterFiliere(f);
        public List<Filiere> Lister() => _service.ListerFilieres();
        public Filiere RechercherParId(int id) => _service.RechercherParId(id);
        public void Modifier(int id, string libelle) => _service.ModifierFiliere(id, libelle);
        public void Supprimer(int id) => _service.SupprimerFiliere(id);
    }
}
