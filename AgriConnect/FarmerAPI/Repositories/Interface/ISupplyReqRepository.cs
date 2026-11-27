using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace FarmerAPI.Repositories.Interface
{
    public interface ISupplyReqRepository
    {
        List<SupplyReq> GetSupplyReqDetails();
        string AddSupplyReq(SupplyReqDto supplyRequest);
        string UpdateSupplyReq(SupplyReqUpdateDto supplyRequest);
    }
}
