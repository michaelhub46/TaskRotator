using TaskRotator.Models;

namespace TaskRotator.Services;

public class TaskAssignmentService : ITaskAssignmentService
{
    private readonly IUserService _userService;

    public TaskAssignmentService(IUserService userService)
    {
        _userService = userService;
    }

    public bool TryAssignTaskToAvailableUser(TaskItem task)
    {
        var availableUser = FindAvailableUserForNewTask(task);
        if (availableUser != null)
        {
            AssignTaskToUser(task, availableUser);
            return true;
        }
        return false;
    }

    public User? FindNextUserForRotation(TaskItem task)
    {
        return _userService.GetAllUsers()
            .Where(u => _userService.CanAssignMoreTasks(u.Name) && 
                       u.Name != task.AssignedUserName &&
                       !task.PreviouslyAssignedUsers.Contains(u.Name))
            .OrderBy(_ => Random.Shared.Next())
            .FirstOrDefault();
    }

    public void AssignTaskToUser(TaskItem task, User user)
    {
        // Unassign from current user first
        UnassignTask(task);
        
        // Assign to new user
        task.AssignedUserName = user.Name;
        task.State = TaskState.InProgress;
        task.AllUsersWhoHadThisTask.Add(user.Name);
        user.AssignedTaskIds.Add(task.Id);
    }

    public void UnassignTask(TaskItem task)
    {
        if (!string.IsNullOrEmpty(task.AssignedUserName))
        {
            var currentUser = _userService.GetUser(task.AssignedUserName);
            if (currentUser != null)
            {
                currentUser.AssignedTaskIds.Remove(task.Id);
            }
        }
        task.AssignedUserName = null;
    }

    public bool ShouldCompleteTask(TaskItem task)
    {
        var allUsers = _userService.GetAllUsers().Select(u => u.Name).ToHashSet();
        return allUsers.IsSubsetOf(task.AllUsersWhoHadThisTask);
    }

    private User? FindAvailableUserForNewTask(TaskItem task)
    {
        return _userService.GetAllUsers()
            .Where(u => _userService.CanAssignMoreTasks(u.Name))
            .OrderBy(_ => Random.Shared.Next())
            .FirstOrDefault();
    }
}