namespace TaskRotator.Models;

public class User
{
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<Guid> AssignedTaskIds { get; set; } = new();
}