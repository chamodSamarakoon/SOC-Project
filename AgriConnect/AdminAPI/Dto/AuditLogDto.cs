namespace AgriConnect.Dto
{
    public class AuditLogDto
    {
        public DateTime? TimeStamp { get; set; }
        public string? TargetService { get; set; }
        public string? Remarks { get; set; }
    }
}
