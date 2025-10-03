namespace TaskRotator.Services;

public class UserManagementService : IUserManagementService
{
    private readonly IUserService _userService;
    private readonly ITaskService _taskService;

    public UserManagementService(IUserService userService, ITaskService taskService)
    {
        _userService = userService;
        _taskService = taskService;
    }

    public void DeleteUserWithTaskCleanup(string userName)
    {
        // First unassign all tasks from the user
        _taskService.UnassignTasksFromUser(userName);
        
        // Then delete the user
        _userService.DeleteUser(userName);
    }
}