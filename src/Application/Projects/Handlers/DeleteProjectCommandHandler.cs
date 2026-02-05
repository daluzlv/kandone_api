using MediatR;
using Domain.Repositories;
using Application.Projects.Commands;

namespace Application.Projects.Handlers;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, bool>
{
    private readonly IProjectRepository _projectRepository;

    public DeleteProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.Id);

        if (project == null || project.UserId != request.UserId)
        {
            return false;
        }

        _projectRepository.Delete(project);
        var result = await _projectRepository.UnitOfWork();

        return result > 0;
    }
}
