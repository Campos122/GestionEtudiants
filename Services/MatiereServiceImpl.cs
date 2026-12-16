using GestionEtudiant.Models;
using GestionEtudiant.Repositories;

namespace GestionEtudiant.Services
{
    public class MatiereServiceImpl : IMatiereService
    {
        private readonly IMatiereRepository _repo;
        public MatiereServiceImpl(IMatiereRepository repo) => _repo = repo;

        public void AjouterMatiere(Matiere matiere)
        {
            if (string.IsNullOrWhiteSpace(matiere.code) || string.IsNullOrWhiteSpace(matiere.Nom))
                throw new ArgumentException("Le code et le nom de la matière sont obligatoires.");
            if (matiere.coefficient <= 0)
                throw new ArgumentException("Le coefficient doit être supérieur à 0.");
            if (_repo.ListerTout().Any(m => m.code.Equals(matiere.code.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Une matière avec ce code existe déjà.");

            matiere.code = matiere.code.Trim().ToUpper();
            matiere.Nom = matiere.Nom.Trim();
            _repo.Ajouter(matiere);
        }

        public List<Matiere> ListerMatieres() => _repo.ListerTout().OrderBy(m => m.Nom).ToList();

        public Matiere RechercherParId(int id) =>
            _repo.RechercherParId(id) ?? throw new KeyNotFoundException($"Matière ID {id} introuvable.");

        public void ModifierMatiere(int id, string code, string nom, int coef)
        {
            var m = RechercherParId(id);
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nom) || coef <= 0)
                throw new ArgumentException("Informations invalides.");
            m.code = code.Trim().ToUpper();
            m.Nom = nom.Trim();
            m.coefficient = coef;
        }

        public void SupprimerMatiere(int id)
        {
            _ = RechercherParId(id);
            _repo.Supprimer(id);
        }
    }
}
