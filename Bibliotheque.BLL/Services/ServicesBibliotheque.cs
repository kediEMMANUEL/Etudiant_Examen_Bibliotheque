using Bibliotheque.BLL.Dtos;
using Bibliotheque.DAL;
using Bibliotheque.DAL.CodeFirst;
using Bibliotheque.DAL.CodeFirst.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.BLL.Services;

/// <summary>
/// Racine de composition : construit les contextes, les repositories et les services.
/// La UI ne voit que les interfaces de services.
/// </summary>
public sealed class ServicesBibliotheque : IDisposable
{
    private readonly BibliothequeContext _cf;

    public ICatalogueService Catalogue { get; }

    // TODO C2 : une fois EmpruntService écrit, construire ici EmpruntsContext (Connexions.DataFirst),
    //           MembreRepository, EmpruntRepository, puis new EmpruntService(..., TimeProvider.System),
    //           conserver le contexte dans un champ, le libérer dans Dispose et remplacer la propriété ci-dessous.
    public IEmpruntService Emprunts { get; } = new EmpruntServiceAFaire();

    private ServicesBibliotheque(BibliothequeContext cf, ICatalogueService catalogue)
    {
        _cf = cf;
        Catalogue = catalogue;
    }

    public static ServicesBibliotheque Creer()
    {
        var cf = new BibliothequeContext(
            new DbContextOptionsBuilder<BibliothequeContext>().UseSqlServer(Connexions.CodeFirst).Options);

        var livres = new LivreRepository(cf);
        var auteurs = new AuteurRepository(cf);
        var categories = new CategorieRepository(cf);

        return new ServicesBibliotheque(cf, new CatalogueService(livres, auteurs, categories));
    }

    /// <summary>
    /// Applique les migrations Code First (ou crée la base si aucune migration n'existe encore).
    /// </summary>
    public async Task InitialiserAsync()
    {
        if (_cf.Database.GetMigrations().Any())
            await _cf.Database.MigrateAsync();
        else
            await _cf.Database.EnsureCreatedAsync();
    }

    public void Dispose()
    {
        _cf.Dispose();
    }

    /// <summary>Bouchon temporaire : à supprimer quand EmpruntService existe (TODO C2).</summary>
    private sealed class EmpruntServiceAFaire : IEmpruntService
    {
        private static NotImplementedException AFaire() => new("TODO C2 : EmpruntService n'est pas encore branché.");

        public Task<List<MembreDto>> ObtenirMembresAsync() => throw AFaire();
        public Task<EmpruntDto> EmprunterAsync(int membreId, int livreId) => throw AFaire();
        public Task<EmpruntDto> RetournerAsync(int empruntId) => throw AFaire();
        public Task<List<EmpruntDto>> ObtenirEnRetardAsync() => throw AFaire();
        public Task<List<EmpruntDto>> ObtenirHistoriqueMembreAsync(int membreId) => throw AFaire();
        public Task<List<LivreEmprunteDto>> ObtenirTopLivresAsync(int n) => throw AFaire();
    }
}
