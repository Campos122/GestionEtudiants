using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public class FiliereRepositoryImpl : IFiliereRepository
    {
        private readonly List<Filiere> _filieres = new();
        private int _compteurId = 1;

        public void Ajouter(Filiere filiere)
        {
            filiere.id = _compteurId++;
            _filieres.Add(filiere);
        }

        public List<Filiere> ListerTout() => _filieres;

        public Filiere? RechercherParId(int id) => _filieres.FirstOrDefault(f => f.id == id);

        public void Supprimer(int id)
        {
            var f = RechercherParId(id);
            if (f != null) _filieres.Remove(f);
        }
    }
}
