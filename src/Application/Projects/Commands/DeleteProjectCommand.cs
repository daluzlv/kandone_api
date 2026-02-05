using MediatR;
using Application.Common;

namespace Application.Projects.Commands;

public record DeleteProjectCommand(Guid Id) : IRequest<bool>, IUserContextRequest
{
    public Guid UserId { get; set; }
}
