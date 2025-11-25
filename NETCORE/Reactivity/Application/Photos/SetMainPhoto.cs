using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Persistence;

namespace Application.Photos
{
    public class SetMainPhoto
    {
        public class Command: IRequest<Result<Unit>> {
            public string Id {get; set;}
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;
            private readonly IUserAccessor _userAccessor;
            public Handler(DataContext context, IUserAccessor userAccessor){
                _userAccessor = userAccessor;
                _context = context;
            }
            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                // get the user along with photos
                var user = await _context.Users.Include(p => p.Photos)
                    .FirstOrDefaultAsync(x => x.UserName == _userAccessor.GetUserName());
                if(user == null) return null;
                // get the photo 
                var photo = user.Photos.FirstOrDefault(x => x.Id == request.Id);
                if(photo == null) return null; // no photo found - retun 404 NOT FOUND
                // get current main photo
                var currentMain = user.Photos.FirstOrDefault(x => x.IsMain);

                // set currentMain.IsMain to false and new photo as main
                if(currentMain != null) currentMain.IsMain = false;
                photo.IsMain = true;

                var success = await _context.SaveChangesAsync() > 0;
                if(success) return Result<Unit>.Sucess(Unit.Value);

                return Result<Unit>.Failure("Problem setting main photo");
            }
        }
    }
}