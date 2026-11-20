using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AgriConnect.Repositories
{
    public interface IAdminRepository
    {
        List<Admin> GetAdminDetails();
        string AddAdmin(AdminDto admins);
        string UpdateAdmin(AdminUpdateDto admins);
    }
}
