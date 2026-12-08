using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AdminAPI.Repositories.Interface
{
    public interface IAuditLogRepository
    {
        List<AuditLog> GetAuditLogs();
        string AddAuditLog(AuditLogDto auditLog);
        string UpdateAuditLog(AuditLogUpdateDto auditLog);
    }
}
