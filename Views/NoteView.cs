using GestionEtudiant.Controllers;
using GestionEtudiant.Models;

namespace GestionEtudiant.Views;

public sealed class NoteView
{
    public void GererMenu(NoteController noteCtrl, EtudiantController etuCtrl, MatiereController matCtrl)
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine("\n========== GESTION DES NOTES & RÉSULTATS ==========");
            Console.WriteLine("1. Attribuer une note à un étudiant");
            Console.WriteLine("2. Afficher toutes les notes");
            Console.WriteLine("3. Modifier une note");
            Console.WriteLine("4. Supprimer une note");
            Console.WriteLine("5. Bulletin / Relevé de notes d'un étudiant");
            Console.WriteLine("6. Liste des étudiants admis (Moyenne >= 10)");
            Console.WriteLine("7. Classement général des étudiants");
            Console.WriteLine("0. Retour au menu principal");
            Console.Write("Votre choix : ");

            string? choix = Console.ReadLine();
            try
            {
                switch (choix)
                {
                    case "1":
                        Console.Write("ID de l'étudiant : ");
                        var etu = etuCtrl.RechercherParId(int.Parse(Console.ReadLine() ?? "0"));
                        Console.Write("ID de la matière : ");
                        var mat = matCtrl.RechercherParId(int.Parse(Console.ReadLine() ?? "0"));
                        Console.Write("Note (/20) : ");
                        double val = double.Parse(Console.ReadLine() ?? "-1");
                        noteCtrl.Attribuer(etu, mat, val);
                        Console.WriteLine($"Note {val}/20 attribuée à {etu.Nom} en {mat.Nom}.");
                        break;

                    case "2":
                        var notes = noteCtrl.Lister();
                        if (!notes.Any()) Console.WriteLine("Aucune note enregistrée.");
                        foreach (var n in notes)
                            Console.WriteLine($"[ID:{n.Id}] {n.Etudiant?.Nom} {n.Etudiant?.Prenom} | {n.matiere.Nom} (Coef {n.matiere.coefficient}) : {n.Valeur}/20");
                        break;

                    case "3":
                        Console.Write("ID de la note à modifier : ");
                        int idModif = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Nouvelle note (/20) : ");
                        noteCtrl.Modifier(idModif, double.Parse(Console.ReadLine() ?? "-1"));
                        Console.WriteLine("Note modifiée avec succès.");
                        break;

                    case "4":
                        Console.Write("ID de la note à supprimer : ");
                        noteCtrl.Supprimer(int.Parse(Console.ReadLine() ?? "0"));
                        Console.WriteLine("Note supprimée.");
                        break;

                    case "5":
                        Console.Write("ID de l'étudiant : ");
                        var etuBulletin = etuCtrl.RechercherParId(int.Parse(Console.ReadLine() ?? "0"));
                        Console.WriteLine($"\n--- BULLETIN DE {etuBulletin.Nom.ToUpper()} {etuBulletin.Prenom} ---");
                        if (!etuBulletin.Notes.Any())
                            Console.WriteLine("Aucune note pour cet étudiant.");
                        else
                        {
                            foreach (var n in etuBulletin.Notes)
                                Console.WriteLine($"- {n.matiere.code} ({n.matiere.Nom}) [Coef {n.matiere.coefficient}] : {n.Valeur}/20");
                            double moy = noteCtrl.MoyennePonderee(etuBulletin);
                            Console.WriteLine($"Moyenne pondérée : {moy}/20 | Décision : {(moy >= 10 ? "ADMIS" : "AJOURNÉ")}");
                        }
                        break;

                    case "6":
                        var admis = noteCtrl.Admis(etuCtrl.Lister());
                        Console.WriteLine("\n--- ÉTUDIANTS ADMIS ---");
                        if (!admis.Any()) Console.WriteLine("Aucun étudiant admis.");
                        foreach (var a in admis)
                            Console.WriteLine($"[{a.Id}] {a.Nom} {a.Prenom} - Moyenne : {noteCtrl.MoyennePonderee(a)}/20");
                        break;

                    case "7":
                        var classement = noteCtrl.Classement(etuCtrl.Lister());
                        Console.WriteLine("\n--- CLASSEMENT GÉNÉRAL ---");
                        int rang = 1;
                        foreach (var c in classement)
                            Console.WriteLine($"{rang++}. {c.Nom} {c.Prenom} - Moyenne : {noteCtrl.MoyennePonderee(c)}/20");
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
