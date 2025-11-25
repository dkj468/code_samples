using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Photos {

    public class AddPhoto {

        public class Command : IRequest<Result<Photo>> {
            public IFormFile File {get; set;}
        }

        public class Handler : IRequestHandler<Command, Result<Photo>>
        {
            private readonly IPhotoAccessor _photoAccessor;
            private readonly DataContext _context;
            private readonly IUserAccessor _userAccessor;
            public Handler(DataContext context, IPhotoAccessor photoAccessor, IUserAccessor userAccessor)
            {
                _userAccessor = userAccessor;
                _context = context;
                _photoAccessor = photoAccessor;
                
            }
            public async Task<Result<Photo>> Handle(Command request, CancellationToken cancellationToken)
            {
                // get the user form DB
                var user = await _context.Users.Include(p => p.Photos)
                    .FirstOrDefaultAsync(x => x.UserName == _userAccessor.GetUserName());
                
                if(user == null) return null;

                // upload the photo
                // any exception generated in photo upload will be thrown and 
                // middleware will handle this
                var photoUploadResult = await _photoAccessor.UploadPhoto(request.File);

                var newPhoto = new Photo {
                    Url = photoUploadResult.Url,
                    Id = photoUploadResult.PublicId
                };

                // check if user already has set a main photo,
                // if not then set this photo as main
                if(!user.Photos.Any(x => x.IsMain)) newPhoto.IsMain = true;

                user.Photos.Add(newPhoto);

                var result = await _context.SaveChangesAsync() > 0;
                if (result) return Result<Photo>.Sucess(newPhoto);

                return Result<Photo>.Failure("Problem adding photo");
            }
        }
    }
}