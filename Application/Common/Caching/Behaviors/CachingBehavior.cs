using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace Application.Common.Caching.Behaviors
{
    public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly ICacheService _cacheService;

        public CachingBehavior(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (request is ICacheable cacheable)
            {
                return await _cacheService.GetOrSetAsync(
                    cacheable.CacheKey,
                    async (ct) => await next(),
                    cacheable.Expiration,
                    cacheable.Tags,
                    cancellationToken);
            }

            return await next();
        }
    }
}