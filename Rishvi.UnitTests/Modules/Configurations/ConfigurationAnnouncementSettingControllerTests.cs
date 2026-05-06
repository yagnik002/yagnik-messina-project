using Rishvi.Modules.Configurations.Controllers;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Services;

namespace Rishvi.UnitTests.Modules.Configurations;

public class ConfigurationAnnouncementSettingControllerTests : BaseControllerTests
{
    private readonly ConfigurationAnnouncementSettingController _controller;
    private readonly Mock<IConfigurationAnnouncementSettingService> _mockConfigurationAnnouncementSettingService;
    
    public ConfigurationAnnouncementSettingControllerTests()
    {
        _mockConfigurationAnnouncementSettingService = new Mock<IConfigurationAnnouncementSettingService>();
        
        _controller = new ConfigurationAnnouncementSettingController(_mockConfigurationAnnouncementSettingService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    #region Get

    [Fact]
    public async Task GivenGet_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var announcementSetting = new AnnouncementSetting
        {
            Announcement = "AnnouncementSetting Text"
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = announcementSetting
        };

        _mockConfigurationAnnouncementSettingService
            .Setup(service => service.GetAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);
    
        Assert.True(actualResult.Success);
        Assert.Equal(((AnnouncementSetting)expectedResult.Data).Announcement, ((AnnouncementSetting)actualResult.Data).Announcement);
    }

    #endregion Get
    
    #region Post

    [Fact]
    public async Task GivenPost_WhenServiceReturnsSuccess_ThenReturnsSuccessResponse()
    {
        // Arrange
        var inputDto = new AnnouncementSetting
        {
            Announcement = "System maintenance will occur on Sunday."
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully."
        };

        _mockConfigurationAnnouncementSettingService
            .Setup(service => service.SetAsync(inputDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(inputDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
    }

    #endregion Post
}
