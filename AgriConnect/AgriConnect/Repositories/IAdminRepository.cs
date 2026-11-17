using AgriConnect.Dto;

namespace AgriConnect.Repositories
{
    public interface IAdminRepository
    {
        List<AdminDto> GetAdminDetails();
        String AddAdmin(AdminDto admins);
        String UpdateAdmin(AdminUpdateDto admins);
    }
}
