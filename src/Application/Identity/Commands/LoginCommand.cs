using MediatR;
using Application.DTOs;

namespace Application.Identity.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;
