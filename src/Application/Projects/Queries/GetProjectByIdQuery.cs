using MediatR;
using Application.DTOs;

namespace Application.Projects.Queries;

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto?>;
