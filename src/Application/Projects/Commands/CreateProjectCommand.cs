using MediatR;
using Application.DTOs;

namespace Application.Projects.Commands;

public record CreateProjectCommand(string Name, string? Description) : IRequest<ProjectDto>;
