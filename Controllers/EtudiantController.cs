using System;
using System.Collections.Generic;
using GestionEtudiant.Models;
using GestionEtudiant.Services;

namespace GestionEtudiant.Controllers
{
    public class EtudiantController
    {
        private readonly IEtudiantService _service;

        public EtudiantController(IEtudiantService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public void Ajouter(Etudiant etudiant)
        {
            _service.AjouterEtudiant(etudiant);
        }

        public List<Etudiant> Lister()
        {
            return _service.ListerEtudiants();
        }

        public Etudiant RechercherParId(int id)
        {
            return _service.RechercherParId(id);
        }

        public List<Etudiant> Rechercher(string? motCle = null, int? ageMinimum = null)
        {
            return _service.RechercherEtudiants(motCle, ageMinimum);
        }

        public void Supprimer(int id)
        {
            _service.SupprimerEtudiant(id);
        }
    }
}
