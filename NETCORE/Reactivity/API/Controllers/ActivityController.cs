using Application.Activities;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    public class ActivitiesController  : BaseApiController
    {
    
        [HttpGet]
        public async Task<IActionResult> GetAllActivities(){
            return HandleResult(await mediator.Send(new List.Query()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetActivityById(Guid id){
            return HandleResult (await mediator.Send(new Detail.Query{ id = id}));
        }    

        [HttpPost]
        public async Task<IActionResult> CreateActivity (Activity activity){
            return HandleResult (await mediator.Send(new Create.Command { activity = activity}));
        }   

        [Authorize(Policy =  "IsActivityHost")]
        [HttpPut("{id}")]
        public async Task<IActionResult> EditActivity (Guid id, Activity activity) {
            activity.Id = id;
            return HandleResult(await mediator.Send(new Edit.Command() { activity = activity}));
        }

        [Authorize(Policy = "IsActivityHost")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActivity(Guid id) {
            return HandleResult(await mediator.Send(new Delete.Command() { Id = id}));
        }

        [HttpPost("{id}/updateattendacne")]
        public async Task<IActionResult> UpdateAttendance (Guid id){
            return HandleResult(await mediator.Send(new UpdateAttendance.Command() { Id = id}));
        }
    }
}