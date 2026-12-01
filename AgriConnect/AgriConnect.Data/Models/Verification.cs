namespace AgriConnect.Data.Models
{
    public class Verification
    {
        public int VerificationID { get; set; }
        public string? VerificationType { get; set; }
        public string? VerificationTypeId { get; set; }
        public string? ReviewedDateTime { get; set; }
        public string? Status { get; set; }
        public string? Recommendation { get; set; }
    }
}
