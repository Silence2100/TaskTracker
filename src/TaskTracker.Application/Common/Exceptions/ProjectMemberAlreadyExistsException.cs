namespace TaskTracker.Application.Common.Exceptions;

public sealed class ProjectMemberAlreadyExistsException : Exception
{
    public ProjectMemberAlreadyExistsException(Guid projectId, Guid userId) : base($"User '{userId}' is already a member of project '{projectId}'.") { }
}