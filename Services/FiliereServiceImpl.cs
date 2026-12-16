using GestionEtudiant.Models;
using GestionEtudiant.Repositories;

namespace GestionEtudiant.Services
{
    public class FiliereServiceImpl : IFiliereService
    {
        private readonly IFiliereRepository _repo;

        public FiliereServiceImpl(IFiliereRepository repo) => _repo = repo;

        public void AjouterFiliere(Filiere filiere)
        {
            if (string.IsNullOrWhiteSpace(filiere.Libelle))
                throw new ArgumentException("Le libellé de la filière est obligatoire.");
            if (_repo.ListerTout().Any(f => f.Libelle.Equals(filiere.Libelle.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Cette filière existe déjà.");

            filiere.Libelle = filiere.Libelle.Trim();
            _repo.Ajouter(filiere);
        }

        public List<Filiere> ListerFilieres() => _repo.ListerTout().OrderBy(f => f.Libelle).ToList();

        public Filiere RechercherParId(int id)
        {
            return _repo.RechercherParId(id) ?? throw new KeyNotFoundException($"Filière ID {id} introuvable.");
        }

        public void ModifierFiliere(int id, string nouveauLibelle)
        {
            if (string.IsNullOrWhiteSpace(nouveauLibelle))
                throw new ArgumentException("Le libellé ne peut pas être vide.");
            var filiere = RechercherParId(id);
            filiere.Libelle = nouveauLibelle.Trim();
        }

        public void SupprimerFiliere(int id)
        {
            _ = RechercherParId(id);
            _repo.Supprimer(id);
        }
    }
}
