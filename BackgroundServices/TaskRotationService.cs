using TaskRotator.Services;

namespace TaskRotator.BackgroundServices;

public class TaskRotationHostedService : BackgroundService
{
    private readonly ITaskRotationService _taskRotationService;
    private readonly ILogger<TaskRotationHostedService> _logger;

    public TaskRotationHostedService(ITaskRotationService taskRotationService, ILogger<TaskRotationHostedService> logger)
    {
        _taskRotationService = taskRotationService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Task rotation background service started");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _taskRotationService.PerformTaskRotationAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in background task rotation service");
                // Don't rethrow here - keep the service running
            }

            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
        
        _logger.LogInformation("Task rotation background service stopped");
    }
}
