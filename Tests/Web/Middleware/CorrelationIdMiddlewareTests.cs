using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Web.Middlewares;
using Xunit;
using FluentAssertions;

namespace Tests.Web.Middlewares
{
    public class CorrelationIdMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_WhenHeaderExists_UsesExistingCorrelationId()
        {
            var context = new DefaultHttpContext();
            var existingId = "existing-correlation-id-123";
            context.Request.Headers["X-Correlation-Id"] = existingId;

            RequestDelegate next = (innerContext) => Task.CompletedTask;
            var middleware = new CorrelationIdMiddleware(next);

            await middleware.InvokeAsync(context);

            context.TraceIdentifier.Should().Be(existingId);
            context.Response.Headers["X-Correlation-Id"].First().Should().Be(existingId);
        }

        [Fact]
        public async Task InvokeAsync_WhenHeaderDoesNotExist_GeneratesNewCorrelationId()
        {
            var context = new DefaultHttpContext();

            RequestDelegate next = (innerContext) => Task.CompletedTask;
            var middleware = new CorrelationIdMiddleware(next);

            await middleware.InvokeAsync(context);

            context.TraceIdentifier.Should().NotBeNullOrEmpty();
            context.Response.Headers["X-Correlation-Id"].First().Should().Be(context.TraceIdentifier);
        }
    }
}