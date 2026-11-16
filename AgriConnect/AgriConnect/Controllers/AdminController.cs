using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AgriConnect.Repositories;
using AgriConnect.Dto;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _adminRepository;

        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        [HttpGet("GetAdminDetails")]
        public IActionResult GetAdminDetails()
        {
            var admins = _adminRepository.GetAdminDetails();
            return Ok(admins);
        }

        [HttpPost("AddAdmin")]
        public IActionResult AddAdmin([FromBody] AdminDto admins)
        {
            var result = _adminRepository.AddAdmin(admins);
            return Ok(result);
        }

        [HttpPut("UpdateAdmin")]
        public IActionResult UpdateAdmin([FromBody] AdminUpdateDto admins)
        {
            var result = _adminRepository.UpdateAdmin(admins);
            return Ok(result);
        }

    }
}
