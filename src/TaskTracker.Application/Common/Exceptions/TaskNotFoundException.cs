namespace TaskTracker.Application.Common.Exceptions;

public sealed class TaskNotFoundException : Exception
{
    public TaskNotFoundException(Guid projectId, int taskId) : base($"Task with ID '{taskId}' was not found in project '{projectId}'.") { }
}