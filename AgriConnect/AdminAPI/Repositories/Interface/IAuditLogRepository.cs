using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AdminAPI.Repositories.Interface
{
    public interface IAuditLogRepository
    {
        List<AuditLogDto> GetAuditLogs();
        string AddAuditLog(AuditLogDto auditLog);
        string UpdateAuditLog(AuditLogUpdateDto auditLog);
    }
}
