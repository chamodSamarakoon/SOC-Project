using System;

namespace SupplierAPI.Dto
{
    public class QuotationDto
    {
        public int QuotationID { get; set; }
        public int RequestID { get; set; }
        public string? SupplierNIC { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Location { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string? QuotationStatus { get; set; }
    }
}