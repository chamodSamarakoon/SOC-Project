using System.Numerics;

namespace AgriConnect.Data.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public Decimal32? Price { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? OrderStatus { get; set; }
        public DateTime? OrderDateTime { get; set; }
    }
}
