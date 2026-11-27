using AgriConnect.Dto;
using AgriConnect.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using FarmerAPI.Repositories.Interface;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplyReqController : ControllerBase
    {
        private readonly ISupplyReqRepository _supplyReqRepository;

        public SupplyReqController(ISupplyReqRepository supplyReqRepository)
        {
            _supplyReqRepository = supplyReqRepository;
        }

        [HttpGet("GetSupplyReqDetails")]
        public IActionResult GetSupplyReqDetails()
        {
            var supplyReqDetails = _supplyReqRepository.GetSupplyReqDetails();
            return Ok(supplyReqDetails);
        }

        [HttpPost("AddSupplyReq")]
        public IActionResult AddSupplyReq([FromBody] SupplyReqDto supplyReq)
        {
            var result = _supplyReqRepository.AddSupplyReq(supplyReq);
            return Ok(result);
        }

        [HttpPut("UpdateSupplyReq")]
        public IActionResult UpdateSupplyReq([FromBody] SupplyReqUpdateDto supplyReq)
        {
            var result = _supplyReqRepository.UpdateSupplyReq(supplyReq);
            return Ok(supplyReq);
        }
    }
}
