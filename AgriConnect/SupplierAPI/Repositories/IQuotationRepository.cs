using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace AgriConnect.Repositories
{
    public interface IQuotationRepository
    {
        List<Quotation> GetQuotationDetails();
        string AddQuotation(QuotationDto quotations);
        string UpdateQuotation(QuotationUpdateDto quotations);
    }
}
