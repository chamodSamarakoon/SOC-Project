using System.Numerics;

namespace AgriConnect.Dto
{
    public class OrderUpdateDto
    {
        public int OrderID { get; set; }
        public string? ItemName { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? OrderStatus { get; set; }
    }
}
