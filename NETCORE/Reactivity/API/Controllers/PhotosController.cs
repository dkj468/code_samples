using Application.Photos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {

    public class PhotosController: BaseApiController {

        [HttpPost]
        public async Task<IActionResult> AddPhoto (IFormFile file) {
            return HandleResult(await mediator.Send(new AddPhoto.Command() { File = file}));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoto (string Id) {
            return HandleResult(await mediator.Send(new DeletePhoto.Command() { publicId = Id}));
        }

        [HttpPost("{Id}/setmain")]
        public async Task<IActionResult> SetMain(string Id) {
            return HandleResult(await mediator.Send(new SetMainPhoto.Command () { Id = Id}));
        }
    }
}