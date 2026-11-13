using AgriConnect.Dto;
using AgriConnect.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierRepository _SupplierRepository;
        public SupplierController(ISupplierRepository SupplierRepository)
        {
            _SupplierRepository = SupplierRepository;
        }

        [HttpGet("GetSupplierDetails")]
        public IActionResult GetSupplierDetails()
        {
            var supplierDetails = _SupplierRepository.GetSupplierDetails();
            return Ok(supplierDetails);
        }

        [HttpPost("AddSupplier")]
        public IActionResult AddSupplier([FromBody] SupplierDto suppliers)
        {
            var result = _SupplierRepository.AddSupplier(suppliers);
            return Ok(result);
        }

        [HttpPut("UpdateSupplier")]
        public IActionResult UpdateSupplier([FromBody] SupplierUpdateDto suppliers)
        {
            var result = _SupplierRepository.UpdateSupplier(suppliers);
            return Ok(result);
        }
    }
}
