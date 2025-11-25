using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistent;

using Application.Activities;
using Application.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace API.Controllers
{
    public class ActivityController : BaseApiController
    {

        [HttpGet]
        public async Task<IActionResult> GetAllActivities()
        {
            return HandleResult(await Mediator.Send(new ListActivity.Query()));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetActivityById(Guid id){
            return HandleResult(await Mediator.Send(new ListDetail.Query{Id = id}));
        }

        [HttpPost]
        public async Task<IActionResult> CreateActivity(Activity activity){
            return HandleResult (await Mediator.Send(new CreateActivity.Command{Activity = activity}));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateActivity(Guid id, Activity activity){
            activity.Id = id;
            return HandleResult(await Mediator.Send(new UpdateActivity.Command{Activity = activity}));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActivity(Guid id){
            return HandleResult(await Mediator.Send(new DeleteActivity.Command{Id = id}));
        }

        [HttpPost("{id}/attend")]
        public async Task<IActionResult> UpdateAttendance(Guid id)
        {
            return HandleResult(await Mediator.Send(new UpdateAttendance.Command{Id = id}));
        }

    }
}