using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Web.Middlewares;
using Xunit;
using FluentAssertions;

namespace Tests.Web
{
    public class GlobalExceptionHandlerTests
    {
        private readonly GlobalExceptionHandler _handler = new();

        [Fact]
        public async Task TryHandleAsync_OnDomainException_Returns400ProblemDetails()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Accept = "application/json";
            context.Response.Body = new MemoryStream();

            var exception = new DomainException("Business rule violated.");

            var result = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            result.Should().BeTrue();
            context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            var rawJson = await reader.ReadToEndAsync();

            var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(rawJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            problemDetails.Should().NotBeNull();
            problemDetails!.Title.Should().Be("Domain Rule Violation");
            problemDetails.Detail.Should().Be("Business rule violated.");
        }

        [Fact]
        public async Task TryHandleAsync_OnGenericException_Returns500ProblemDetails()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Accept = "application/json";
            context.Response.Body = new MemoryStream();

            var exception = new Exception("Database exploded.");

            var result = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            result.Should().BeTrue();
            context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            var rawJson = await reader.ReadToEndAsync();

            var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(rawJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            problemDetails!.Title.Should().Be("Internal Server Error");
            problemDetails.Detail.Should().Be("An unexpected fault happened. Try again later.");
        }

        [Fact]
        public async Task TryHandleAsync_OnHtmlRequest_ReturnsFalseAndDoesNotWriteJson()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Accept = "text/html,application/xhtml+xml";
            context.Response.Body = new MemoryStream();

            var exception = new DomainException("Business rule violated.");

            var result = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            result.Should().BeFalse();
            context.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
            context.Response.Body.Length.Should().Be(0);
        }
    }
}