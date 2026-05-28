using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Integrations
{
    [Collection("IntegrationCollection")]
    public class RateLimitingIntegrationTests
    {
        private readonly CustomWebApplicationFactory _factory;

        public RateLimitingIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ClearCache_ExceedingRateLimit_Returns429TooManyRequests()
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            
            var request1 = new HttpRequestMessage(HttpMethod.Post, "/Home/ClearCache");
            var response1 = await client.SendAsync(request1);
            
            var request2 = new HttpRequestMessage(HttpMethod.Post, "/Home/ClearCache");
            var response2 = await client.SendAsync(request2);

            response1.StatusCode.Should().BeOneOf(HttpStatusCode.Redirect, HttpStatusCode.BadRequest); 
            response2.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        }
    }
}