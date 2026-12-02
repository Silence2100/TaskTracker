using TaskTracker.Application.DTOs.Projects;

namespace TaskTracker.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();

    Task<ProjectDto> GetByIdAsync(Guid id);

    Task<ProjectDto> CreateAsync(CreateProjectDto dto, Guid userId);

    Task DeleteAsync(Guid projectId, Guid userId);

    Task<List<ProjectMemberDto>> GetMembers(Guid userId, Guid projectId);

    Task<ProjectMemberDto> AddMemberAsync(Guid projectId, Guid userId, Guid currentUserId);

    Task RemoveMemberAsync(Guid projectId, Guid userId, Guid currentUserId);

    Task<ProjectMemberDto> UpdateMemberRoleAsync(Guid projectId, UpdateProjectMemberRoleDto dto, Guid currentUserId);
}