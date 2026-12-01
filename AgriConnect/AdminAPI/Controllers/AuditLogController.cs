using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AdminAPI.Repositories.Interface;
using AgriConnect.Dto;

namespace AdminAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogController(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        [HttpGet("GetAuditLogs")]
        public IActionResult GetAuditLogs()
        {
            var auditLogs = _auditLogRepository.GetAuditLogs();
            return Ok(auditLogs);
        }

        [HttpPost("AddAuditLog")]
        public IActionResult AddAuditLog([FromBody] AuditLogDto auditLog)
        {
            var result = _auditLogRepository.AddAuditLog(auditLog);
            return Ok(result);
        }

        [HttpPut("UpdateAuditLog")]
        public IActionResult UpdateAuditLog([FromBody] AuditLogUpdateDto auditLog)
        {
            var result = _auditLogRepository.UpdateAuditLog(auditLog);
            return Ok(result);
        }
    }
}
