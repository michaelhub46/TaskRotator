using TaskRotator.Models;

namespace TaskRotator.Services;

public interface ITaskService
{
    TaskItem CreateTask(string title);
    void CompleteTask(Guid taskId);
    IEnumerable<TaskItem> GetAllTasks();
    TaskItem? GetTask(Guid taskId);
    void RotateTasks();
    void UnassignTasksFromUser(string userName);
}
