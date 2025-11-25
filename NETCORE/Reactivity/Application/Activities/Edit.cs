using Domain;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Persistence;
using AutoMapper;
using Application.Core;

namespace Application.Activities {

    public class Edit {

        public class Command: IRequest<Result<Unit>> {
            public Activity activity;
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;
            private readonly IMapper _mapper;
            public Handler(DataContext context, IMapper mapper)
            {
                _mapper = mapper;
                _context = context;
            }

            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                // find activity from database 
                var thisActivity = await _context.Activities.FindAsync(request.activity.Id);
                if (thisActivity == null) return null;
                _mapper.Map(request.activity, thisActivity);
                var result = await _context.SaveChangesAsync() > 0;
                if(!result ) return Result<Unit>.Failure("Faild to update the activity");

                return Result<Unit>.Sucess(Unit.Value);
            }
        }

    }
}