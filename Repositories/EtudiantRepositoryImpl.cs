using GestionEtudiant.Models;

namespace GestionEtudiant.Repositories
{
    public class EtudiantRepositoryImpl : IEtudiantRepository
    {
        private readonly List<Etudiant> _etudiants = new List<Etudiant>();
        private int _compteurId = 1;

        public void Ajouter(Etudiant etudiant)
        {
            etudiant.Id = _compteurId++;
            _etudiants.Add(etudiant);
        }

        public List<Etudiant> ListerTout()
        {
            return _etudiants;
        }

        public void Supprimer(int id)
        {
            var etudiant = _etudiants.FirstOrDefault(e => e.Id == id);
            if(etudiant != null)
            {
                _etudiants.Remove(etudiant);
            }
        }
    }
}