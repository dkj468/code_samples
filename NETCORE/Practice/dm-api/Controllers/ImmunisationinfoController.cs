using dm_api.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace dm_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImmunisationinfoController : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet]
        public IActionResult GetAllPriority()
        {
            var priorities = new List<Priority>()
            {
                new Priority() { Id = 1, Label = "Anthrax", Stage = 1 },
                new Priority() { Id = 2, Label = "Anthrax", Stage = 2 },
                new Priority() { Id = 3, Label = "BCG", Stage = 0 },
                new Priority() { Id = 4, Label = "BCG", Stage = 0 },
                new Priority() { Id = 5, Label = "Cholera" , Stage= 1},
                new Priority() { Id = 6, Label = "Cholera" , Stage= 2},
            };
            return Ok(priorities);
        }
    }
}
