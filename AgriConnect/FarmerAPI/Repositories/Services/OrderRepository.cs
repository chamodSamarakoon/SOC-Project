using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using FarmerAPI.Repositories.Interface;

namespace FarmerAPI.Repositories.Services
{
    public class OrderRepository : IOrderRepository
    {
        public readonly AgriConnectDBContext _context;

        public OrderRepository(AgriConnectDBContext context)
        {
            _context = context;
        }

        public List<Order> GetOrderDetails()
        {
            return _context.Orders.ToList();
        }

        public string AddOrder(OrderDto order)
        {
            var Order = new Order
            {
                ItemName = order.ItemName,
                Quantity = order.Quantity,
                Price = order.Price,
                Location = order.Location,
                DeliveryDate = order.DeliveryDate,
                OrderStatus = order.OrderStatus,
                QuotationID = order.QuotationID
            };
            _context.Orders.Add(Order);
            _context.SaveChanges();
            return "Order added successfully.";
        }

        // In OrderRepository.cs (FarmerAPI.Repositories.Services)
        public string UpdateOrder(OrderUpdateDto order)
        {
            var existingOrder = _context.Orders.FirstOrDefault(o => o.OrderID == order.OrderID);
            if (existingOrder == null)
            {
                return "Order not found.";
            }

            if (order.DeliveryDate.HasValue && order.DeliveryDate.Value != default)
            {
                existingOrder.DeliveryDate = order.DeliveryDate.Value;
            }

            if (!string.IsNullOrWhiteSpace(order.OrderStatus))
            {
                existingOrder.OrderStatus = order.OrderStatus;
            }

            _context.SaveChanges();
            return "Order updated successfully.";
        }
    }
}
