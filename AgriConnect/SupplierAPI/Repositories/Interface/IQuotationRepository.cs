using AgriConnect.Dto;
using AgriConnect.Data.Models;
using SupplierAPI.Dto;

namespace SupplierAPI.Repositories.Interface
{
    public interface IQuotationRepository
    {
        List<Quotation> GetQuotationDetails();
        string AddQuotation(QuotationDto quotations);
        string UpdateQuotation(QuotationUpdateDto quotations);
    }
}
