using System.Globalization;

namespace Bibliotheque.UI;

/// <summary>Lecture sécurisée au clavier (fourni).</summary>
public static class Saisie
{
    public static string LireTexte(string invite)
    {
        Console.Write($"{invite} : ");
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    public static int LireEntier(string invite)
    {
        while (true)
        {
            if (int.TryParse(LireTexte(invite), NumberStyles.Integer, CultureInfo.InvariantCulture, out var valeur))
                return valeur;

            Affichage.Erreur("Veuillez saisir un nombre entier valide.");
        }
    }

    public static decimal LireDecimal(string invite)
    {
        while (true)
        {
            var texte = LireTexte(invite).Replace(',', '.');
            if (decimal.TryParse(texte, NumberStyles.Number, CultureInfo.InvariantCulture, out var valeur))
                return valeur;

            Affichage.Erreur("Veuillez saisir un nombre décimal valide (ex. 19.95).");
        }
    }
}
