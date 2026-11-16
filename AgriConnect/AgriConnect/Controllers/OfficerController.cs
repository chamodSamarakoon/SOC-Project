using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AgriConnect.Repositories;
using AgriConnect.Dto;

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

        [HttpGet("GetOfficerDetails")]
        public IActionResult GetOfficerDetails()
        {
            var officerDetails = _OfficerRepository.GetOfficerDetails();
            return Ok(officerDetails);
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
