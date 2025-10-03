using TaskRotator.BackgroundServices;
using TaskRotator.Models.DTOs;
using TaskRotator.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services with proper DI
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<ITaskAssignmentService, TaskAssignmentService>();
builder.Services.AddSingleton<ITaskService, TaskService>();
builder.Services.AddSingleton<IUserManagementService, UserManagementService>();
builder.Services.AddSingleton<ITaskRotationService, TaskRotationService>();
builder.Services.AddHostedService<TaskRotationHostedService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// User endpoints
app.MapGet("/users", (IUserService userService) => userService.GetAllUsers())
    .WithName("GetAllUsers")
    .WithOpenApi();

app.MapPost("/users", (CreateUserRequest request, IUserService userService) =>
{
    try
    {
        var user = userService.CreateUser(request.Name);
        return Results.Created($"/users/{user.Name}", user);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
})
.WithName("CreateUser")
.WithOpenApi();

app.MapDelete("/users/{name}", (string name, IUserManagementService userManagementService) =>
{
    try
    {
        userManagementService.DeleteUserWithTaskCleanup(name);
        return Results.NoContent();
    }
    catch (ArgumentException ex)
    {
        return Results.NotFound(ex.Message);
    }
})
.WithName("DeleteUser")
.WithOpenApi();

// Task endpoints
app.MapGet("/tasks", (ITaskService taskService) => taskService.GetAllTasks())
    .WithName("GetAllTasks")
    .WithOpenApi();

app.MapPost("/tasks", (CreateTaskRequest request, ITaskService taskService) =>
{
    try
    {
        var task = taskService.CreateTask(request.Title);
        return Results.Created($"/tasks/{task.Id}", task);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
})
.WithName("CreateTask")
.WithOpenApi();

app.MapPut("/tasks/{id}/complete", (Guid id, ITaskService taskService) =>
{
    try
    {
        taskService.CompleteTask(id);
        return Results.Ok();
    }
    catch (ArgumentException ex)
    {
        return Results.NotFound(ex.Message);
    }
})
.WithName("CompleteTask")
.WithOpenApi();

// Task rotation endpoints
app.MapPost("/tasks/rotate", async (ITaskRotationService rotationService) =>
{
    try
    {
        await rotationService.PerformTaskRotationAsync();
        return Results.Ok(new { 
            message = "Task rotation completed successfully",
            lastRotationTime = rotationService.LastRotationTime,
            rotationCount = rotationService.RotationCount
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Task rotation failed: {ex.Message}");
    }
})
.WithName("ManualTaskRotation")
.WithOpenApi();

app.MapGet("/tasks/rotation-status", (ITaskRotationService rotationService) =>
{
    return Results.Ok(new {
        lastRotationTime = rotationService.LastRotationTime,
        rotationCount = rotationService.RotationCount,
        isHealthy = rotationService.LastRotationTime.HasValue
    });
})
.WithName("GetRotationStatus")
.WithOpenApi();

app.Run();
