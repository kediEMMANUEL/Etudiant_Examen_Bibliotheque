using Bibliotheque.BLL.Dtos;
using Bibliotheque.BLL.Exceptions;
using Bibliotheque.DAL.CodeFirst.Entities;
using Bibliotheque.DAL.CodeFirst.Repositories;

namespace Bibliotheque.BLL.Services;

// TODO C1 : implémenter toutes les méthodes (règles métier + LINQ to Objects). Voir énoncé.
public class CatalogueService : ICatalogueService
{
    private readonly ILivreRepository _livres;
    private readonly IAuteurRepository _auteurs;
    private readonly ICategorieRepository _categories;

    public CatalogueService(ILivreRepository livres, IAuteurRepository auteurs, ICategorieRepository categories)
    {
        _livres = livres;
        _auteurs = auteurs;
        _categories = categories;
    }

    public Task<List<LivreDto>> ObtenirLivresAsync() => throw new NotImplementedException();
    public Task<List<LivreDto>> RechercherAsync(string terme) => throw new NotImplementedException();
    public Task<List<LivreDto>> ObtenirParCategorieAsync(int categorieId) => throw new NotImplementedException();
    public Task<List<LivreDto>> ObtenirPageAsync(int page, int taille) => throw new NotImplementedException();
    public Task<LivreDto> AjouterLivreAsync(LivreCreationDto dto) => throw new NotImplementedException();
    public Task SupprimerLivreAsync(int id) => throw new NotImplementedException();
    public Task<List<CategorieDto>> ObtenirCategoriesAsync() => throw new NotImplementedException();
    public Task<List<AuteurDto>> ObtenirAuteursAsync() => throw new NotImplementedException();
    public Task<List<AuteurDto>> ObtenirAuteursSansLivreAsync() => throw new NotImplementedException();
    public Task<List<StatCategorieDto>> ObtenirStatistiquesParCategorieAsync() => throw new NotImplementedException();
}
