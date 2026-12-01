using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Data.Models
{
    public class SupplyReq
    {
        [Key]
        public int RequestID { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public string? Location { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RequestStatus { get; set; }
    }
}
