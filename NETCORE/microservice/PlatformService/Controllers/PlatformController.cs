using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlatformService.Data;
using PlatformService.Model;

namespace PlatformService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformRepo _repo;
        private readonly IMapper _mapper;

        public PlatformController (IPlatformRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlatforms ()
        {
            throw new Exception("Error Message"); 
            return Ok (await _repo.GetAllPlatforms ());
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetPlatformById (Guid Id)
        {
            var thisPlatform = await _repo.GetPlatformById (Id);
            if (thisPlatform == null)
            {
                return NotFound ();
            }
            return Ok (thisPlatform);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlatform (Platform thisPlatform)
        {
            var newPlatform = _mapper.Map<Platform>(thisPlatform);

            await _repo.CreatePlatform (newPlatform);
            return Created ("api/platform", newPlatform);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeletePlatform (Guid Id)
        {
            // get the platform based on ID
            var thisPlatform = await _repo.GetPlatformById (Id);
            if (thisPlatform == null)
            {
                return NotFound (new { message = "No platform found with id - " + Id });
            }
            await _repo.DeletePlatform (thisPlatform);
            return Ok ();
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> UpdatePlatformById (Guid Id, Platform platform)
        {
            var result = await _repo.UpdatePlatform (Id, platform);
            if (result == null)
            {
                return BadRequest (new { message = "No platform found with Id - " + Id });
            }
            return Ok (result);
        }

    }
}
