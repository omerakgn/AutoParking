namespace AutoParking.Core.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(string userId, string action, string collection, string docId, object? oldValue, object? newValue);
    }
}