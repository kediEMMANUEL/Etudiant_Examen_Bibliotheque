using Bibliotheque.DAL.CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.DAL.CodeFirst.Repositories;

// TODO A5 : implémenter les méthodes.
public class AuteurRepository : IAuteurRepository
{
    private readonly BibliothequeContext _ctx;

    public AuteurRepository(BibliothequeContext ctx) => _ctx = ctx;

    public Task<List<Auteur>> GetAllAsync() => throw new NotImplementedException();
    public Task<Auteur?> GetByIdAsync(int id) => throw new NotImplementedException();
    public Task<List<Auteur>> GetSansLivreAsync() => throw new NotImplementedException();
}
