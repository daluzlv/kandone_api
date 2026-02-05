using Application.DTOs;
using Application.Projects.Mappings;
using Application.Projects.Queries;
using Domain.Repositories;
using MediatR;

namespace Application.Projects.Handlers;

public class GetProjectByIdCommandHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto?>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectByIdCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDto?> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.Id);
        if (project == null)
        {
            return null;
        }

        var dto = project.ToDto();
        return dto;
    }
}