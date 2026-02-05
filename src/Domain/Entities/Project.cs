using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Entities;

public class Project : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    private readonly List<Column> _columns = [];
    public IReadOnlyCollection<Column> Columns => _columns.AsReadOnly();

    private Project() { }

    public Project(string name, Guid userId, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name cannot be null or empty.", nameof(name));
        }

        Name = name;
        UserId = userId;
        Description = description;
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Project name cannot be null or empty.", nameof(newName));
        }
        Name = newName;
    }

    public void UpdateDescription(string? newDescription)
    {
        Description = newDescription;
    }

    public Column AddColumn(string name, int? order = null, DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Column name cannot be null or empty.", nameof(name));
        }

        order ??= Columns.Count;
        var column = new Column(name, order.Value);
        _columns.Add(column);

        return column;
    }

    public void RemoveColumn(Guid columnId)
    {
        var columnToRemove = _columns.FirstOrDefault(t => t.Id == columnId);
        if (columnToRemove != null)
        {
            _columns.Remove(columnToRemove);
        }
    }
}
