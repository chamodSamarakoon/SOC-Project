using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Data.Models
{
    public class AuditLog
    {
        [Key]
        public int LogID { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? TargetService { get; set; }
        public string? Remarks { get; set; }
    }
}
