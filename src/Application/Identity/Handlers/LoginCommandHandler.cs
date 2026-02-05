using MediatR;
using Application.DTOs;
using Application.Identity.Commands;
using Domain.Services;
using Application.Identity.Mappings;

namespace Application.Identity.Handlers;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.LoginAsync(request.Email, request.Password);
        return result.ToDto();
    }
}
