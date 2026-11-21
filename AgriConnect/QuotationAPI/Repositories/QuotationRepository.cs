using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;

namespace AgriConnect.Repositories
{
    public class QuotationRepository
    {
        private readonly AgriConnectDBContext _context;

        public QuotationRepository(AgriConnectDBContext context)
        {
            _context = context;
        }

        public List<Quotation> GetQuotationDetails()
        {
            return _context.QuotationDetails.ToList();
        }

        public bool AddQuotation(QuotationDto quotation)
        {
            var newQuotation = new Quotation
            {
                QuotationID = quotation.QuotationID,
                ItemName = quotation.ItemName,
                Quantity= quotation.Quantity,
                Price = quotation.Price,
                DeliveryDate = quotation.DeliveryDate,
                QuotationStatus = quotation.QuotationStatus
            };
            _context.QuotationDetails.Add(newQuotation);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateQuotation(QuotationUpdateDto quotation)
        {
            var Quotation = _context.QuotationDetails.FirstOrDefault(q => q.QuotationID == quotation.QuotationID);
            if (Quotation == null)
            {
                return false;
            }

            Quotation.QuotationStatus = quotation.QuotationStatus;

            _context.SaveChanges();
            return true;
        }
    }
}
