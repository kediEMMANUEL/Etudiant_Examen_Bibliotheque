using Bibliotheque.BLL.Dtos;

namespace Bibliotheque.BLL.Services;

public interface IEmpruntService
{
    Task<List<MembreDto>> ObtenirMembresAsync();
    Task<EmpruntDto> EmprunterAsync(int membreId, int livreId);
    Task<EmpruntDto> RetournerAsync(int empruntId);
    Task<List<EmpruntDto>> ObtenirEnRetardAsync();
    Task<List<EmpruntDto>> ObtenirHistoriqueMembreAsync(int membreId);
    Task<List<LivreEmprunteDto>> ObtenirTopLivresAsync(int n);
}
