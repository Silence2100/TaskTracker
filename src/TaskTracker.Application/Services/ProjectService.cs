using TaskTracker.Application.Common.Exceptions;
using TaskTracker.Application.DTOs.Projects;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Mappings;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;

    public ProjectService(IProjectRepository projectRepository, IUserRepository userRepository)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
    }

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        var projects = await _projectRepository.GetAllAsync();

        return projects
            .Select(project => project.ToDto())
            .ToList();
    }

    public async Task<ProjectDto> GetByIdAsync(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id) ?? throw new ProjectNotFoundException(id);

        return project.ToDto();
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Trim().Length > 200)
            throw new RequestValidationException("Project name must contain 1 to 200 characters.");

        var user = await _userRepository.GetByIdAsync(userId);

        if (user is null)
            throw new AccessDeniedException(userId, reason: "Current user was not found.");

        var project = new Project(dto.Name);

        project.AddMember(userId, ProjectRole.Owner);

        var created = await _projectRepository.CreateAsync(project);

        return created.ToDto();
    }

    public async Task DeleteAsync(Guid projectId, Guid userId)
    {
        await GetOwnedProjectAsync(projectId, userId);

        var deleted = await _projectRepository.DeleteAsync(projectId);

        if (!deleted)
            throw new ProjectNotFoundException(projectId);
    }

    public async Task<List<ProjectMemberDto>> GetMembers(Guid userId, Guid projectId)
    {
        var project = await GetOwnedProjectAsync(projectId, userId);

        var result = new List<ProjectMemberDto>();

        foreach (var member in project.Members)
            result.Add(await ToMemberDtoAsync(member));

        return result;
    }

    public async Task<ProjectMemberDto> AddMemberAsync(Guid projectId, Guid userId, Guid currentUserId)
    {
        if (userId == Guid.Empty)
            throw new RequestValidationException("User ID cannot be empty.");

        var project = await GetOwnedProjectAsync(projectId, currentUserId, forUpdate: true);

        var user = await _userRepository.GetByIdAsync(userId) ?? throw new UserNotFoundException(userId);

        var member = project.AddMember(userId, ProjectRole.Member) ?? throw new ProjectMemberAlreadyExistsException(projectId, userId);

        await _projectRepository.SaveChangesAsync();

        return await ToMemberDtoAsync(member);
    }

    public async Task RemoveMemberAsync(Guid projectId, Guid userId, Guid currentUserId)
    {
        if (userId == Guid.Empty)
            throw new RequestValidationException("User ID cannot be empty.");

        var project = await GetOwnedProjectAsync(projectId, currentUserId, forUpdate: true);

        if (project.FindMember(userId) is null)
            throw new ProjectMemberNotFoundException(projectId, userId);

        if (project.IsLastOwner(userId))
            throw new LastProjectOwnerException(projectId, userId);

        if (!project.RemoveMember(userId))
            throw new ProjectMemberNotFoundException(projectId, userId);

        await _projectRepository.SaveChangesAsync();
    }

    public async Task<ProjectMemberDto> UpdateMemberRoleAsync(Guid projectId, UpdateProjectMemberRoleDto dto, Guid currentUserId)
    {
        if (dto.UserId == Guid.Empty)
            throw new RequestValidationException("User ID cannot be empty.");

        if (!Enum.IsDefined(typeof(ProjectRole), dto.Role))
            throw new RequestValidationException("Invalid project member role.");

        var project = await GetOwnedProjectAsync(projectId, currentUserId, forUpdate: true);

        if (project.FindMember(dto.UserId) is null)
            throw new ProjectMemberNotFoundException(projectId, dto.UserId);

        if (project.IsLastOwner(dto.UserId) && dto.Role != ProjectRole.Owner)
            throw new LastProjectOwnerException(projectId, dto.UserId);

        var updatedMember = project.UpdateMemberRole(dto.UserId, dto.Role) ?? throw new LastProjectOwnerException(projectId, dto.UserId);

        await _projectRepository.SaveChangesAsync();

        return await ToMemberDtoAsync(updatedMember);
    }

    private async Task<Project> GetOwnedProjectAsync(Guid projectId, Guid currentUserId, bool forUpdate = false)
    {
        var project = (forUpdate
            ? await _projectRepository.GetForUpdateAsync(projectId)
            : await _projectRepository.GetByIdAsync(projectId))
            ?? throw new ProjectNotFoundException(projectId);

        var role = project.GetMemberRole(currentUserId);

        if (role != ProjectRole.Owner)
            throw new AccessDeniedException(currentUserId, projectId, reason: "Only the project owner can manage the project.");

        return project;
    }

    private async Task<ProjectMemberDto> ToMemberDtoAsync(ProjectMember member)
    {
        var user = await _userRepository.GetByIdAsync(member.UserId);

        return new ProjectMemberDto
        {
            UserId = member.UserId,
            UserName = user?.Name ?? string.Empty,
            UserEmail = user?.Email.Value ?? string.Empty,
            Role = member.Role
        };
    }
}