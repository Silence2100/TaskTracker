using TaskTracker.Application.DTOs.Tasks;

namespace TaskTracker.Application.Interfaces;

public interface ITaskService
{
    Task<List<TaskDto>> GetByProjectAsync(Guid projectId, Guid userId);

    Task<TaskDto> GetByIdAsync(Guid projectId, int taskId, Guid userId);

    Task<TaskDto> CreateAsync(Guid projectId, CreateTaskDto dto, Guid authorId);

    Task DeleteAsync(Guid projectId, int taskId, Guid userId);

    Task<TaskDto> UpdateDetailsAsync(Guid projectId, int taskId, UpdateTaskDto dto, Guid userId);

    Task<TaskDto> AssignMemberAsync(Guid projectId, int taskId, AssignTaskMemberDto dto, Guid userId);

    Task<TaskDto> UpdateStatusAsync(Guid projectId, int taskId, UpdateTaskStatusDto dto, Guid userId);
}