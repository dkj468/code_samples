using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using Application.Interface;
using AutoMapper;
using Domain;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Comments {

    public class CreateComment {

        public class Command : IRequest<Result<CommentDto>> {
            public Guid ActivityId { get; set; }
            public string Body { get; set; }
        }

        public class CommandValidator : AbstractValidator<Command> {
            public CommandValidator()
            {
                RuleFor(x => x.Body).NotEmpty();
            }
        }

        public class Handler : IRequestHandler<Command, Result<CommentDto>>
        {
            private readonly DataContext _context;
            private readonly IUserAccessor _userAccessor;
            private readonly IMapper _mapper;
            public Handler (DataContext context, IUserAccessor userAccessor, IMapper mapper){
                _userAccessor = userAccessor;
                _context = context;
                _mapper = mapper;
            }
            public async Task<Result<CommentDto>> Handle(Command request, CancellationToken cancellationToken)
            {            
                // get activity from db
                var activity = await _context.Activities.FindAsync(request.ActivityId);
                if(activity == null) return null;

                // get the user along with photos 
                var user = await _context.Users.Include(p => p.Photos)
                                    .FirstOrDefaultAsync(x => x.UserName == _userAccessor.GetUserName());
                if(user == null) return null;

                // create comment object
                var comment = new Comment {
                    Body = request.Body,
                    Author = user,
                    Activity = activity
                };

                _context.comment.Add(comment);

                var success = await _context.SaveChangesAsync() > 0;

                if(success) return Result<CommentDto>.Sucess(_mapper.Map<CommentDto>(comment));

                return Result<CommentDto>.Failure("Error creating the comment");
            }            
        }
    }
}