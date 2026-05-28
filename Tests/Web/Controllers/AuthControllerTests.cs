
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Web.Controllers;
using Web.ViewModels.Auth;
using Xunit;

namespace Tests.Web.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<UserManager<AppUser>> _userManagerMock;
        private readonly Mock<SignInManager<AppUser>> _signInManagerMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            var userStoreMock = new Mock<IUserStore<AppUser>>();
            _userManagerMock = new Mock<UserManager<AppUser>>(userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var contextAccessorMock = new Mock<IHttpContextAccessor>();
            var userClaimsPrincipalFactoryMock = new Mock<IUserClaimsPrincipalFactory<AppUser>>();
            _signInManagerMock = new Mock<SignInManager<AppUser>>(
                _userManagerMock.Object,
                contextAccessorMock.Object,
                userClaimsPrincipalFactoryMock.Object,
                null!, null!, null!, null!);

            _controller = new AuthController(_signInManagerMock.Object, _userManagerMock.Object);

            var tempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            _controller.TempData = tempData;
        }

        [Fact]
        public void Login_Get_WhenAuthenticated_RedirectsToHome()
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "admin") }, "mock"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            var result = _controller.Login();

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ControllerName.Should().Be("Home");
            redirectResult.ActionName.Should().Be("Index");
        }

        [Fact]
        public void Login_Get_WhenNotAuthenticated_ReturnsView()
        {
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var result = _controller.Login();

            var viewResult = Assert.IsType<ViewResult>(result);
            viewResult.Model.Should().BeOfType<LoginViewModel>();
        }

        [Fact]
        public async Task Login_Post_InvalidModel_ReturnsView()
        {
            _controller.ModelState.AddModelError("Email", "Email is required");
            var model = new LoginViewModel();

            var result = await _controller.Login(model);

            var viewResult = Assert.IsType<ViewResult>(result);
            viewResult.Model.Should().Be(model);
        }

        [Fact]
        public async Task Login_Post_ValidCredentials_RedirectsToHome()
        {
            var model = new LoginViewModel { Email = "admin@pipms.com", Password = "Password123!" };
            _signInManagerMock.Setup(s => s.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

            var result = await _controller.Login(model);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
            redirectResult.ControllerName.Should().Be("Home");
        }

        [Fact]
        public async Task Register_Post_ValidUser_CreatesUserSuccessfully()
        {
            var model = new RegisterViewModel { Email = "user@pipms.com", FullName = "Regular User", Password = "Password123!" };
            _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<AppUser>(), model.Password))
                .ReturnsAsync(IdentityResult.Success);

            var result = await _controller.Register(model);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
            redirectResult.ControllerName.Should().Be("Home");
            _controller.TempData["SuccessMessage"].Should().NotBeNull();
        }
    }
}