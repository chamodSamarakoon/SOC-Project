using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AdminAPI.Repositories.Interface
{
    public interface IAdminRepository
    {
        Admin? GetAdminDetails(string adminNIC, string adminPassword);
        string AddAdmin(AdminDto admins);
        string UpdateAdmin(AdminUpdateDto admins);
    }
}
