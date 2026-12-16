using GestionEtudiant.Controllers;
using GestionEtudiant.Models;

namespace GestionEtudiant.Views;

public sealed class FiliereView
{
    public void GererMenu(FiliereController controller, EtudiantController etudiantController)
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine("\n========== GESTION DES FILIÈRES ==========");
            Console.WriteLine("1. Ajouter une filière");
            Console.WriteLine("2. Afficher toutes les filières");
            Console.WriteLine("3. Modifier une filière");
            Console.WriteLine("4. Supprimer une filière");
            Console.WriteLine("5. Affecter un étudiant à une filière");
            Console.WriteLine("0. Retour au menu principal");
            Console.Write("Votre choix : ");

            string? choix = Console.ReadLine();
            try
            {
                switch (choix)
                {
                    case "1":
                        Console.Write("Libellé de la filière : ");
                        var f = new Filiere { Libelle = Console.ReadLine() ?? "" };
                        controller.Ajouter(f);
                        Console.WriteLine($"Filière ajoutée (ID : {f.id}).");
                        break;

                    case "2":
                        var liste = controller.Lister();
                        if (!liste.Any()) Console.WriteLine("Aucune filière enregistrée.");
                        foreach (var item in liste) Console.WriteLine($"[{item.id}] {item.Libelle}");
                        break;

                    case "3":
                        Console.Write("ID de la filière à modifier : ");
                        int idModif = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Nouveau libellé : ");
                        controller.Modifier(idModif, Console.ReadLine() ?? "");
                        Console.WriteLine("Filière modifiée.");
                        break;

                    case "4":
                        Console.Write("ID de la filière à supprimer : ");
                        controller.Supprimer(int.Parse(Console.ReadLine() ?? "0"));
                        Console.WriteLine("Filière supprimée.");
                        break;

                    case "5":
                        Console.Write("ID de l'étudiant : ");
                        var etu = etudiantController.RechercherParId(int.Parse(Console.ReadLine() ?? "0"));
                        Console.Write("ID de la filière : ");
                        var fil = controller.RechercherParId(int.Parse(Console.ReadLine() ?? "0"));
                        etu.Filiere = fil;
                        Console.WriteLine($"{etu.Nom} {etu.Prenom} affecté(e) à {fil.Libelle}.");
                        break;

                    case "0":
                        retour = true;
                        break;
                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            if (!retour) { Console.WriteLine("\nAppuyez sur Entrée..."); Console.ReadLine(); }
        }
    }
}
