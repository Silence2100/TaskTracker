using TaskTracker.Application.Common.Exceptions;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Mappings;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Application.Services;

public class TaskService : ITaskService
{
    private readonly IProjectRepository _projectRepository;

    public TaskService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<List<TaskDto>> GetByProjectAsync(Guid projectId, Guid userId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId) ?? throw new ProjectNotFoundException(projectId);

        if (!project.IsMember(userId))
            throw new AccessDeniedException(userId, projectId, reason: "User is not a member of the project.");

        return project.Tasks
            .OrderByDescending(task => task.CreatedAt)
            .Select(task => ToTaskDto(task, project.Name))
            .ToList();
    }

    public async Task<TaskDto> GetByIdAsync(Guid projectId, int taskId, Guid userId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId) ?? throw new ProjectNotFoundException(projectId);

        if (!project.IsMember(userId))
            throw new AccessDeniedException(userId, projectId, reason: "User is not a member of the project.");

        var task = project.FindTask(taskId) ?? throw new TaskNotFoundException(projectId, taskId);

        return ToTaskDto(task, project.Name);
    }

    public async Task<TaskDto> CreateAsync(Guid projectId, CreateTaskDto dto, Guid authorId)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Trim().Length > 200)
            throw new RequestValidationException("Title must contain 1 to 200 characters.");

        if (dto.Description?.Length > 2000)
            throw new RequestValidationException("Description cannot exceed 2000 characters.");

        if (dto.AssignedUserId == Guid.Empty)
            throw new RequestValidationException("Assigned user ID cannot be empty.");

        var project = await _projectRepository.GetForUpdateAsync(projectId) 
            ?? throw new ProjectNotFoundException(projectId);

        if (!project.IsMember(authorId))
            throw new AccessDeniedException(authorId, projectId, reason: "Task author is not a member of the project.");

        if (dto.AssignedUserId is not null && !project.IsMember(dto.AssignedUserId))
            throw new RequestValidationException("Assigned user is not a member of the project.");

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description)
                ? null
                : dto.Description.Trim(),
            Deadline = NormalizeDateTime(dto.Deadline),
            Status = TaskItemStatus.Todo,
            AssignedUserId = dto.AssignedUserId,
            AuthorId = authorId,
            CreatedAt = DateTime.UtcNow
        };

        project.AddTask(task);

        await _projectRepository.SaveChangesAsync();

        return ToTaskDto(task, project.Name);
    }

    public async Task DeleteAsync(Guid projectId, int taskId, Guid userId)
    {
        var project = await GetProjectForEditAsync(projectId, userId);

        if (!project.RemoveTask(taskId))
            throw new TaskNotFoundException(projectId, taskId);

        await _projectRepository.SaveChangesAsync();
    }

    public async Task<TaskDto> UpdateDetailsAsync(Guid projectId, int taskId, UpdateTaskDto dto, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Trim().Length > 200)
            throw new RequestValidationException("Title must contain 1 to 200 characters.");

        if (dto.Description?.Length > 2000)
            throw new RequestValidationException("Description cannot exceed 2000 characters.");

        var project = await GetProjectForEditAsync(projectId, userId);

        var task = project.UpdateTaskDetails(taskId, dto.Title, dto.Description)
            ?? throw new TaskNotFoundException(projectId, taskId);

        await _projectRepository.SaveChangesAsync();

        return ToTaskDto(task, project.Name);
    }

    public async Task<TaskDto> AssignMemberAsync(Guid projectId, int taskId, AssignTaskMemberDto dto, Guid userId)
    {
        if (dto.AssignedUserId == Guid.Empty)
            throw new RequestValidationException("Assigned user ID cannot be empty.");

        var project = await GetProjectForEditAsync(projectId, userId);

        if (project.FindTask(taskId) is null)
            throw new TaskNotFoundException(projectId, taskId);

        if (dto.AssignedUserId is not null && !project.IsMember(dto.AssignedUserId))
            throw new RequestValidationException("Assigned user is not a member of the project.");

        var task = project.AssignTaskMember(taskId, dto.AssignedUserId)
            ?? throw new TaskNotFoundException(projectId, taskId);

        await _projectRepository.SaveChangesAsync();

        return ToTaskDto(task, project.Name);
    }

    public async Task<TaskDto> UpdateStatusAsync(Guid projectId, int taskId, UpdateTaskStatusDto dto, Guid userId)
    {
        if (!Enum.IsDefined(typeof(TaskItemStatus), dto.Status))
            throw new RequestValidationException("Invalid task status.");

        var project = await GetProjectForEditAsync(projectId, userId);

        var task = project.ChangeTaskStatus(taskId, dto.Status)
            ?? throw new TaskNotFoundException(projectId, taskId);

        await _projectRepository.SaveChangesAsync();

        return ToTaskDto(task, project.Name);
    }

    private async Task<Project> GetProjectForEditAsync(Guid projectId, Guid userId)
    {
        var project = await _projectRepository.GetForUpdateAsync(projectId)
            ?? throw new ProjectNotFoundException(projectId);

        if (!project.IsMember(userId))
        {
            throw new AccessDeniedException(userId, projectId, reason: "User is not a member of the project.");
        }

        return project;
    }

    private static TaskDto ToTaskDto(TaskItem task, string projectName)
    {
        var dto = task.ToDto();
        dto.ProjectName = projectName;

        return dto;
    }

    private static DateTime? NormalizeDateTime(DateTime? dateTime)
    {
        if (dateTime is null)
            return null;

        if (dateTime.Value.Kind == DateTimeKind.Unspecified)
            return DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);

        return dateTime.Value.ToUniversalTime();
    }
}