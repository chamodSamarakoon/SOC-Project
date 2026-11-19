using AgriConnect.Models;
using AgriConnect.Dto;

namespace AgriConnect.Repositories
{
    public interface IQuotationRepository
    {
        List<Quotation> GetQuotationDetails();
        string AddQuotation(QuotationDto quotations);
        string UpdateQuotation(QuotationUpdateDto quotations);
    }
}
