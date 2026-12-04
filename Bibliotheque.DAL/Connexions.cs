namespace Bibliotheque.DAL;

/// <summary>
/// Chaînes de connexion (SQL Server LocalDB). Modifiez-les si votre instance est différente.
/// </summary>
public static class Connexions
{
    /// <summary>Base créée par EF Core (Code First).</summary>
    public const string CodeFirst =
        @"Server=(localdb)\MSSQLLocalDB;Database=BibliothequeCF;Trusted_Connection=True;TrustServerCertificate=True";

    /// <summary>Base existante créée par Scripts/BibliothequeEmprunts.sql (Data First).</summary>
    public const string DataFirst =
        @"Server=(localdb)\MSSQLLocalDB;Database=BibliothequeEmprunts;Trusted_Connection=True;TrustServerCertificate=True";
}
