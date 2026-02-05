namespace Application.Common;

/// <summary>
/// Marca um requisito (Command/Query) que necesita automaticamente estar associado ao usuário logado
/// </summary>
public interface IUserContextRequest
{
    Guid UserId { get; set; }
}
