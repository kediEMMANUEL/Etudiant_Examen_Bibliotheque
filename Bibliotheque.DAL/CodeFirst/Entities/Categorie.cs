namespace Bibliotheque.DAL.CodeFirst.Entities;

public class Categorie
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;

    public ICollection<Livre> Livres { get; set; } = new List<Livre>();
}
