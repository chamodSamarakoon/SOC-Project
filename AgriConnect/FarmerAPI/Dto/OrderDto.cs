using System;

namespace AgriConnect.Dto
{
    public class OrderDto
    {
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string? Location { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? OrderStatus { get; set; }
        public int QuotationID { get; set; }
    }
}