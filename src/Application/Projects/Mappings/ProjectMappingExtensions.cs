using Application.DTOs;
using Domain.Entities;

namespace Application.Projects.Mappings;

public static class ProjectMappingExtensions
{
    public static ProjectDto ToDto(this Project project)
    {
        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Columns = [.. project.Columns.Select(c => c.ToDto())]
        };
    }

    private static ColumnDto ToDto(this Domain.Entities.Column column)
    {
        return new ColumnDto
        {
            Id = column.Id,
            Name = column.Name,
            Order = column.Order,
            IsActive = column.IsActive,
            Tasks = [.. column.Tasks.Select(t => t.ToDto())]
        };
    }

    private static TaskDto ToDto(this Domain.Entities.Task task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title
        };
    }
}