namespace TaskRotator.Services;

public interface ITaskRotationService
{
    /// <summary>
    /// Manually triggers task rotation logic
    /// </summary>
    /// <returns>A task representing the asynchronous rotation operation</returns>
    Task PerformTaskRotationAsync();
    
    /// <summary>
    /// Gets the last rotation time for monitoring purposes
    /// </summary>
    DateTime? LastRotationTime { get; }
    
    /// <summary>
    /// Gets the number of successful rotations performed
    /// </summary>
    int RotationCount { get; }
}