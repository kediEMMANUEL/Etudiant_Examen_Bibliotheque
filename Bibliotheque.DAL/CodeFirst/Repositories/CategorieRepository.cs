using Bibliotheque.DAL.CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.DAL.CodeFirst.Repositories;

// TODO A5 : implémenter les méthodes.
public class CategorieRepository : ICategorieRepository
{
    private readonly BibliothequeContext _ctx;

    public CategorieRepository(BibliothequeContext ctx) => _ctx = ctx;

    public Task<List<Categorie>> GetAllAsync() => throw new NotImplementedException();
    public Task<Categorie?> GetByIdAsync(int id) => throw new NotImplementedException();
}
