using TaskRotator.Services;

namespace TaskRotator.BackgroundServices;

public class TaskRotationService : ITaskRotationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TaskRotationService> _logger;
    private DateTime? _lastRotationTime;
    private int _rotationCount;

    public TaskRotationService(IServiceProvider serviceProvider, ILogger<TaskRotationService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public DateTime? LastRotationTime => _lastRotationTime;
    public int RotationCount => _rotationCount;

    public async Task PerformTaskRotationAsync()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

            // Use Task.Run to ensure this runs asynchronously and doesn't block
            await Task.Run(() => taskService.RotateTasks());
            
            _lastRotationTime = DateTime.UtcNow;
            _rotationCount++;
            
            _logger.LogInformation("Task rotation completed at {Time}. Total rotations: {Count}", 
                _lastRotationTime, _rotationCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during task rotation");
            throw; // Re-throw for manual calls to handle appropriately
        }
    }
}