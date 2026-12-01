using AdminAPI.Repositories.Interface;
using AgriConnect.Data;
using AgriConnect.Data.Models;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;

namespace AdminAPI.Repositories.Service
{
    public class AuditLogRepository
    {
        private readonly AgriConnectDBContext _context;

        public AuditLogRepository(AgriConnectDBContext context)
        {
            _context = context;
        }

        public List<AuditLog> GetAuditLogs()
        {
            return _context.AuditLogs.ToList();
        }

        public string AddAuditLog(AuditLogDto auditLogDto)
        {
            var auditLog = new AuditLog
            {
                TimeStamp = auditLogDto.TimeStamp,
                TargetService = auditLogDto.TargetService,
                Remark = auditLogDto.Remark
            };
            _context.AuditLogs.Add(auditLog);
            _context.SaveChanges();
            return "Audit log added successfully.";
        }
        
        public string UpdateAuditLog(AuditLogUpdateDto auditLogDto)
        {
            var auditLog = _context.AuditLogs.FirstOrDefault(a => a.LogID == auditLogDto.LogID);
            if (auditLog == null)
            {
                return "Audit log not found.";
            }

            auditLog.TimeStamp = auditLogDto.TimeStamp;
            auditLog.TargetService = auditLogDto.TargetService;
            auditLog.Remark = auditLogDto.Remark;

            _context.SaveChanges();
            return "Audit log updated successfully.";
        }
    }
}
