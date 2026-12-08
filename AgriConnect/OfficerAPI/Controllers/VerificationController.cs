using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficerAPI.Dto;
using OfficerAPI.Repositories.Interface;

namespace OfficerAPI.Controllers
{
    [Route("api/[controller]")]

    [ApiController]

    public class VerificationController : ControllerBase

    {
        private readonly IVerificationRepository _verificationRepository;
        public VerificationController(IVerificationRepository verificationRepository)
        {
            _verificationRepository = verificationRepository;
        }

        [HttpPost("GetVerificationDetails")]
        public IActionResult GetVerificationDetails()
        {
            var verificationDetails = _verificationRepository.GetVerificationDetails();
            return Ok(verificationDetails);
        }

        [HttpPost("AddVerification")]
        public IActionResult AddVerification(VerificationDto verification)
        {
            var result = _verificationRepository.AddVerification(verification);
            return Ok(result);
        }
    }
}