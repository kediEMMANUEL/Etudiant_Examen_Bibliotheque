namespace Bibliotheque.BLL.Exceptions;

/// <summary>Violation d'une règle métier. Le message est destiné à l'utilisateur final.</summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }
}
