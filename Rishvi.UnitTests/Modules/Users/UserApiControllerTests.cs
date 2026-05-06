using Microsoft.AspNetCore.Mvc;

using Rishvi.Modules.Users.Api;
using Rishvi.Modules.Users.Services;

namespace Rishvi.UnitTests.Modules.Users;

public class UserApiControllerTests : BaseControllerTests
{
    private readonly UserApiController _controller;
    private readonly Mock<IUserService> _mockUserService;
    
    public UserApiControllerTests()
    {
        _mockUserService = new Mock<IUserService>();
        _controller = new UserApiController(_mockUserService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    #region InstallAppUser

    [Fact]
    public void GivenValidToken_WhenInstallAppUserCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var token = "valid-install-token";
        var expectedResponse = new InstallResponse { success = true };

        _mockUserService
            .Setup(service => service.InstallAppUser(token))
            .Returns(expectedResponse);

        // Act
        var result = _controller.InstallAppUser(token);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResponse = Assert.IsType<InstallResponse>(okResult.Value);

        Assert.True(actualResponse.success);
        Assert.Equal(expectedResponse.success, actualResponse.success);

        _mockUserService.Verify(service => service.InstallAppUser(token), Times.Once);
    }
    #endregion InstallAppUser


}
