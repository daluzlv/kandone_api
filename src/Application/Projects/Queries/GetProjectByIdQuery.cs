using MediatR;
using Application.DTOs;
using Application.Common;

namespace Application.Projects.Queries;

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto?>, IUserContextRequest
{
    public Guid UserId { get; set; }
}
