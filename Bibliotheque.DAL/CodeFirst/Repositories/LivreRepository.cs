using Bibliotheque.DAL.CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.DAL.CodeFirst.Repositories;

// TODO A5 : implémenter toutes les méthodes (LINQ to Entities, async, lectures sans suivi).
public class LivreRepository : ILivreRepository
{
    private readonly BibliothequeContext _ctx;

    public LivreRepository(BibliothequeContext ctx) => _ctx = ctx;

    public Task<List<Livre>> GetAllAsync() => throw new NotImplementedException();
    public Task<Livre?> GetByIdAsync(int id) => throw new NotImplementedException();
    public Task<Livre?> GetByIsbnAsync(string isbn) => throw new NotImplementedException();
    public Task<List<Livre>> SearchByTitreAsync(string terme) => throw new NotImplementedException();
    public Task<List<Livre>> GetByCategorieAsync(int categorieId) => throw new NotImplementedException();
    public Task<List<Livre>> GetByAuteurAsync(int auteurId) => throw new NotImplementedException();
    public Task<List<Livre>> GetByIdsAsync(IEnumerable<int> ids) => throw new NotImplementedException();
    public Task<List<Livre>> GetPageAsync(int page, int taille) => throw new NotImplementedException();
    public Task AddAsync(Livre livre) => throw new NotImplementedException();
    public Task UpdateAsync(Livre livre) => throw new NotImplementedException();
    public Task DeleteAsync(int id) => throw new NotImplementedException();
}
