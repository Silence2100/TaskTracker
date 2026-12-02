namespace TaskTracker.Application.Common.Exceptions;

public sealed class LastProjectOwnerException : Exception
{
    public LastProjectOwnerException(Guid projectId, Guid userId) : base($"Cannot remove or demote user '{userId}' because they are the last owner of project '{projectId}'.") { }
}