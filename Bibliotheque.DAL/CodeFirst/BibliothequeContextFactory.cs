using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bibliotheque.DAL.CodeFirst;

/// <summary>
/// Fabrique utilisée UNIQUEMENT par les outils "dotnet ef" (migrations) au moment de la conception.
/// </summary>
public class BibliothequeContextFactory : IDesignTimeDbContextFactory<BibliothequeContext>
{
    public BibliothequeContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BibliothequeContext>()
            .UseSqlServer(Connexions.CodeFirst)
            .Options;

        return new BibliothequeContext(options);
    }
}
