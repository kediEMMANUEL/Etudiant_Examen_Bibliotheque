using Bibliotheque.DAL.CodeFirst.Entities;

namespace Bibliotheque.DAL.CodeFirst.Repositories;

public interface ICategorieRepository
{
    /// <summary>Toutes les catégories triées par nom.</summary>
    Task<List<Categorie>> GetAllAsync();

    Task<Categorie?> GetByIdAsync(int id);
}
