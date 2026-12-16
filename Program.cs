using System.Net;
using System.Text;
using GestionEtudiant.Api;
using GestionEtudiant.Controllers;
using GestionEtudiant.Repositories;
using GestionEtudiant.Services;
using GestionEtudiant.Views;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// 1) Initialisation de toutes les couches (Repository -> Service -> Controller -> View)
IEtudiantRepository etudiantRepo = new EtudiantRepositoryImpl();
IEtudiantService etudiantService = new EtudiantServiceImpl(etudiantRepo);
EtudiantController etudiantController = new EtudiantController(etudiantService);
EtudiantView etudiantView = new EtudiantView();

IFiliereRepository filiereRepo = new FiliereRepositoryImpl();
IFiliereService filiereService = new FiliereServiceImpl(filiereRepo);
FiliereController filiereController = new FiliereController(filiereService);
FiliereView filiereView = new FiliereView();

IMatiereRepository matiereRepo = new MatiereRepositoryImpl();
IMatiereService matiereService = new MatiereServiceImpl(matiereRepo);
MatiereController matiereController = new MatiereController(matiereService);
MatiereView matiereView = new MatiereView();

INoteRepository noteRepo = new NoteRepositoryImpl();
INoteService noteService = new NoteServiceImpl(noteRepo);
NoteController noteController = new NoteController(noteService);
NoteView noteView = new NoteView();

// 2) Démarrage de l'API REST en arrière-plan
ApiRestServer? api = null;
try
{
    api = new ApiRestServer(etudiantController);
    _ = api.StartAsync();
    etudiantView.AfficherSucces("API REST démarrée sur http://localhost:5000/api/etudiants");
}
catch (HttpListenerException ex)
{
    etudiantView.AfficherErreur($"API REST non démarrée ({ex.Message}). Mode console actif.");
    api = null;
}

// 3) Boucle du Menu Principal
bool continuer = true;
while (continuer)
{
    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("     SYSTÈME DE GESTION ACADÉMIQUE        ");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Gestion des Étudiants");
    Console.WriteLine("2. Gestion des Filières");
    Console.WriteLine("3. Gestion des Matières");
    Console.WriteLine("4. Gestion des Notes");
    Console.WriteLine("0. Quitter l'application");
    Console.Write("Votre choix : ");

    string? saisie = Console.ReadLine();

    switch (saisie)
    {
        case "1":
            etudiantView.GererMenu(etudiantController);
            break;

        case "2":
            filiereView.GererMenu(filiereController, etudiantController);
            break;

        case "3":
            matiereView.GererMenu(matiereController);
            break;

        case "4":
            noteView.GererMenu(noteController, etudiantController, matiereController);
            break;

        case "0":
            continuer = false;
            break;

        default:
            etudiantView.AfficherErreur("Choix invalide. Tapez un chiffre entre 0 et 4.");
            Console.ReadLine();
            break;
    }
}

// 4) Arrêt propre
api?.Stop();
Console.WriteLine("Au revoir !");
