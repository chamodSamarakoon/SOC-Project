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
        public IActionResult GetVerificationDetails()
        {
            var verificationDetails = _verificationRepository.GetVerificationDetails();
            return Ok(verificationDetails);
        }
        public IActionResult AddVerification(VerificationDto verification)
        {
            var result = _verificationRepository.AddVerification(verification);
            return Ok(result);
        }
        public IActionResult UpdateVerification(VerificationUpdateDto verification)
        {
            var result = _verificationRepository.UpdateVerification(verification);
            return Ok(result);
        }
    }
}
