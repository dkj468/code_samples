using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Core;
using MediatR;
using Persistence;

namespace Application.Activities {

    public class Delete {

        public class Command : IRequest<Result<Unit>> {
            public Guid Id;
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context)
            {
                _context = context;
            }
            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                var thisActivity = await _context.Activities.FindAsync (request.Id);
                if (thisActivity == null) return null;
               _context.Activities.Remove(thisActivity);
               var result = await _context.SaveChangesAsync() > 0;
               if(!result) return Result<Unit>.Failure("Failed to delete activity");
               return Result<Unit>.Sucess(Unit.Value);
            }
        }
    }
}