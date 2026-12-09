using System.Net;
using System.Text;
using GestionEtudiant.Api;
using GestionEtudiant.Controllers;
using GestionEtudiant.Repositories;
using GestionEtudiant.Services;
using GestionEtudiant.Views;

// ============================================================
//  Point d'entrée de l'application GestionEtudiants
//  Assemble les couches : Repository -> Service -> Controller -> View
//  et lance en parallèle l'API REST (http://localhost:5000/).
// ============================================================

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// 1) Composition des couches (injection de dépendances manuelle)
IEtudiantRepository repository = new EtudiantRepositoryImpl();
IEtudiantService service = new EtudiantServiceImpl(repository);
EtudiantController controller = new EtudiantController(service);
EtudiantView view = new EtudiantView();

// 2) Démarrage de l'API REST en arrière-plan
ApiRestServer? api = null;
try
{
    api = new ApiRestServer(controller);
    _ = api.StartAsync();
    view.AfficherSucces("API REST démarrée sur http://localhost:5000/api/etudiants");
}
catch (HttpListenerException ex)
{
    // Port occupé ou droits insuffisants : l'application console reste utilisable
    view.AfficherErreur($"Impossible de démarrer l'API REST ({ex.Message}). Le mode console reste disponible.");
    api = null;
}

// 3) Boucle principale du menu console
bool continuer = true;
while (continuer)
{
    view.AfficherMenu();
    int choix = view.LireChoix();

    try
    {
        switch (choix)
        {
            case 1: // Ajouter
                var nouvelEtudiant = view.LireInformationsEtudiant();
                controller.Ajouter(nouvelEtudiant);
                view.AfficherSucces($"Étudiant ajouté avec succès (ID : {nouvelEtudiant.Id}).");
                break;

            case 2: // Afficher tous
                view.AfficherEtudiants(controller.Lister());
                break;

            case 3: // Rechercher
                string terme = view.LireTermeRecherche();
                view.AfficherEtudiants(controller.Rechercher(terme));
                break;

            case 4: // Modifier
                int idModif = view.LireIdentifiant();
                var existant = controller.RechercherParId(idModif); // lève KeyNotFoundException si absent
                Console.WriteLine("\nÉtudiant actuel :");
                view.AfficherEtudiant(existant);
                Console.WriteLine("\nSaisissez les nouvelles informations :");
                var nouvellesInfos = view.LireInformationsEtudiant();
                if (view.Confirmer("la modification"))
                {
                    existant.Nom = nouvellesInfos.Nom;
                    existant.Prenom = nouvellesInfos.Prenom;
                    existant.anne_naissance = nouvellesInfos.anne_naissance;
                    existant.Email = nouvellesInfos.Email;
                    view.AfficherSucces("Étudiant modifié avec succès.");
                }
                else
                {
                    Console.WriteLine("Modification annulée.");
                }
                break;

            case 5: // Supprimer
                int idSuppr = view.LireIdentifiant();
                var aSupprimer = controller.RechercherParId(idSuppr);
                view.AfficherEtudiant(aSupprimer);
                if (view.Confirmer("la suppression"))
                {
                    controller.Supprimer(idSuppr);
                    view.AfficherSucces("Étudiant supprimé avec succès.");
                }
                else
                {
                    Console.WriteLine("Suppression annulée.");
                }
                break;

            case 0: // Quitter
                continuer = false;
                break;
        }
    }
    catch (KeyNotFoundException ex)
    {
        view.AfficherErreur(ex.Message);
    }
    catch (ArgumentException ex)
    {
        view.AfficherErreur(ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        view.AfficherErreur(ex.Message);
    }
    catch (Exception ex)
    {
        view.AfficherErreur($"Erreur inattendue : {ex.Message}");
    }

    if (continuer) view.Attendre();
}

// 4) Arrêt propre
api?.Stop();
Console.WriteLine("Au revoir !");

