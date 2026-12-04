namespace Bibliotheque.DAL.CodeFirst.Entities;

public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; } = null!;
    public string Isbn { get; set; } = null!;
    public int AnneePublication { get; set; }
    public decimal Prix { get; set; }
    public int NbExemplaires { get; set; }

    public int AuteurId { get; set; }
    public Auteur Auteur { get; set; } = null!;

    public int CategorieId { get; set; }
    public Categorie Categorie { get; set; } = null!;

    // TODO A4 : ajouter ici la propriété facultative "Resume" (voir énoncé).
}
