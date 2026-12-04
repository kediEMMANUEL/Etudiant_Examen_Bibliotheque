using Bibliotheque.BLL.Dtos;

namespace Bibliotheque.UI;

/// <summary>Aide à l'affichage console (fourni).</summary>
public static class Affichage
{
    public static void Titre(string texte)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine($"=== {texte} ===");
        Console.ResetColor();
    }

    public static void Succes(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✔ {message}");
        Console.ResetColor();
    }

    public static void Erreur(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"✘ {message}");
        Console.ResetColor();
    }

    public static string Tronquer(string texte, int max) =>
        texte.Length <= max ? texte.PadRight(max) : texte[..(max - 1)] + "…";

    public static void Livres(IReadOnlyCollection<LivreDto> livres)
    {
        if (livres.Count == 0)
        {
            Console.WriteLine("(aucun résultat)");
            return;
        }

        Console.WriteLine($"{"Id",3} {"Titre",-30} {"Auteur",-20} {"Catégorie",-16} {"Année",5} {"Prix",8} {"Ex.",3}");
        Console.WriteLine(new string('-', 90));
        foreach (var l in livres)
        {
            Console.WriteLine(
                $"{l.Id,3} {Tronquer(l.Titre, 30)} {Tronquer(l.Auteur, 20)} {Tronquer(l.Categorie, 16)} " +
                $"{l.AnneePublication,5} {l.Prix,8:0.00} {l.NbExemplaires,3}");
        }
    }

    public static void Emprunts(IReadOnlyCollection<EmpruntDto> emprunts)
    {
        if (emprunts.Count == 0)
        {
            Console.WriteLine("(aucun résultat)");
            return;
        }

        Console.WriteLine(
            $"{"Id",3} {"Membre",-18} {"Livre",-24} {"Emprunté",-10} {"Prévu",-10} {"Retourné",-10} {"Retard",6} {"Pénalité",9}");
        Console.WriteLine(new string('-', 98));
        foreach (var e in emprunts)
        {
            var retour = e.DateRetourEffective?.ToString("yyyy-MM-dd") ?? "—";
            Console.WriteLine(
                $"{e.EmpruntId,3} {Tronquer(e.Membre, 18)} {Tronquer(e.Livre, 24)} " +
                $"{e.DateEmprunt:yyyy-MM-dd} {e.DateRetourPrevue:yyyy-MM-dd} {retour,-10} " +
                $"{e.JoursRetard,5}j {e.Penalite,8:0.00}$");
        }
    }
}
