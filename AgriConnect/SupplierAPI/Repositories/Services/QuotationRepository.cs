using System.Collections.Generic;
using System.Linq;
using AgriConnect.Data;
using AgriConnect.Data.Models;
using AgriConnect.Dto;
using SupplierAPI.Dto;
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
                SupplierNIC = quotation.SupplierNIC ?? string.Empty,
                ItemName = quotation.ItemName ?? string.Empty,
                Quantity = quotation.Quantity ?? 0,
                Price = quotation.Price,
                Location = quotation.Location ?? string.Empty,
                DeliveryDate = quotation.DeliveryDate,
                QuotationStatus = string.IsNullOrWhiteSpace(quotation.QuotationStatus) ? "Pending" : quotation.QuotationStatus
            };

            _context.Quotation.Add(newQuotation);
            _context.SaveChanges();
            return "Quotation added successfully";
        }

        public string UpdateQuotation(QuotationUpdateDto quotation)
        {
            var existingQuotation = _context.Quotation.FirstOrDefault(q => q.QuotationID == quotation.QuotationID);
            if (existingQuotation == null)
            {
                return "Quotation not found";
            }

            existingQuotation.QuotationStatus = quotation.QuotationStatus;

            _context.SaveChanges();
            return "Quotation updated successfully";
        }
    }
}