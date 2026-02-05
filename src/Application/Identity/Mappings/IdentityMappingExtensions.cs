using Application.DTOs;
using Domain.Services;

namespace Application.Identity.Mappings;

public static class IdentityMappingExtensions
{
    public static AuthResultDto ToDto(this IdentityResultDto user)
    {
        return new AuthResultDto
        {
            Success = user.Success,
            Token = user.Token,
            Errors = [.. user.Errors]
        };
    }
}