// ===== PIPMS/Tests/Integrations/PoliciesControllerFormIntegrationTests.cs =====
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Integrations
{
    [Collection("IntegrationCollection")]
    public class PoliciesControllerFormIntegrationTests
    {
        private readonly CustomWebApplicationFactory _factory;

        public PoliciesControllerFormIntegrationTests(CustomWebApplicationFactory factory) => _factory = factory;

        [Fact]
        public async Task CreateConstructionType_PostWithValidData_ReturnsRedirect()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var getResponse = await client.GetAsync("/ConstructionTypes/Create");
            getResponse.EnsureSuccessStatusCode();
            var html = await getResponse.Content.ReadAsStringAsync();

            var tokenMatch = Regex.Match(html, @"__RequestVerificationToken""[^>]*value=""([^""]+)""");
            var token = tokenMatch.Success ? tokenMatch.Groups[1].Value : string.Empty;

            var formData = new Dictionary<string, string>
            {
                { "Name", "Integration Test Construction" },
                { "__RequestVerificationToken", token }
            };

            var postRequest = new HttpRequestMessage(HttpMethod.Post, "/ConstructionTypes/Create")
            {
                Content = new FormUrlEncodedContent(formData)
            };

            if (getResponse.Headers.TryGetValues("Set-Cookie", out var cookieHeaders))
            {
                foreach (var cookieHeader in cookieHeaders)
                {
                    postRequest.Headers.Add("Cookie", cookieHeader.Split(';')[0]);
                }
            }

            var postResponse = await client.SendAsync(postRequest);

            postResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);
            postResponse.Headers.Location!.ToString().Should().Be("/ConstructionTypes");
        }
    }
}