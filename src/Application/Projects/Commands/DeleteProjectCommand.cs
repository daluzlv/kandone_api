using MediatR;

namespace Application.Projects.Commands;

public record DeleteProjectCommand(Guid Id) : IRequest<bool>;
