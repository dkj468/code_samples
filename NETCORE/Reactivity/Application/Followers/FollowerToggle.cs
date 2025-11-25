using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Followers {

    public class FollowerToggle {

        public class Command : IRequest<Result<Unit>> {
            public string TargetUser { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;
            private readonly IUserAccessor _userAccessor;
            public Handler(DataContext context, IUserAccessor userAccessor) {
                _userAccessor = userAccessor;
                _context = context;
            }
            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                // get the user from context
                var observer = await _context.Users
                    .FirstOrDefaultAsync(x => x.UserName == _userAccessor.GetUserName());
                
                var target = await _context.Users.FirstOrDefaultAsync(x => x.UserName == request.TargetUser);

                if(target == null) return null;

                // get the follower record for observer and target
                var following = await _context.UserFollowings.FindAsync(observer.Id,target.Id);
                // if record is found then observer is cancellIng the following with target 
                // ELSE observer is following the target

                if(following == null) {
                    var newFollowing = new UserFollowing {
                        Target = target,
                        Observer = observer
                    };
                    _context.UserFollowings.Add(newFollowing);
                } else {
                    _context.UserFollowings.Remove(following);
                }

                var success = await _context.SaveChangesAsync() > 0;
                if(success) return Result<Unit>.Sucess(Unit.Value);

                return Result<Unit>.Failure("Error while updating the following details");
            }
        }
    } 
}