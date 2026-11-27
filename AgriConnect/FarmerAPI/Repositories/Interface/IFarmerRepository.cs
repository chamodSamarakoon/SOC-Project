using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace FarmerAPI.Repositories.Interface
{
    public interface IFarmerRepository
    {
        List<Farmer> GetFarmerDetails();
        string AddFarmer(FarmerDto farmers);
        string UpdateFarmer(FarmerUpdateDto farmers);
    }
}
