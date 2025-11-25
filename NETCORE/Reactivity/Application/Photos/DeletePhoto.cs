using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Photos {

    public class DeletePhoto {

        public class Command: IRequest<Result<Unit>> {
            public string publicId { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;
            private readonly IPhotoAccessor _photoAccessor;
            private readonly IUserAccessor _userAccessor;
            public Handler(DataContext context, IUserAccessor userAccessor, IPhotoAccessor photoAccessor){
                _userAccessor = userAccessor;
                _photoAccessor = photoAccessor;
                _context = context;

            }
            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _context.Users.Include(p => p.Photos)
                    .FirstOrDefaultAsync(x => x.UserName == _userAccessor.GetUserName());
                if(user == null) return null;
                var photo = user.Photos.FirstOrDefault(x => x.Id == request.publicId);
                if(photo == null) return null;
                if(photo.IsMain) return Result<Unit>.Failure("You cannot delete your main photo");                
                // delete photo from cloudinary
                var photoDeletionResult = await _photoAccessor.DeletePhoto(request.publicId);
                if(photoDeletionResult == null) return Result<Unit>.Failure("Problem deleting photo from cloudinary");
                user.Photos.Remove(photo);
                var success = await _context.SaveChangesAsync() > 0;
                if(success) return Result<Unit>.Sucess(Unit.Value);
                return Result<Unit>.Failure("Problem deleting photo from API");
            }
                

        }
    }
}