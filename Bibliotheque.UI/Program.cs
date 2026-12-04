using System.Text;
using Bibliotheque.BLL.Services;
using Bibliotheque.UI;

Console.OutputEncoding = Encoding.UTF8;

using var services = ServicesBibliotheque.Creer();

try
{
    await services.InitialiserAsync();
}
catch (Exception ex)
{
    Affichage.Erreur($"Initialisation impossible : {ex.Message}");
    return;
}

var application = new Application(services.Catalogue, services.Emprunts);
await application.ExecuterAsync();
