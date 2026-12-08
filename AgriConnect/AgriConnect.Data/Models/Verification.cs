using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.Data.Models
{
    [Table("Verification")]
    public class Verification
    {
        public int VerificationID { get; set; }
        public string? VerificationType { get; set; }
        public int VerificationTypeId { get; set; }
        public string? Status { get; set; }
    }
}