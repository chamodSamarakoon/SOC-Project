using System.Numerics;

namespace AgriConnect.Dto
{
    public class QuotationDto
    {
        public int RequestID { get; set; }
        public string? SupplierNIC { get; set; }
        public int QuotationID { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public Decimal? Price { get; set; } 
        public DateTime? DeliveryDate { get; set; }
        public string? QuotationStatus { get; set; }
    }
}
