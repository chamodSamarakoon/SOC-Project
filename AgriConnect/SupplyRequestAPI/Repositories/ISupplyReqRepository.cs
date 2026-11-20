using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AgriConnect.Repositories
{
    public interface ISupplyReqRepository
    {
        List<SupplyReq> GetSupplyReqDetails();
        string AddSupplyReq(SupplyReqDto supplyRequest);
        string UpdateSupplyReq(SupplyReqUpdateDto supplyRequest);
    }
}
