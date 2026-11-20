using System.Numerics;

namespace AgriConnect.Dto
{
    public class QuotationDto
    {
        public int QuotationID { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public Decimal32? Price { get; set; } 
        public DateTime? DeliveryDate { get; set; }
        public string? QuotationStatus { get; set; }
    }
}
