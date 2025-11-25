using API.DTOs;
using Application.Activities;
using Application.Comments;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {

    public class CommentsControllerrrrrr : BaseApiController {


        [HttpPost]
        public async Task<IActionResult> Create (CreateActivityDto createActivityDto) {
            return HandleResult(await mediator.Send
                (new CreateComment.Command() { ActivityId = createActivityDto.ActivityId, Body = createActivityDto.Body}));
        }

        [HttpGet("{ActivityId}")]
        public async Task<IActionResult> GetAllComments (Guid ActivityId) {
            return HandleResult(await mediator.Send(new ListComments.Query { ActivityId = ActivityId}));
        }
    }

}