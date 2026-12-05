using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AgriConnect.Dto;
using OfficerAPI.Repositories.Interface;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficerController : ControllerBase
    {
        private readonly IOfficerRepository _OfficerRepository; 
        public OfficerController(IOfficerRepository OfficerRepository)
        {
            _OfficerRepository = OfficerRepository;
        }

        [HttpPost("GetOfficerDetails")]
        public IActionResult GetOfficerDetails([FromBody] OfficerDto loginDto)
        {
            var officer = _OfficerRepository.GetOfficerDetails(loginDto.OfficerNIC.Trim(), loginDto.OfficerPassword);
            if (officer == null)
            {
                return Unauthorized("Invalid NIC or Password.");
            }

            return Ok(officer);
        }

        [HttpPost("AddOfficer")]
        public IActionResult AddOfficer(OfficerDto officers)
        {
            var result = _OfficerRepository.AddOfficer(officers);
            return Ok(result);
        }

        [HttpPut("UpdateOfficer")]
        public IActionResult UpdateOfficer(OfficerUpdateDto officers)
        {
            var result = _OfficerRepository.UpdateOfficer(officers);
            return Ok(result);
        }
    }
}
