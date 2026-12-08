using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using SupplierAPI.Repositories.Interface;

namespace SupplierAPI.Repositories.Services
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly AgriConnectDBContext _context;

        public QuotationRepository(AgriConnectDBContext context)
        {
            _context = context;
        }

        public List<Quotation> GetQuotationDetails()
        {
            return _context.Quotation.ToList();
        }

        public string AddQuotation(QuotationDto quotation)
        {
            var newQuotation = new Quotation
            {
                RequestID = quotation.RequestID,
                SupplierNIC = quotation.SupplierNIC,
                ItemName = quotation.ItemName,
                Quantity = quotation.Quantity,
                Price = quotation.Price,
                DeliveryDate = quotation.DeliveryDate,
                QuotationStatus = quotation.QuotationStatus
            };
            _context.Quotation.Add(newQuotation);
            _context.SaveChanges();
            return "Quotation added successfully";
        }

        public string UpdateQuotation(QuotationUpdateDto quotation)
        {
            var Quotation = _context.Quotation.FirstOrDefault(q => q.QuotationID == quotation.QuotationID);
            if (Quotation == null)
            {
                return "Quotation not found";

            }

            Quotation.QuotationStatus = quotation.QuotationStatus;

            _context.SaveChanges();
            return "Quotation updated successfully";
        }
    }
}
