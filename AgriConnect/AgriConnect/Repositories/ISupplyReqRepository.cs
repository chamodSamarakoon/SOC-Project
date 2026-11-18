using AgriConnect.Dto;
using AgriConnect.Models;

namespace AgriConnect.Repositories
{
    public interface ISupplyReqRepository
    {
        List<SupplyReq> GetSupplyReqDetails();
        string AddSupplyReq(SupplyReqDto supplyRequest);
        string UpdateSupplyReq(SupplyReqUpdateDto supplyRequest);
    }
}
