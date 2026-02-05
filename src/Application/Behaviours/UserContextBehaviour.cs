using Domain.Services;
using MediatR;
using Application.Common;

namespace Application.Behaviours;

/// <summary>
/// Behavior que automaticamente injeta o UserId do usuário logado em comandos/queries que implementam IUserContextRequest
/// </summary>
public class UserContextBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, IUserContextRequest
{
    private readonly IIdentityService _identityService;

    public UserContextBehaviour(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_identityService.IsAuthenticated || string.IsNullOrEmpty(_identityService.UserId))
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        request.UserId = Guid.Parse(_identityService.UserId);
        return await next();
    }
}
