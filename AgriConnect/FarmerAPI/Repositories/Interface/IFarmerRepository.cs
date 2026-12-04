using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace FarmerAPI.Repositories.Interface
{
    public interface IFarmerRepository
    {
        Farmer? GetFarmerDetails(string farmerNic, string plainPassword);
        string AddFarmer(FarmerDto farmers);
        string UpdateFarmer(FarmerUpdateDto farmers);
        
    }
}
