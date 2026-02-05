using MediatR;
using Application.DTOs;
using Application.Common;

namespace Application.Projects.Commands;

public record CreateProjectCommand(string Name, string? Description) : IRequest<ProjectDto>, IUserContextRequest
{
    public Guid UserId { get; set; }
}
