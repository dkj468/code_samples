using ComputedProperty.Data;
using ComputedProperty.Models;
using Microsoft.AspNetCore.Mvc;

namespace ComputedProperty.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonRepository _personRepository;

        public PersonController(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPersons() 
        { 
            var persons = await _personRepository.GetAllPersons();
            return Ok (persons);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPerson(int Id)
        {
            var person = await _personRepository.GetPersons(Id);
            return Ok(person);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson(Person person)
        {
            await _personRepository.AddPerson(person);
            return Ok();
        }
    }
}
