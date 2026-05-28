using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;

namespace Tests.Integrations
{
    [Collection("IntegrationCollection")]
    public class PoliciesControllerIntegrationTests
    {
        private readonly CustomWebApplicationFactory _factory;

        public PoliciesControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task PolicyIndex_ReturnsSuccessStatusCode_AndHtmlContent()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.EnsureCreatedAsync();
            }

            var client = _factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var response = await client.GetAsync("/Policies/Index");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Policies");
            content.Should().Contain("Create Policy");
        }
    }
}