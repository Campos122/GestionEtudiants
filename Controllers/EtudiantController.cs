
using System;
using System.Collections.Generic;
using GestionEtudiants.Models;
using GestionEtudiants.Services;

namespace GestionEtudiants.Controllers
{
    public class EtudiantController
    {
        private readonly IEtudiantService service;

        public EtudiantController(IEtudiantService service)
        {
            this.service = service;
        }

        public void Ajouter(Etudiant etudiant)
        {
            service.AjouterEtudiant(etudiant);
        }

        public List<Etudiant> Lister()
        {
            return service.ObtenirTousLesEtudiants();
        }

        public Etudiant? RechercherParMatricule(string matricule)
        {
            return service.TrouverParMatricule(matricule);
        }

        public List<Etudiant> RechercherParNom(string nom)
        {
            return service.RechercherParNom(nom);
        }

        public List<Etudiant> RechercherParFiliere(string filiere)
        {
            return service.RechercherParFiliere(filiere);
        }

        public void Modifier(string matricule, Etudiant nouvelEtudiant)
        {
            service.ModifierEtudiant(matricule, nouvelEtudiant);
        }

        public void Supprimer(string matricule)
        {
            service.SupprimerEtudiant(matricule);
        }

        public List<Etudiant> ObtenirLesAdmis()
        {
            return service.ObtenirEtudiantsAdmis();
        }

        public List<Etudiant> TrierParMoyenne()
        {
            return service.TrierParMoyenne();
        }

        public double ObtenirMoyenneGenerale()
        {
            return service.CalculerMoyenneGenerale();
        }
    }
}
