using Microsoft.AspNetCore.Mvc;
using MiniMedicalSuppliesAPI.Services;

namespace MiniMedicalSuppliesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliesController : ControllerBase
    {
        private readonly MedicalSupplyService _service;

        public SuppliesController(MedicalSupplyService service)
        {
            _service = service;
        }

        // GET: /api/supplies
        [HttpGet]
        public IActionResult GetAllSupplies()
        {
            return Ok(_service.GetAll());
        }

        // GET: /api/supplies/stats
        [HttpGet("stats")]
        public IActionResult GetSuppliesStats()
        {
            return Ok(_service.GetStats());
        }
    }
}