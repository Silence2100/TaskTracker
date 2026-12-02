using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Extensions;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/tasks")]
public class ProjectsTasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public ProjectsTasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TaskDto>>> GetAll(Guid projectId)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        var tasks = await _taskService.GetByProjectAsync(projectId, userId.Value);

        return Ok(tasks);
    }

    [HttpGet("{taskId:int}")]
    public async Task<ActionResult<TaskDto>> GetById(Guid projectId, int taskId)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        var task = await _taskService.GetByIdAsync(projectId, taskId, userId.Value);

        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(Guid projectId, [FromBody] CreateTaskDto dto)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        var task = await _taskService.CreateAsync(projectId, dto, userId.Value);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                projectId,
                taskId = task.Id
            },
            task);
    }

    [HttpDelete("{taskId:int}")]
    public async Task<IActionResult> Delete(Guid projectId, int taskId)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        await _taskService.DeleteAsync(projectId, taskId, userId.Value);

        return NoContent();
    }

    [HttpPatch("{taskId:int}")]
    public async Task<ActionResult<TaskDto>> UpdateDetails(Guid projectId, int taskId, [FromBody] UpdateTaskDto dto)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        var task = await _taskService.UpdateDetailsAsync(projectId, taskId, dto, userId.Value);

        return Ok(task);
    }

    [HttpPatch("{taskId:int}/assigneMember")]
    public async Task<ActionResult<TaskDto>> AssignMember(Guid projectId, int taskId, [FromBody] AssignTaskMemberDto dto)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        var task = await _taskService.AssignMemberAsync(projectId, taskId, dto, userId.Value);

        return Ok(task);
    }

    [HttpPatch("{taskId:int}/status")]
    public async Task<ActionResult<TaskDto>> UpdateStatus(Guid projectId, int taskId, [FromBody] UpdateTaskStatusDto dto)
    {
        var userId = User.GetUserId();

        if (userId is null)
            return Unauthorized();

        var task = await _taskService.UpdateStatusAsync(projectId, taskId, dto, userId.Value);

        return Ok(task);
    }
}