using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Profiles
{
    public class UserProfileDetail
    {
        public class Query: IRequest<Result<UserProfile>> {
            public string Username {get; set;}
        }

        public class Handler : IRequestHandler<Query, Result<UserProfile>>
        {
            private readonly DataContext _context;
            private readonly IMapper _mapper;
            private readonly IUserAccessor _userAccessor;
            public Handler (DataContext context, IMapper mapper, IUserAccessor userAccessor) {
                _userAccessor = userAccessor;
                _mapper = mapper;
                _context = context;
            }
            public async Task<Result<UserProfile>> Handle(Query request, CancellationToken cancellationToken)
            {
                // get the user along with photos from db
                var user = await _context.Users
                    .ProjectTo<UserProfile>(_mapper.ConfigurationProvider, new {currentUserName = _userAccessor.GetUserName()})                  
                    .SingleOrDefaultAsync(x => x.UserName == request.Username); 
                if(user == null) return null;

                var mappedProfile = _mapper.Map<UserProfile>(user);
                return Result<UserProfile>.Sucess(mappedProfile);

            }
        }
    }
}