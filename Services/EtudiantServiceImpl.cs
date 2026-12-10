using GestionEtudiant.Models;
using GestionEtudiant.Repositories;

namespace GestionEtudiant.Services
{
    public class EtudiantServiceImpl : IEtudiantService
    {
        private readonly IEtudiantRepository _repository;

        public EtudiantServiceImpl(IEtudiantRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }



             private static bool ContientChiffre(string valeur)
              {
                return valeur.Any(char.IsDigit);
               }

        public void AjouterEtudiant(Etudiant etudiant)
        {
            if (etudiant == null)
            {
                throw new ArgumentNullException(nameof(etudiant), "L'étudiant ne peut pas être nul.");
            }

            if (string.IsNullOrWhiteSpace(etudiant.Nom) || string.IsNullOrWhiteSpace(etudiant.Prenom))
            {
                throw new ArgumentException("Le nom et le prénom sont obligatoires.");
            }

            if (ContientChiffre(etudiant.Nom))
            {
               throw new ArgumentException("Le nom ne doit pas contenir de chiffres.");
            }

           if (ContientChiffre(etudiant.Prenom))
            {
               throw new ArgumentException("Le prénom ne doit pas contenir de chiffres.");
          }

            if (etudiant.anne_naissance <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(etudiant.anne_naissance), "L'âge doit être un nombre positif.");
            }

            // Lambda 1 : vérifier si un étudiant avec le même nom et prénom existe déjà
            bool doublon = _repository
                .ListerTout()
                .Any(e => e.Nom.Equals(etudiant.Nom.Trim(), StringComparison.OrdinalIgnoreCase)
                       && e.Prenom.Equals(etudiant.Prenom.Trim(), StringComparison.OrdinalIgnoreCase));

            if (doublon)
            {
                throw new InvalidOperationException(
                    $"Un étudiant nommé '{etudiant.Prenom} {etudiant.Nom}' existe déjà.");
            }

            etudiant.Nom = etudiant.Nom.Trim();
            etudiant.Prenom = etudiant.Prenom.Trim();

            _repository.Ajouter(etudiant);
        }

        public List<Etudiant> ListerEtudiants()
        {
            // Lambda 2 : trier les étudiants par nom croissant puis par prénom
            return _repository
                .ListerTout()
                .OrderBy(e => e.Nom)
                .ThenBy(e => e.Prenom)
                .ToList();
        }

        public Etudiant RechercherParId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("L'identifiant doit être supérieur à 0.", nameof(id));
            }

            // Lambda 3 : rechercher l'étudiant correspondant à l'id
            Etudiant? etudiant = _repository
                .ListerTout()
                .FirstOrDefault(e => e.Id == id);

            if (etudiant == null)
            {
                throw new KeyNotFoundException($"Aucun étudiant trouvé avec l'ID {id}.");
            }

            return etudiant;
        }

        public List<Etudiant> RechercherEtudiants(string? motCle = null, int? ageMinimum = null)
        {
            IEnumerable<Etudiant> resultat = _repository.ListerTout();

            if (!string.IsNullOrWhiteSpace(motCle))
            {
                string recherche = motCle.Trim();

                // Lambda 4 : filtrer par mot-clé sur le nom ou le prénom
                resultat = resultat.Where(e =>
                    e.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                    e.Prenom.Contains(recherche, StringComparison.OrdinalIgnoreCase));
            }

            if (ageMinimum.HasValue)
            {
                // Lambda 5 : filtrer par âge minimum
                resultat = resultat.Where(e => e.anne_naissance >= ageMinimum.Value);
            }

            return resultat.ToList();
        }

        public void SupprimerEtudiant(int id)
        {
            // Vérifie l'existence et lève KeyNotFoundException si absent
            _ = RechercherParId(id);

            _repository.Supprimer(id);
        }
    }
}