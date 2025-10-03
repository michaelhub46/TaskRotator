using System.Collections.Concurrent;
using TaskRotator.Models;

namespace TaskRotator.Services;

public class TaskService : ITaskService
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();
    private readonly ITaskAssignmentService _taskAssignmentService;

    public TaskService(ITaskAssignmentService taskAssignmentService)
    {
        _taskAssignmentService = taskAssignmentService;
    }

    public TaskItem CreateTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty");

        // Check for unique title
        if (_tasks.Values.Any(t => t.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException($"Task with title '{title}' already exists");

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            State = TaskState.Waiting,
            CreatedAt = DateTime.UtcNow
        };

        // Try to assign to an available user using the assignment service
        if (!_taskAssignmentService.TryAssignTaskToAvailableUser(task))
        {
            // Task remains in Waiting state if no users available
            task.State = TaskState.Waiting;
        }

        _tasks.TryAdd(task.Id, task);
        return task;
    }

    public void CompleteTask(Guid taskId)
    {
        if (!_tasks.TryGetValue(taskId, out var task))
            throw new ArgumentException($"Task with ID '{taskId}' not found");

        _taskAssignmentService.UnassignTask(task);
        task.State = TaskState.Completed;
    }

    public IEnumerable<TaskItem> GetAllTasks() => _tasks.Values;

    public TaskItem? GetTask(Guid taskId) => _tasks.TryGetValue(taskId, out var task) ? task : null;

    public void UnassignTasksFromUser(string userName)
    {
        foreach (var task in _tasks.Values.Where(t => t.AssignedUserName == userName))
        {
            _taskAssignmentService.UnassignTask(task);
            task.State = TaskState.Waiting;
        }
    }

    public void RotateTasks()
    {
        var tasksToRotate = _tasks.Values
            .Where(t => t.State == TaskState.InProgress && !string.IsNullOrEmpty(t.AssignedUserName))
            .ToList();

        foreach (var task in tasksToRotate)
        {
            // Move current user to previously assigned list
            if (!string.IsNullOrEmpty(task.AssignedUserName))
            {
                task.PreviouslyAssignedUsers.Insert(0, task.AssignedUserName);
                
                // Keep only the last assigned user in the previous list for next round restriction
                if (task.PreviouslyAssignedUsers.Count > 1)
                    task.PreviouslyAssignedUsers = task.PreviouslyAssignedUsers.Take(1).ToList();
            }

            // Check if task should be completed
            if (_taskAssignmentService.ShouldCompleteTask(task))
            {
                CompleteTask(task.Id);
                continue;
            }

            // Find next available user using assignment service
            var nextUser = _taskAssignmentService.FindNextUserForRotation(task);
            
            if (nextUser != null)
            {
                _taskAssignmentService.AssignTaskToUser(task, nextUser);
            }
            else
            {
                // No available users, put task in waiting state
                _taskAssignmentService.UnassignTask(task);
                task.State = TaskState.Waiting;
            }
        }

        // Try to assign waiting tasks to available users
        var waitingTasks = _tasks.Values.Where(t => t.State == TaskState.Waiting).ToList();
        foreach (var waitingTask in waitingTasks)
        {
            _taskAssignmentService.TryAssignTaskToAvailableUser(waitingTask);
        }
    }
}