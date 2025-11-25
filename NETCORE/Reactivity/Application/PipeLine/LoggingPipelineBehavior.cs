using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.PipeLine
{   
public class LoggingPipelineBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingPipelineBehavior<TRequest, TResponse>> _logger;

    public LoggingPipelineBehavior(ILogger<LoggingPipelineBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting request {@RequestName} {@DateTimeUtc}", typeof(TRequest).Name, DateTime.UtcNow);
        var result = await next();
        // if (!result.)
        // {
        //     // var errorValues = result.Errors.Values;
        //     // var errorKeys = result.Errors.Keys;

        //     _logger.LogInformation("Request falier {@RequestName} {@Error} {@DateTimeUtc}", typeof(TRequest).Name, errorValues, DateTime.UtcNow);
        // }
        _logger.LogInformation("Completed request {@RequestName} {@DateTimeUtc}", typeof(TRequest).Name, DateTime.UtcNow);

        return result;
    }
}
}