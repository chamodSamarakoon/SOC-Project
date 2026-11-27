using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AdminAPI.Repositories.Interface
{
    public interface IAdminRepository
    {
        List<Admin> GetAdminDetails();
        string AddAdmin(AdminDto admins);
        string UpdateAdmin(AdminUpdateDto admins);
    }
}
