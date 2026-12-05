using AdminAPI.Repositories.Interface;
using AdminAPI.Repositories.Service;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("GetAdminDetails")]
        public IActionResult GetAdminDetails([FromBody] AdminDto loginDto)
        {
            var admin = _adminRepository.GetAdminDetails(loginDto.AdminNIC.Trim(), loginDto.AdminPassword);
            if (admin == null)
            {
                return Unauthorized("Invalid NIC or Password.");
            }

            return Ok(admin);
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
