using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace AgriConnect.Repositories
{
    public interface IFarmerRepository
    {
        List<Farmer> GetFarmerDetails();
        string AddFarmer(FarmerDto farmers);
        string UpdateFarmer(FarmerUpdateDto farmers);
    }
}
