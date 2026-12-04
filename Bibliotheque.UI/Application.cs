using Bibliotheque.BLL.Dtos;
using Bibliotheque.BLL.Exceptions;
using Bibliotheque.BLL.Services;

namespace Bibliotheque.UI;

public class Application
{
    private readonly ICatalogueService _catalogue;
    private readonly IEmpruntService _emprunts;

    public Application(ICatalogueService catalogue, IEmpruntService emprunts)
    {
        _catalogue = catalogue;
        _emprunts = emprunts;
    }

    // ------------------------------------------------------------ Boucle principale (fournie)

    public async Task ExecuterAsync()
    {
        var continuer = true;
        while (continuer)
        {
            AfficherMenu();
            var choix = Saisie.LireTexte("Votre choix");

            await Securiser(async () =>
            {
                switch (choix)
                {
                    case "1": await ListerLivresAsync(); break;
                    case "2": await RechercherAsync(); break;
                    case "3": await AjouterLivreAsync(); break;
                    case "4": await StatistiquesAsync(); break;
                    case "5": await AuteursAsync(); break;
                    case "6": await EmprunterAsync(); break;
                    case "7": await RetournerAsync(); break;
                    case "8": await EnRetardAsync(); break;
                    case "9": await TopLivresAsync(); break;
                    case "0": continuer = false; break;
                    default: Affichage.Erreur("Choix invalide."); break;
                }
            });
        }

        Console.WriteLine("Au revoir !");
    }

    /// <summary>Une règle métier violée n'arrête jamais l'application : on affiche le message.</summary>
    private static async Task Securiser(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (BusinessException ex)
        {
            Affichage.Erreur(ex.Message);
        }
        catch (Exception ex)
        {
            Affichage.Erreur($"Erreur technique : {ex.Message}");
        }
    }

    private static void AfficherMenu()
    {
        Affichage.Titre("BIBLIOTHÈQUE");
        Console.WriteLine("1. Lister les livres");
        Console.WriteLine("2. Rechercher un livre par titre");
        Console.WriteLine("3. Ajouter un livre");
        Console.WriteLine("4. Statistiques par catégorie");
        Console.WriteLine("5. Auteurs (nombre de livres)");
        Console.WriteLine("6. Emprunter un livre");
        Console.WriteLine("7. Retourner un livre");
        Console.WriteLine("8. Emprunts en retard");
        Console.WriteLine("9. Top des livres les plus empruntés");
        Console.WriteLine("0. Quitter");
    }

    // ------------------------------------------------------------ Écrans

    /// <summary>EXEMPLE FOURNI : à imiter pour les autres écrans.</summary>
    private async Task ListerLivresAsync()
    {
        Affichage.Titre("Catalogue");
        var livres = await _catalogue.ObtenirLivresAsync();
        Affichage.Livres(livres);
    }

    // TODO D2 (2 pts) : demander un terme, appeler RechercherAsync, afficher avec Affichage.Livres.
    private Task RechercherAsync() => AFaire("D2 - Recherche");

    // TODO D3 (4 pts) : afficher auteurs et catégories (ids), saisir tous les champs avec la classe Saisie,
    //                   construire un LivreCreationDto, appeler AjouterLivreAsync, confirmer avec Affichage.Succes.
    private Task AjouterLivreAsync() => AFaire("D3 - Ajouter un livre");

    // TODO D4 (2 pts) : afficher un tableau Catégorie / Nb livres / Prix moyen / Livre le plus cher.
    private Task StatistiquesAsync() => AFaire("D4 - Statistiques");

    // TODO D5 (1 pt) : afficher chaque auteur avec son nombre de livres, puis la liste des auteurs sans livre.
    private Task AuteursAsync() => AFaire("D5 - Auteurs");

    // TODO D6 (2 pts) : lister les membres, saisir membre et livre, appeler EmprunterAsync, afficher la date de retour prévue.
    private Task EmprunterAsync() => AFaire("D6 - Emprunter");

    // TODO D7 (1 pt) : saisir le membre, afficher son historique, saisir l'emprunt à retourner,
    //                  appeler RetournerAsync et signaler une éventuelle pénalité.
    private Task RetournerAsync() => AFaire("D7 - Retourner");

    // TODO D8 (2 pts) : afficher les emprunts en retard avec Affichage.Emprunts.
    private Task EnRetardAsync() => AFaire("D8 - Emprunts en retard");

    // TODO D9 (1 pt) : saisir n, afficher le classement (rang, titre, nombre d'emprunts).
    private Task TopLivresAsync() => AFaire("D9 - Top des livres");

    /// <summary>Bouchon temporaire à retirer au fur et à mesure.</summary>
    private static Task AFaire(string ecran)
    {
        Affichage.Erreur($"Écran non implémenté : {ecran}");
        return Task.CompletedTask;
    }
}
