using System.Numerics;

namespace AgriConnect.Dto
{
    public class OrderDto
    {
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public Decimal? Price { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? OrderStatus { get; set; }
        public DateTime? OrderDateTime { get; set; }
    }
}
