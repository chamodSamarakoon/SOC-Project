using AdminAPI.Repositories.Interface;
using AgriConnect.Data;
using AgriConnect.Data.Models;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;

namespace AdminAPI.Repositories.Service
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AgriConnectDBContext _context;
        private readonly IPasswordHasher<Admin> _passwordHasher = new PasswordHasher<Admin>();
        public AdminRepository(AgriConnectDBContext context)
        {
            _context = context;
        }
        public List<Admin> GetAdminDetails()
        {
            return _context.AdminDetails.ToList();
        }
        public string AddAdmin(AdminDto admins)
        {
            bool adminExists = _context.AdminDetails.Any(a => a.AdminID == admins.AdminID);
            if (adminExists)
            {
                return "AdminID already exists.";
            }
            var admin = new Admin
            {
                AdminID = admins.AdminID,
                AdminNIC = admins.AdminNIC,
                AdminName = admins.AdminName,
                AdminPhoneNo = admins.AdminPhoneNo,
            };
            admin.AdminPassword = _passwordHasher.HashPassword(admin, admins.AdminPassword);
            _context.AdminDetails.Add(admin);
            _context.SaveChanges();
            return "Admin added successfully.";
        }
        public string UpdateAdmin(AdminUpdateDto admins)
        {
            var admin = _context.AdminDetails.FirstOrDefault(a => a.AdminID == admins.AdminID);
            if (admin == null)
            {
                return "Admin not found.";
            }
            admin.AdminName = admins.AdminName;
            admin.AdminNIC = admins.AdminNIC;
            admin.AdminPhoneNo = admins.AdminPhoneNo;
            admin.AdminPassword = _passwordHasher.HashPassword(admin, admins.AdminPassword);
            _context.SaveChanges();
            return "Admin updated successfully.";
        }
    }
}
