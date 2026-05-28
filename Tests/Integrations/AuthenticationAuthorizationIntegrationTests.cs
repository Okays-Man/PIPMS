using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using System;
using Microsoft.AspNetCore.TestHost;

namespace Tests.Integrations
{
    public class NonAdminAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private static readonly string TestNonAdminUserId = "44444444-4444-4444-4444-444444444444";

        public NonAdminAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[] {
                new Claim(ClaimTypes.Name, "Regular User"),
                new Claim(ClaimTypes.NameIdentifier, TestNonAdminUserId),
                new Claim(ClaimTypes.Role, "User")
            };
            var identity = new ClaimsIdentity(claims, "NonAdminTest");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "NonAdminTest");

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

    public class NonAdminWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "NonAdminTest";
                    options.DefaultChallengeScheme = "NonAdminTest";
                })
                .AddScheme<AuthenticationSchemeOptions, NonAdminAuthHandler>("NonAdminTest", options => { });
            });
        }
    }

    public class AuthenticationAuthorizationIntegrationTests
    {
        [Fact]
        public async Task UnauthenticatedUser_AccessingProtectedEndpoint_RedirectsToLogin()
        {
            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseEnvironment("Testing"));
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            var response = await client.GetAsync("/Provinces/Index");

            response.StatusCode.Should().Be(HttpStatusCode.Redirect);
            response.Headers.Location!.ToString().Should().Contain("/Auth/Login");
        }

        [Fact]
        public async Task NonAdminUser_AccessingAdminOnlyEndpoint_ReturnsForbidden()
        {
            var factory = new NonAdminWebApplicationFactory();
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            var response = await client.GetAsync("/Auth/Register");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}