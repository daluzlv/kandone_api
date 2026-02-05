using MediatR;
using Application.DTOs;
using Application.Identity.Commands;
using Domain.Services;
using Application.Identity.Mappings;

namespace Application.Identity.Handlers;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResultDto>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.RegisterAsync(request.Email, request.Password, request.UserName);
        return result.ToDto();
    }
}
