namespace TaskTracker.Application.Common.Exceptions;

public sealed class ProjectMemberNotFoundException : Exception
{
    public ProjectMemberNotFoundException(Guid projectId, Guid userId) : base($"User '{userId}' is not a member of project '{projectId}'.") { }
}