using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;

namespace AgriConnect.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public readonly AgriConnectDBContext _context;
    }
}
