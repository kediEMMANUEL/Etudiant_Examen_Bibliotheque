using Bibliotheque.DAL.CodeFirst.Entities;

namespace Bibliotheque.DAL.CodeFirst;

/// <summary>
/// Jeu de données initial fourni. À brancher dans OnModelCreating avec HasData (question A2).
/// Les propriétés de navigation ne doivent PAS être renseignées dans les données de seed.
/// </summary>
public static class SeedData
{
    public static readonly Categorie[] Categories =
    {
        new() { Id = 1, Nom = "Roman" },
        new() { Id = 2, Nom = "Science-fiction" },
        new() { Id = 3, Nom = "Informatique" },
        new() { Id = 4, Nom = "Histoire" }
    };

    public static readonly Auteur[] Auteurs =
    {
        new() { Id = 1, Nom = "Hugo",    Prenom = "Victor", Nationalite = "France",      DateNaissance = new DateTime(1802, 2, 26) },
        new() { Id = 2, Nom = "Asimov",  Prenom = "Isaac",  Nationalite = "États-Unis",  DateNaissance = new DateTime(1920, 1, 2) },
        new() { Id = 3, Nom = "Martin",  Prenom = "Robert", Nationalite = "États-Unis",  DateNaissance = new DateTime(1952, 12, 5) },
        new() { Id = 4, Nom = "Camus",   Prenom = "Albert", Nationalite = "France",      DateNaissance = new DateTime(1913, 11, 7) },
        new() { Id = 5, Nom = "Herbert", Prenom = "Frank",  Nationalite = "États-Unis",  DateNaissance = new DateTime(1920, 10, 8) },
        new() { Id = 6, Nom = "Tremblay",Prenom = "Michel", Nationalite = "Canada",      DateNaissance = new DateTime(1942, 6, 25) }
    };

    public static readonly Livre[] Livres =
    {
        new() { Id = 1,  Titre = "Les Misérables",        Isbn = "9782070409228", AnneePublication = 1862, Prix = 14.95m, NbExemplaires = 3, AuteurId = 1, CategorieId = 1 },
        new() { Id = 2,  Titre = "Notre-Dame de Paris",   Isbn = "9782070409341", AnneePublication = 1831, Prix = 12.50m, NbExemplaires = 2, AuteurId = 1, CategorieId = 1 },
        new() { Id = 3,  Titre = "Fondation",             Isbn = "9782070415700", AnneePublication = 1951, Prix = 13.95m, NbExemplaires = 3, AuteurId = 2, CategorieId = 2 },
        new() { Id = 4,  Titre = "Les Robots",            Isbn = "9782070415717", AnneePublication = 1950, Prix = 11.95m, NbExemplaires = 2, AuteurId = 2, CategorieId = 2 },
        new() { Id = 5,  Titre = "Clean Code",            Isbn = "9780132350884", AnneePublication = 2008, Prix = 49.99m, NbExemplaires = 4, AuteurId = 3, CategorieId = 3 },
        new() { Id = 6,  Titre = "Clean Architecture",    Isbn = "9780134494166", AnneePublication = 2017, Prix = 44.99m, NbExemplaires = 3, AuteurId = 3, CategorieId = 3 },
        new() { Id = 7,  Titre = "L'Étranger",            Isbn = "9782070360024", AnneePublication = 1942, Prix = 9.95m,  NbExemplaires = 5, AuteurId = 4, CategorieId = 1 },
        new() { Id = 8,  Titre = "La Peste",              Isbn = "9782070360420", AnneePublication = 1947, Prix = 10.95m, NbExemplaires = 3, AuteurId = 4, CategorieId = 1 },
        new() { Id = 9,  Titre = "Dune",                  Isbn = "9782266320481", AnneePublication = 1965, Prix = 16.90m, NbExemplaires = 3, AuteurId = 5, CategorieId = 2 },
        new() { Id = 10, Titre = "Le Messie de Dune",     Isbn = "9782266320498", AnneePublication = 1969, Prix = 15.90m, NbExemplaires = 2, AuteurId = 5, CategorieId = 2 }
    };
}
