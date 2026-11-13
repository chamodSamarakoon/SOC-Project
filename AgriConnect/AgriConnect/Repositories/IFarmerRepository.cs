using AgriConnect.Dto;
using AgriConnect.Models;

namespace AgriConnect.Repositories
{
    public interface IFarmerRepository
    {
        List<Farmer> GetFarmerDetails();
        string AddFarmer(FarmerDto farmers);
        string UpdateFarmer(FarmerUpdateDto farmers);
    }
}
