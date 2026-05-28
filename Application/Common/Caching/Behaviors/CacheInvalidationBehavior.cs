using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace Application.Common.Caching.Behaviors
{
    public class CacheInvalidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly ICacheService _cacheService;

        public CacheInvalidationBehavior(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var response = await next();

            if (request is ICacheInvalidator invalidator && invalidator.InvalidateTags != null && invalidator.InvalidateTags.Any())
            {
                await _cacheService.RemoveMultipleAsync(Enumerable.Empty<string>(), invalidator.InvalidateTags, cancellationToken);
            }

            return response;
        }
    }
}