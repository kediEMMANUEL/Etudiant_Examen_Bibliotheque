using Bibliotheque.DAL.CodeFirst.Entities;

namespace Bibliotheque.DAL.CodeFirst.Repositories;

public interface ILivreRepository
{
    /// <summary>Tous les livres (Auteur et Categorie inclus), triés par titre, sans suivi.</summary>
    Task<List<Livre>> GetAllAsync();

    /// <summary>Un livre (Auteur et Categorie inclus) ou null.</summary>
    Task<Livre?> GetByIdAsync(int id);

    /// <summary>Un livre par ISBN exact (relations incluses) ou null.</summary>
    Task<Livre?> GetByIsbnAsync(string isbn);

    /// <summary>Livres dont le titre contient le terme, triés par titre.</summary>
    Task<List<Livre>> SearchByTitreAsync(string terme);

    Task<List<Livre>> GetByCategorieAsync(int categorieId);

    Task<List<Livre>> GetByAuteurAsync(int auteurId);

    /// <summary>Livres dont l'identifiant fait partie de la liste (une seule requête SQL).</summary>
    Task<List<Livre>> GetByIdsAsync(IEnumerable<int> ids);

    /// <summary>Pagination serveur : tri par titre puis Id. page commence à 1.</summary>
    Task<List<Livre>> GetPageAsync(int page, int taille);

    Task AddAsync(Livre livre);

    Task UpdateAsync(Livre livre);

    Task DeleteAsync(int id);
}
