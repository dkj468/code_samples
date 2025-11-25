using Application.Followers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {

    public class Follow : BaseApiController {

        [HttpPost("{username}")]
        public async Task<IActionResult> ToggleFollowing(string username) {
            return HandleResult(await mediator.Send(new FollowerToggle.Command() { TargetUser = username}));
        }

        [HttpGet("{username}")]
        public async Task<IActionResult> GetFollowingsDetails (string username, string predicate) {
            return HandleResult(await mediator.Send(new List.Query() { Username = username, Predicate = predicate}));
        }
    }
}