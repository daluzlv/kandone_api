using Domain.Common;

namespace Domain.Entities;

public class Task : Entity
{
    public string Title { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public bool IsComplete { get; private set; }
    public DateTime? DueDate { get; private set; }
    public Guid ColumnId { get; private set; }

    private Task() { }

    public Task(string title, string? notes = null, DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task item title cannot be null or empty.", nameof(title));
        }

        Title = title;
        Notes = notes;
        IsComplete = false;
        DueDate = dueDate;
    }

    public void UpdateTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("Task item title cannot be null or empty.", nameof(newTitle));
        }
        Title = newTitle;
    }

    public void UpdateNotes(string? newNotes)
    {
        Notes = newNotes;
    }

    public void MarkAsComplete()
    {
        if (!IsComplete)
        {
            IsComplete = true;
        }
    }

    public void MarkAsIncomplete()
    {
        if (IsComplete)
        {
            IsComplete = false;
        }
    }

    public void SetDueDate(DateTime? newDueDate)
    {
        DueDate = newDueDate;
    }
}
