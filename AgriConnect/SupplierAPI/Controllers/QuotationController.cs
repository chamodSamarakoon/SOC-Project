using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplierAPI.Repositories.Interface;
using SupplierAPI.Dto;
using AgriConnect.Dto;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotationController : ControllerBase
    {
        private readonly IQuotationRepository _quotationRepository;
        public QuotationController(IQuotationRepository quotationRepository)
        {
            _quotationRepository = quotationRepository;
        }

        [HttpGet("GetQuotationDetails")]
        public IActionResult GetQuotationDetails()
        {
            var quotationDetails = _quotationRepository.GetQuotationDetails();
            return Ok(quotationDetails);
        }

        [HttpPost("AddQuotation")]
        public IActionResult AddQuotation([FromBody] QuotationDto quotations)
        {
            var result = _quotationRepository.AddQuotation(quotations);
            return Ok(result);
        }

        [HttpPut("UpdateQuotation")]
        public IActionResult UpdateQuotation([FromBody] QuotationUpdateDto quotations)
        {
            var result = _quotationRepository.UpdateQuotation(quotations);
            return Ok(result);
        }
    }
}
