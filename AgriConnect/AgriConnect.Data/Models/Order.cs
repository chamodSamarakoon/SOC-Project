using System;

namespace AgriConnect.Data.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string? Location { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? OrderStatus { get; set; }
        public int QuotationID { get; set; }
    }
}