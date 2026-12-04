using AgriConnect.Dto;
using FarmerAPI.Repositories.Interface;
using FarmerAPI.Repositories.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerController : ControllerBase
    {
        private readonly IFarmerRepository _FarmerRepository;

        public FarmerController(IFarmerRepository FarmerRepository)
        {
            _FarmerRepository = FarmerRepository;
        }

        [HttpPost("GetFarmerDetails")]
        public IActionResult GetFarmerDetails([FromBody] FarmerDto loginDto)
        {
            var farmer = _FarmerRepository.GetFarmerDetails(loginDto.FarmerNIC.Trim(), loginDto.FarmerPassword);
            if (farmer == null)
            {
                return Unauthorized("Invalid NIC or Password.");
            }

            return Ok(farmer);
        }

        [HttpPost("AddFarmer")]
        public IActionResult AddFarmer([FromBody] FarmerDto farmers)
        {
            var result = _FarmerRepository.AddFarmer(farmers);
            return Ok(result);
        }

        [HttpPut("UpdateFarmer")]
        public IActionResult UpdateFarmer([FromBody] FarmerUpdateDto farmers)
        {
            var result = _FarmerRepository.UpdateFarmer(farmers);
            return Ok(result);
        }
    }
}
