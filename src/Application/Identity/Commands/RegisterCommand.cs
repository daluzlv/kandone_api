using MediatR;
using Application.DTOs;

namespace Application.Identity.Commands;

public record RegisterCommand(string Email, string Password, string UserName) : IRequest<AuthResultDto>;
