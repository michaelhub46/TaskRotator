using TaskRotator.Models;

namespace TaskRotator.Services;

public interface ITaskAssignmentService
{
    /// <summary>
    /// Assigns a task to an available user if possible
    /// </summary>
    /// <param name="task">The task to assign</param>
    /// <returns>True if assignment was successful, false otherwise</returns>
    bool TryAssignTaskToAvailableUser(TaskItem task);
    
    /// <summary>
    /// Finds the next available user for task rotation
    /// </summary>
    /// <param name="task">The task to rotate</param>
    /// <returns>The next available user or null if none found</returns>
    User? FindNextUserForRotation(TaskItem task);
    
    /// <summary>
    /// Assigns a specific task to a specific user
    /// </summary>
    /// <param name="task">The task to assign</param>
    /// <param name="user">The user to assign the task to</param>
    void AssignTaskToUser(TaskItem task, User user);
    
    /// <summary>
    /// Unassigns a task from its current user
    /// </summary>
    /// <param name="task">The task to unassign</param>
    void UnassignTask(TaskItem task);
    
    /// <summary>
    /// Checks if a task should be marked as completed based on assignment history
    /// </summary>
    /// <param name="task">The task to check</param>
    /// <returns>True if the task should be completed</returns>
    bool ShouldCompleteTask(TaskItem task);
}
