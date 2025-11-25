using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OptionsPatternDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase {
        private readonly IConfiguration _config;
        public FileController(IConfiguration config){
            _config = config;
        }
        [HttpGet("config/iconfiguration")]
        public IActionResult GetFileConfigUsingIConfiguration(){
            var fileSize = _config.GetValue<string>("file:maxSize");
            var fileType = _config.GetValue<string>("file:fileType");
            var canModify = _config.GetValue<Boolean>("file:canModify");

            return Ok(new { fileSize = fileSize, fileType = fileType, canModify = canModify });
        }
    }
}
