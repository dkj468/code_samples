using API.DTOs;
using Application.Profiles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {

    public class ProfileController : BaseApiController {

        [HttpGet("{username}")]
        public async Task<IActionResult> GetProfile(string username){
            return HandleResult(await mediator.Send(new UserProfileDetail.Query() {Username = username} ));
        }

       [HttpPut]
        public async Task<IActionResult> Edit(EditProfile.Command command)
        {
            return HandleResult(await mediator.Send(command));
        }

    }
}