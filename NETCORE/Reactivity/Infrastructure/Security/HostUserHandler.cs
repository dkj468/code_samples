using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Infrastructire.Security {

    public class HostUserRequirement : IAuthorizationRequirement {


    }

    public class HostUserRequirementHandler : AuthorizationHandler<HostUserRequirement>
    {
        private readonly DataContext _dbContext;
        private readonly IHttpContextAccessor _contextAccessor;
        public HostUserRequirementHandler(DataContext dbContext, IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
            _dbContext = dbContext;
            
        }
        protected override  Task HandleRequirementAsync(AuthorizationHandlerContext context, HostUserRequirement requirement)
        {
            // get user from request
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userId == null) return Task.CompletedTask;


            // get the activityID from URL parameter
            var activityId = Guid.Parse(_contextAccessor.HttpContext.Request.RouteValues
                                        .SingleOrDefault(x => x.Key == "id").Value.ToString());
            // get attendee object
            var attendance = _dbContext.ActivityAteendees             
                                        .AsNoTracking()
                                        .SingleOrDefaultAsync(x=> x.ActivityId == activityId && x.AppUserId == userId)
                                        .Result;
            if (attendance == null) return Task.CompletedTask;

            if (attendance.IsHost) context.Succeed(requirement);

            return Task.CompletedTask;
            
            
        }
    }
}