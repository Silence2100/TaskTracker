namespace TaskTracker.Application.Common.Exceptions;

public sealed class AccessDeniedException : Exception
{
    public AccessDeniedException(Guid userId, string reason) : base($"Access denied for user '{userId}'. {reason}") { }

    public AccessDeniedException(Guid userId, Guid projectId, string reason) : base($"Access denied for user '{userId}' in project '{projectId}'. {reason}") { }
}