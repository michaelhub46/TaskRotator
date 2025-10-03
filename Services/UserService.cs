using System.Collections.Concurrent;
using TaskRotator.Models;

namespace TaskRotator.Services;

public class UserService : IUserService
{
    private readonly ConcurrentDictionary<string, User> _users = new();

    public User CreateUser(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be empty");

        var user = new User
        {
            Name = name.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        if (!_users.TryAdd(user.Name, user))
            throw new ArgumentException($"User with name '{name}' already exists");

        return user;
    }

    public void DeleteUser(string name)
    {
        if (!_users.TryRemove(name, out var user))
            throw new ArgumentException($"User '{name}' not found");

        // Note: Task unassignment will be handled by the calling service to avoid circular dependency
    }

    public IEnumerable<User> GetAllUsers() => _users.Values;

    public User? GetUser(string name) => _users.TryGetValue(name, out var user) ? user : null;

    public bool CanAssignMoreTasks(string userName)
    {
        var user = GetUser(userName);
        return user != null && user.AssignedTaskIds.Count < 3;
    }

    public User? GetAvailableUserForTask(TaskItem task)
    {
        return _users.Values
            .Where(u => CanAssignMoreTasks(u.Name) && 
                       u.Name != task.AssignedUserName &&
                       !task.PreviouslyAssignedUsers.Contains(u.Name))
            .OrderBy(_ => Random.Shared.Next())
            .FirstOrDefault();
    }
}