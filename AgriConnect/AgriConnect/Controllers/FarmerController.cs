using AgriConnect.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AgriConnect.Dto;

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

        [HttpGet("GetFarmerDetails")]
        public IActionResult GetFarmerDetails()
        {
            var farmers = _FarmerRepository.GetFarmerDetails();
            return Ok(farmers);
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
