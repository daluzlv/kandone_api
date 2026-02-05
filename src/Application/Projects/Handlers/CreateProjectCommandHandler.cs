using MediatR;
using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Application.Projects.Commands;

namespace Application.Projects.Handlers;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    private readonly IProjectRepository _projectRepository;

    public CreateProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new Project(request.Name, request.UserId, request.Description);
        await _projectRepository.AddAsync(project);
        await _projectRepository.UnitOfWork();

        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Columns = []
        };
    }
}
