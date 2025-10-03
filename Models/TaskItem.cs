namespace TaskRotator.Models;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TaskState State { get; set; }
    public string? AssignedUserName { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> PreviouslyAssignedUsers { get; set; } = new();
    public HashSet<string> AllUsersWhoHadThisTask { get; set; } = new();
}