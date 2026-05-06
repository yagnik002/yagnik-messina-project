using Microsoft.AspNetCore.Mvc;

using Rishvi.Modules.Configurations.Controllers;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Services;

namespace Rishvi.UnitTests.Modules.Configurations;

public class ConfigurationMailSettingControllerTests : BaseControllerTests
{
    private readonly ConfigurationMailSettingController _controller;
    private readonly Mock<IConfigurationMailSettingService> _mockConfigurationMailSettingService;
    
    public ConfigurationMailSettingControllerTests()
    {
        _mockConfigurationMailSettingService = new Mock<IConfigurationMailSettingService>();
        
        _controller = new ConfigurationMailSettingController(_mockConfigurationMailSettingService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    #region GetMailSetting

    [Fact]
    public async Task GivenGet_WhenServiceReturnsMailSetting_ThenReturnsSuccessResponse()
    {
        // Arrange
        var expectedMailSetting = new MailSetting
        {
            Enabled = true,
            FromName = "Rishvi",
            FromEmail = "no-reply@rishvi.co.uk",
            ContactEmail = "support@rishvi.co.uk",
            Host = "smtp.rishvi.co.uk",
            Port = 587,
            EnableSsl = true,
            IsAuthentication = true,
            Username = "smtpuser",
            Password = "smtppassword"
        };

        _mockConfigurationMailSettingService
            .Setup(service => service.GetAsync())
            .ReturnsAsync(expectedMailSetting);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualSetting = Assert.IsType<MailSetting>(okResult.Value);

        Assert.Equal(expectedMailSetting.FromEmail, actualSetting.FromEmail);
        Assert.Equal(expectedMailSetting.Host, actualSetting.Host);
        Assert.Equal(expectedMailSetting.Port, actualSetting.Port);
    }

    #endregion
    
    #region PostMailSetting 
    
    [Fact]
    public async Task GivenValidMailSetting_WhenPosted_ThenReturnsSuccessResponse()
    {
        // Arrange
        var inputMailSetting = new MailSetting
        {
            Enabled = true,
            FromName = "Rishvi",
            FromEmail = "no-reply@rishvi.co.uk",
            ContactEmail = "support@rishvi.co.uk",
            Host = "smtp.rishvi.co.uk",
            Port = 587,
            EnableSsl = true,
            IsAuthentication = true,
            Username = "smtpuser",
            Password = "smtppassword"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully" // or your Messages.RecordSaved
        };

        _mockConfigurationMailSettingService
            .Setup(service => service.SetAsync(inputMailSetting))
            .ReturnsAsync(expectedResult);

        // Act
        var response = await _controller.Post(inputMailSetting);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var result = Assert.IsType<Result>(okResult.Value);
        Assert.True(result.Success);
        Assert.Equal(expectedResult.Message, result.Message);
    }
    
    #endregion PostMailSetting
    
    
    
    
    
}
