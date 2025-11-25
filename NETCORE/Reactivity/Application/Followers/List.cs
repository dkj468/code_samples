using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using Application.Profiles;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

// Returns the list of followers / following for provided username
// Predicate ==> Follower / Following
// See the Domain entity UserFollowing to understand how 
// relationship is mapped for Follower / Following
// Observer -> User who is following
// Target -> User is who is being followed by Observer
namespace Application.Followers {

    public class List {
        public class Query : IRequest<Result<List<UserProfile>>> {
            public string Username;
            public string Predicate;
        }

        public class Handler : IRequestHandler<Query, Result<List<UserProfile>>>
        {
            private readonly DataContext _context;
            private readonly IMapper _mapper;
            private readonly IUserAccessor _userAccessor;
            public Handler(DataContext context, IMapper mapper, IUserAccessor userAccessor)
            {
                _mapper = mapper;
                _context = context;
                _userAccessor = userAccessor;
            }

            public async Task<Result<List<UserProfile>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var profiles = new List<UserProfile>();
                switch (request.Predicate) 
                {

                    case "Follower" :
                        profiles = await _context.UserFollowings.Where(x => x.Target.UserName == request.Username)
                                        .Select(x => x.Observer)
                                        .ProjectTo<UserProfile>(_mapper.ConfigurationProvider, new { currentUserName = _userAccessor.GetUserName()})
                                        .ToListAsync();
                        break;
                    case "Following" :
                        profiles = await _context.UserFollowings.Where(x => x.Observer.UserName == request.Username)
                                        .Select(x => x.Target)
                                        .ProjectTo<UserProfile>(_mapper.ConfigurationProvider, new { currentUserName = _userAccessor.GetUserName()})
                                        .ToListAsync();
                        break;
                }

                return Result<List<UserProfile>>.Sucess(profiles);
            }
        }
    }
}