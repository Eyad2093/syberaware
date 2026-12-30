//this class is to evaluate the performance of the system to help you find bottlenecks in production

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using IBT.Application.Common.Interfaces;

namespace IBT.Application.Common.Behaviors
{
    public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly Stopwatch _timer = new();
        private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
        private readonly ICurrentUserService _currentUserService;
        public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger, ICurrentUserService currentUserService)
        {
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            _timer.Start();

            var response = await next();

            _timer.Stop();

            var elapsedMilliseconds = _timer.ElapsedMilliseconds;
            if (elapsedMilliseconds > 500)
            {
                _logger.LogWarning("IBT Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds) by {UserId} {@Request}", typeof(TRequest).Name, elapsedMilliseconds, _currentUserService.IsAuthenticated ? _currentUserService.UserId : Guid.Empty, request);
            }

            return response;
        }
    }
}
