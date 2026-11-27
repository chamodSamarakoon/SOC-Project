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
                OrderID = order.OrderID,
                ItemName = order.ItemName,
                Quantity = order.Quantity,
                Price = order.Price,
                DeliveryDate = order.DeliveryDate,
                OrderStatus = order.OrderStatus,
                OrderDateTime = order.OrderDateTime
            };
            _context.Orders.Add(Order);
            _context.SaveChanges();
            return "Order added successfully.";
        }

        public string UpdateOrder(OrderUpdateDto order)
        {
            var existingOrder = _context.Orders.Find(order.OrderID);
            if (existingOrder != null)
            {
                existingOrder.OrderStatus = order.OrderStatus;
                _context.SaveChanges();
                return "Order updated successfully.";
            }
            return "Order not found.";
        }
    }
}
