using System.Security.AccessControl;
using Domain.Common;

namespace Domain.Entities;

public class Column : Entity
{
    public string Name { get; private set; } = string.Empty;
    public int Order { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Guid ProjectId { get; private set; }
    private readonly List<Task> _tasks = [];
    public IReadOnlyCollection<Task> Tasks => _tasks.AsReadOnly();

    private Column() { }

    public Column(string name, int order)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Column name cannot be null or empty.", nameof(name));
        }

        Name = name;
        Order = order;
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Column name cannot be null or empty.", nameof(newName));
        }

        Name = newName;
    }

    public void UpdateOrder(int newOrder)
    {
        Order = newOrder;
    }

    public void Delete()
    {
        IsActive = false;
    }

    public Task AddTask(string title, string? notes = null, DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task item title cannot be null or empty.", nameof(title));
        }

        var column = new Task(title, notes, dueDate);
        _tasks.Add(column);
        return column;
    }

    public void RemoveTask(Guid columnId)
    {
        var columnToRemove = _tasks.FirstOrDefault(t => t.Id == columnId);
        if (columnToRemove != null)
        {
            _tasks.Remove(columnToRemove);
        }
    }
}