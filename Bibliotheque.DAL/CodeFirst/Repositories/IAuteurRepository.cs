using Bibliotheque.DAL.CodeFirst.Entities;

namespace Bibliotheque.DAL.CodeFirst.Repositories;

public interface IAuteurRepository
{
    /// <summary>Tous les auteurs avec leur collection Livres chargée, triés par Nom puis Prénom.</summary>
    Task<List<Auteur>> GetAllAsync();

    Task<Auteur?> GetByIdAsync(int id);

    /// <summary>Auteurs n'ayant aucun livre (filtre exécuté côté SQL).</summary>
    Task<List<Auteur>> GetSansLivreAsync();
}
