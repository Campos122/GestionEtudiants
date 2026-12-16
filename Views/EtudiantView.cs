using System.Globalization;
using GestionEtudiant.Controllers;
using GestionEtudiant.Models;

namespace GestionEtudiant.Views;

/// <summary>Vue console : affiche les données et recueille les saisies utilisateur.</summary>
public sealed class EtudiantView
{
    public void GererMenu(EtudiantController controller)
    {
        bool retour = false;
        while (!retour)
        {
            AfficherMenu();
            int choix = LireChoix();

            try
            {
                switch (choix)
                {
                    case 1: // Ajouter
                        var nouvelEtudiant = LireInformationsEtudiant();
                        controller.Ajouter(nouvelEtudiant);
                        AfficherSucces($"Étudiant ajouté avec succès (ID : {nouvelEtudiant.Id}).");
                        break;

                    case 2: // Afficher tous
                        AfficherEtudiants(controller.Lister());
                        break;

                    case 3: // Rechercher
                        string terme = LireTermeRecherche();
                        AfficherEtudiants(controller.Rechercher(terme));
                        break;

                    case 4: // Modifier
                        int idModif = LireIdentifiant();
                        var existant = controller.RechercherParId(idModif);
                        Console.WriteLine("\nÉtudiant actuel :");
                        AfficherEtudiant(existant);
                        Console.WriteLine("\nSaisissez les nouvelles informations :");
                        var nouvellesInfos = LireInformationsEtudiant();
                        if (Confirmer("la modification"))
                        {
                            existant.Nom = nouvellesInfos.Nom;
                            existant.Prenom = nouvellesInfos.Prenom;
                            existant.anne_naissance = nouvellesInfos.anne_naissance;
                            existant.Email = nouvellesInfos.Email;
                            AfficherSucces("Étudiant modifié avec succès.");
                        }
                        else
                        {
                            Console.WriteLine("Modification annulée.");
                        }
                        break;

                    case 5: // Supprimer
                        int idSuppr = LireIdentifiant();
                        var aSupprimer = controller.RechercherParId(idSuppr);
                        AfficherEtudiant(aSupprimer);
                        if (Confirmer("la suppression"))
                        {
                            controller.Supprimer(idSuppr);
                            AfficherSucces("Étudiant supprimé avec succès.");
                        }
                        else
                        {
                            Console.WriteLine("Suppression annulée.");
                        }
                        break;

                    case 0: // Retour au menu principal
                        retour = true;
                        break;
                }
            }
            catch (Exception ex) when (ex is KeyNotFoundException or ArgumentException or InvalidOperationException)
            {
                AfficherErreur(ex.Message);
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur inattendue : {ex.Message}");
            }

            if (!retour) Attendre();
        }
    }

    public void AfficherMenu()
    {
        Console.WriteLine("\n========== GESTION DES ÉTUDIANTS ==========");
        Console.WriteLine("1. Ajouter un étudiant");
        Console.WriteLine("2. Afficher tous les étudiants");
        Console.WriteLine("3. Rechercher un étudiant");
        Console.WriteLine("4. Modifier un étudiant");
        Console.WriteLine("5. Supprimer un étudiant");
        Console.WriteLine("0. Retour au menu principal");
    }

    public int LireChoix()
    {
        while (true)
        {
            Console.Write("Votre choix : ");
            if (int.TryParse(Console.ReadLine(), out int choix) && choix is >= 0 and <= 5)
                return choix;
            AfficherErreur("Choisissez un nombre entre 0 et 5.");
        }
    }

    public Etudiant LireInformationsEtudiant()
    {
        Console.WriteLine("\n--- Informations de l'étudiant ---");
        return new Etudiant
        {
            Nom = LireNomOuPrenom("Nom : "),
            Prenom = LireNomOuPrenom("Prénom : "),
            anne_naissance = LireEntier("Âge : ", 1, 120),
            Email = LireEmail()
        };
    }

    public int LireIdentifiant() => LireEntier("Identifiant : ", 1, int.MaxValue);
    public string LireTermeRecherche() => LireTexte("Nom, prénom ou email à rechercher : ");

    public bool Confirmer(string action)
    {
        while (true)
        {
            Console.Write($"Confirmer {action} ? (o/n) : ");
            string? reponse = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (reponse is "o" or "oui") return true;
            if (reponse is "n" or "non") return false;
            Console.WriteLine("Répondez par o ou n.");
        }
    }

    public void AfficherEtudiants(IEnumerable<Etudiant> etudiants)
    {
        Console.WriteLine("\n--- Résultats ---");
        bool trouve = false;
        foreach (Etudiant etudiant in etudiants)
        {
            trouve = true;
            AfficherEtudiant(etudiant);
        }
        if (!trouve) Console.WriteLine("Aucun étudiant trouvé.");
    }

    public void AfficherEtudiant(Etudiant e) =>
        Console.WriteLine($"[{e.Id}] {e.Nom} {e.Prenom} | {e.anne_naissance} ans | {e.Email}");

    public void AfficherSucces(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public void AfficherErreur(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Erreur : {message}");
        Console.ResetColor();
    }

    public void Attendre()
    {
        Console.WriteLine("\nAppuyez sur Entrée pour continuer...");
        Console.ReadLine();
    }

    private static string LireTexte(string invite)
    {
        while (true)
        {
            Console.Write(invite);
            string? valeur = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(valeur)) return valeur;
            Console.WriteLine("Cette valeur est obligatoire.");
        }
    }

    private static string LireNomOuPrenom(string invite)
    {
        while (true)
        {
            string valeur = LireTexte(invite);
            if (!valeur.Any(char.IsDigit)) return valeur;
            Console.WriteLine("Ce champ ne doit pas contenir de chiffres.");
        }
    }

    private static int LireEntier(string invite, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(invite);
            if (int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int n)
                && n >= minimum && n <= maximum)
                return n;
            Console.WriteLine($"Saisissez un entier entre {minimum} et {maximum}.");
        }
    }

    private static string LireEmail()
    {
        while (true)
        {
            string email = LireTexte("Email : ");
            if (email.Contains('@') && email.Contains('.')) return email;
            Console.WriteLine("Adresse email invalide.");
        }
    }
}
