namespace Bibliotheque.BLL.Dtos;

public record CategorieDto(int Id, string Nom);

public record AuteurDto(int Id, string NomComplet, int NbLivres);

public record LivreDto(
    int Id,
    string Titre,
    string Isbn,
    int AnneePublication,
    decimal Prix,
    int NbExemplaires,
    string Auteur,
    string Categorie);

public record LivreCreationDto(
    string Titre,
    string Isbn,
    int AnneePublication,
    decimal Prix,
    int NbExemplaires,
    int AuteurId,
    int CategorieId);

public record StatCategorieDto(
    string Categorie,
    int NbLivres,
    decimal PrixMoyen,
    string LivreLePlusCher);

public record MembreDto(int MembreId, string NomComplet, string Email, bool Actif);

public record EmpruntDto(
    int EmpruntId,
    string Membre,
    string Livre,
    DateTime DateEmprunt,
    DateTime DateRetourPrevue,
    DateTime? DateRetourEffective,
    int JoursRetard,
    decimal Penalite);

public record LivreEmprunteDto(int LivreId, string Titre, int NbEmprunts);
