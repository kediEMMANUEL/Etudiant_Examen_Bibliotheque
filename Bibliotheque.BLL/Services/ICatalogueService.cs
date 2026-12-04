using Bibliotheque.BLL.Dtos;

namespace Bibliotheque.BLL.Services;

public interface ICatalogueService
{
    Task<List<LivreDto>> ObtenirLivresAsync();
    Task<List<LivreDto>> RechercherAsync(string terme);
    Task<List<LivreDto>> ObtenirParCategorieAsync(int categorieId);
    Task<List<LivreDto>> ObtenirPageAsync(int page, int taille);
    Task<LivreDto> AjouterLivreAsync(LivreCreationDto dto);
    Task SupprimerLivreAsync(int id);

    Task<List<CategorieDto>> ObtenirCategoriesAsync();
    Task<List<AuteurDto>> ObtenirAuteursAsync();
    Task<List<AuteurDto>> ObtenirAuteursSansLivreAsync();
    Task<List<StatCategorieDto>> ObtenirStatistiquesParCategorieAsync();
}
