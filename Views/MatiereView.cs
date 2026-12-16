using GestionEtudiant.Controllers;
using GestionEtudiant.Models;

namespace GestionEtudiant.Views;

public sealed class MatiereView
{
    public void GererMenu(MatiereController controller)
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine("\n========== GESTION DES MATIÈRES ==========");
            Console.WriteLine("1. Ajouter une matière");
            Console.WriteLine("2. Afficher toutes les matières");
            Console.WriteLine("3. Modifier une matière");
            Console.WriteLine("4. Supprimer une matière");
            Console.WriteLine("0. Retour au menu principal");
            Console.Write("Votre choix : ");

            string? choix = Console.ReadLine();
            try
            {
                switch (choix)
                {
                    case "1":
                        Console.Write("Code matière (ex: INF101) : ");
                        string code = Console.ReadLine() ?? "";
                        Console.Write("Nom de la matière : ");
                        string nom = Console.ReadLine() ?? "";
                        Console.Write("Coefficient : ");
                        int coef = int.Parse(Console.ReadLine() ?? "1");
                        var m = new Matiere { code = code, Nom = nom, coefficient = coef };
                        controller.Ajouter(m);
                        Console.WriteLine($"Matière ajoutée (ID : {m.id}).");
                        break;

                    case "2":
                        var liste = controller.Lister();
                        if (!liste.Any()) Console.WriteLine("Aucune matière enregistrée.");
                        foreach (var item in liste)
                            Console.WriteLine($"[{item.id}] {item.code} - {item.Nom} (Coef. {item.coefficient})");
                        break;

                    case "3":
                        Console.Write("ID de la matière à modifier : ");
                        int id = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Nouveau code : ");
                        string nCode = Console.ReadLine() ?? "";
                        Console.Write("Nouveau nom : ");
                        string nNom = Console.ReadLine() ?? "";
                        Console.Write("Nouveau coefficient : ");
                        int nCoef = int.Parse(Console.ReadLine() ?? "1");
                        controller.Modifier(id, nCode, nNom, nCoef);
                        Console.WriteLine("Matière modifiée.");
                        break;

                    case "4":
                        Console.Write("ID de la matière à supprimer : ");
                        controller.Supprimer(int.Parse(Console.ReadLine() ?? "0"));
                        Console.WriteLine("Matière supprimée.");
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
