using Rishvi.Modules.Configurations.Controllers;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Services;

namespace Rishvi.UnitTests.Modules.Configurations;

public class ConfigurationSiteSettingControllerTests : BaseControllerTests
{
    private readonly ConfigurationSiteSettingController _controller;
    private readonly Mock<IConfigurationSiteSettingService> _mockConfigurationSiteSettingService;
    
    public ConfigurationSiteSettingControllerTests()
    {
        _mockConfigurationSiteSettingService = new Mock<IConfigurationSiteSettingService>();
        
        _controller = new ConfigurationSiteSettingController(_mockConfigurationSiteSettingService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    #region GetMailSetting

    [Fact]
    public async Task GivenGet_WhenServiceReturnsSiteSetting_ThenReturnsSuccessResponse()
    {
        // Arrange
        var expectedSiteSetting = new SiteSetting
        {
            SiteTitle = "Rishvi",
            WebsiteUrl = "https://www.rishvi.co.uk"
        };

        _mockConfigurationSiteSettingService
            .Setup(service => service.GetAsync())
            .ReturnsAsync(expectedSiteSetting);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualSetting = Assert.IsType<SiteSetting>(okResult.Value);

        Assert.Equal(expectedSiteSetting.SiteTitle, actualSetting.SiteTitle);
        Assert.Equal(expectedSiteSetting.WebsiteUrl, actualSetting.WebsiteUrl);
    }

    #endregion
    
    #region PostMailSetting 
    
    [Fact]
    public async Task GivenValidSiteSetting_WhenPosted_ThenReturnsSuccessResponse()
    {
        // Arrange
        var inputSiteSetting = new SiteSetting
        {
            SiteTitle = "Rishvi",
            WebsiteUrl = "https://www.rishvi.co.uk"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully" // You can replace with Messages.RecordSaved
        };

        _mockConfigurationSiteSettingService
            .Setup(service => service.SetAsync(inputSiteSetting))
            .ReturnsAsync(expectedResult);

        // Act
        var response = await _controller.Post(inputSiteSetting);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var result = Assert.IsType<Result>(okResult.Value);
    
        Assert.True(result.Success);
        Assert.Equal(expectedResult.Message, result.Message);
    }
    
    #endregion PostMailSetting
}
