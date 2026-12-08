namespace AgriConnect.Dto
{
    public class AuditLogUpdateDto
    {
        public int LogID { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? TargetService { get; set; }
        public string? Remarks { get; set; }
    }
}
