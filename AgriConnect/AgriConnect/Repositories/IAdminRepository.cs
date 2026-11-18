using AgriConnect.Dto;
using AgriConnect.Models;

namespace AgriConnect.Repositories
{
    public interface IAdminRepository
    {
        List<Admin> GetAdminDetails();
        string AddAdmin(AdminDto admins);
        string UpdateAdmin(AdminUpdateDto admins);
    }
}
