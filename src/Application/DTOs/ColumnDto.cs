namespace Application.DTOs;

public class ColumnDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
    public List<TaskDto> Tasks { get; set; } = [];
}