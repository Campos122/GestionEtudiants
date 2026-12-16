using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public class MatiereRepositoryImpl : IMatiereRepository
    {
        private readonly List<Matiere> _matieres = new();
        private int _compteurId = 1;

        public void Ajouter(Matiere matiere)
        {
            matiere.id = _compteurId++;
            _matieres.Add(matiere);
        }

        public List<Matiere> ListerTout() => _matieres;
        public Matiere? RechercherParId(int id) => _matieres.FirstOrDefault(m => m.id == id);

        public void Supprimer(int id)
        {
            var m = RechercherParId(id);
            if (m != null) _matieres.Remove(m);
        }
    }
}
