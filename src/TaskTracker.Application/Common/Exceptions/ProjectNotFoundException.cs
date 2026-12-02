namespace TaskTracker.Application.Common.Exceptions;

public sealed class ProjectNotFoundException : Exception
{
    public ProjectNotFoundException(Guid projectId) : base($"Project with ID '{projectId}' was not found.") { }
}