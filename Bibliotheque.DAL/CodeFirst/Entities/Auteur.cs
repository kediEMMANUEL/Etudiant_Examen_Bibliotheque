namespace Bibliotheque.DAL.CodeFirst.Entities;

public class Auteur
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public string Prenom { get; set; } = null!;
    public string? Nationalite { get; set; }
    public DateTime DateNaissance { get; set; }

    public ICollection<Livre> Livres { get; set; } = new List<Livre>();
}
