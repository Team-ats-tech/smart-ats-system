using Smart_ATS.DAL.Entities;


namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface IAuditLogRepository : IGenericRepository<AuditLog>
    {
        Task<IEnumerable<AuditLog>> SearchAsync(string? userId, string? action, DateTime? from, DateTime? to);

        // Convenience one-liner other layers call to append an entry without building the object by hand
        Task LogAsync(string? userId, string action, string entityType, string entityId, string? ipAddress, string? details);
    }
}
