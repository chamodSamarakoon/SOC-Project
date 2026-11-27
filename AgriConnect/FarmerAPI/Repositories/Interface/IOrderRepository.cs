using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace FarmerAPI.Repositories.Interface
{
    public interface IOrderRepository
    {
        List<Order> GetOrderDetails();
        public string AddOrder(OrderDto orders);
        public string UpdateOrder(OrderUpdateDto orders);
    }
}
