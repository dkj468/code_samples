using dm_api.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace dm_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubPriorityController : ControllerBase
    {
        // GET: api/<ValuesController>

        private List<SubPriority> CreateSubPriority()
        {
            return new List<SubPriority>() {
                new SubPriority() { Id = 1, Label = "1", PriorityId = 1 },
                new SubPriority() { Id = 2, Label = "2" , PriorityId = 1},
                new SubPriority() { Id = 3, Label = "3" , PriorityId = 2},
                new SubPriority() { Id = 4, Label = "4" , PriorityId = 2},
                new SubPriority() { Id = 5, Label = "5" , PriorityId = 3},
                new SubPriority() { Id = 6, Label = "6" , PriorityId = 3}
            };
        }

        [HttpGet]
        public IActionResult GetAllSubPriority()
        {
            
            return Ok(CreateSubPriority());
        }

        
        [HttpGet("{priorityId}")]
        public IActionResult GetSubPriorityByPriority(int priorityId)
        {
            var subPriorities = CreateSubPriority().FindAll(thisElement => thisElement.PriorityId == priorityId);
            return Ok(subPriorities);
        }
    }
}
