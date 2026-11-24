using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace AgriConnect.Repositories
{
    public interface IOrderRepository
    {
        List<Order> GetOrderDetails();
        public string AddOrder(OrderDto orders);
        public string UpdateOrder(OrderUpdateDto orders);
    }
}
