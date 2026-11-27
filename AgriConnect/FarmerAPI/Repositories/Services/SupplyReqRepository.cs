using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using FarmerAPI.Repositories.Interface;

namespace FarmerAPI.Repositories.Services
{
    public class SupplyReqRepository : ISupplyReqRepository
    {
        private readonly AgriConnectDBContext _context;

        public SupplyReqRepository(AgriConnectDBContext context)
        {
            _context = context;
        }

        public List<SupplyReq> GetSupplyReqDetails()
        {
            return _context.supplyRequest.ToList();
        }

        public string AddSupplyReq(SupplyReqDto supplyReq)
        {
            var SupplyRequest = new SupplyReq
            {
                RequestID = supplyReq.RequestID,
                ItemName = supplyReq.ItemName,
                Quantity = supplyReq.Quantity,
                Location = supplyReq.Location,
                DeliveryDate = supplyReq.DeliveryDate,
                RequestDate = supplyReq.RequestDate,
                RequestStatus = supplyReq.RequestStatus
            };

            _context.supplyRequest.Add(SupplyRequest);
            _context.SaveChanges();
            return "Supply request added successfully.";
        }

        public string UpdateSupplyReq(SupplyReqUpdateDto supplyReq)
        {
            var existingRequest = _context.supplyRequest.Find(supplyReq.RequestID);
            if (existingRequest != null)
            {
                existingRequest.RequestStatus = supplyReq.RequestStatus;
                _context.SaveChanges();
                return "Supply request updated successfully.";
            }
            return "Supply request not found.";
        }


    }
}
