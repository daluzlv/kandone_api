using Domain.Entities;

namespace Domain.Repositories;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task AddAsync(Project project);
    void Update(Project project);
    void Delete(Project project);
    Task<IEnumerable<Project>> GetByUserAsync(Guid userId);
    Task<int> UnitOfWork(); // Represents saving changes to the underlying data store
}
