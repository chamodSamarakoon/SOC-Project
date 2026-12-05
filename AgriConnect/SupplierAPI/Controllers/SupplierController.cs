using AgriConnect.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplierAPI.Repositories.Interface;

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

        [HttpPost("GetSupplierDetails")]
        public IActionResult GetSupplierDetails([FromBody] SupplierDto loginDto)
        {
            var supplier = _SupplierRepository.GetSupplierDetails(loginDto.SupplierNIC.Trim(), loginDto.SupplierPassword);
            if (supplier == null)
            {
                return Unauthorized("Invalid NIC or Password.");
            }

            return Ok(supplier);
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
