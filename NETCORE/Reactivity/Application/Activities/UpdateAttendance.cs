using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Activities
{

    // - COMMAND type 
    // - 
    public class UpdateAttendance {


        public class Command: IRequest<Result<Unit>> {
            public Guid Id;
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly IUserAccessor _userAccessor;
            private readonly DataContext _context;
            private readonly IMapper _mapper;
            public Handler(DataContext context, IUserAccessor userAccessor, IMapper mapper)
            {
                 _mapper = mapper;
                _context = context;
                _userAccessor = userAccessor;
                
            }
            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                var activity = await _context.Activities
                                        .Include(x => x.Attendee)
                                        .ThenInclude(u => u.AppUser)
                                        .FirstOrDefaultAsync(x => x.Id == request.Id);
                // 404 if no activity found in db
                if(activity == null) return null;

                // find the request user 
                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == _userAccessor.GetUserName());

                // get the host user name
                var hostUserName = activity.Attendee.FirstOrDefault(x => x.IsHost).AppUser.UserName;

                // get the attendance for the request activity and user
                var attendance = await _context.ActivityAteendees
                    .FirstOrDefaultAsync(x => x.ActivityId == request.Id && x.AppUserId == user.Id);
                
                // if user is host user name then toggle the activity's cancell status
                if(attendance != null && attendance.AppUser.UserName == hostUserName) {
                    activity.IsCancelled = !activity.IsCancelled; 
                }

                // if user is NOT a host user name then remove the attendance
                if(attendance != null && attendance.AppUser.UserName != hostUserName){
                    activity.Attendee.Remove(attendance);
                }

                // no record found in attendacne, create a new entry
                if(attendance == null) {

                    var newAttendance = new ActivityAteendee {
                        Activity = activity,
                        AppUser = user,
                        IsHost = false
                    };
                    activity.Attendee.Add(newAttendance);
                }

                var result = await _context.SaveChangesAsync() > 0;

                return result 
                    ? Result<Unit>.Sucess(Unit.Value) 
                    : Result<Unit>.Failure("Failed to update the attendance");

                
            }
        }
    }
}