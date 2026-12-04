using Bibliotheque.DAL.CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.DAL.CodeFirst;

public class BibliothequeContext : DbContext
{
    public BibliothequeContext(DbContextOptions<BibliothequeContext> options) : base(options)
    {
    }

    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Livre> Livres => Set<Livre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TODO A1 : configuration Fluent API (tables, longueurs, index, précision, CHECK, relations).

        // TODO A2 : injection du jeu de données avec HasData(SeedData.Categories / Auteurs / Livres).
    }
}
