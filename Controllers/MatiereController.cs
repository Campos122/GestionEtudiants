using GestionEtudiant.Models;
using GestionEtudiant.Services;

namespace GestionEtudiant.Controllers
{
    public class MatiereController
    {
        private readonly IMatiereService _service;
        public MatiereController(IMatiereService service) => _service = service;

        public void Ajouter(Matiere m) => _service.AjouterMatiere(m);
        public List<Matiere> Lister() => _service.ListerMatieres();
        public Matiere RechercherParId(int id) => _service.RechercherParId(id);
        public void Modifier(int id, string code, string nom, int coef) => _service.ModifierMatiere(id, code, nom, coef);
        public void Supprimer(int id) => _service.SupprimerMatiere(id);
    }
}
