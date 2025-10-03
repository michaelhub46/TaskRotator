namespace TaskRotator.Services;

public interface IUserManagementService
{
    void DeleteUserWithTaskCleanup(string userName);
}