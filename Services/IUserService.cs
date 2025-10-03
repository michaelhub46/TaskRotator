using TaskRotator.Models;

namespace TaskRotator.Services;

public interface IUserService
{
    User CreateUser(string name);
    void DeleteUser(string name);
    IEnumerable<User> GetAllUsers();
    User? GetUser(string name);
    bool CanAssignMoreTasks(string userName);
    User? GetAvailableUserForTask(TaskItem task);
}
