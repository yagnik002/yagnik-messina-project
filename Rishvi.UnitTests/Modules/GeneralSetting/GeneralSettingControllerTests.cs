using Rishvi.Modules.GeneralSetting.Api;
using Rishvi.Modules.GeneralSetting.Models.DTOs;
using Rishvi.Modules.GeneralSetting.Services;


namespace Rishvi.UnitTests.Modules.GeneralSetting;

public class GeneralSettingControllerTests : BaseControllerTests
{
    private readonly GeneralSettingController _controller;
    private readonly Mock<IGeneralSettingsService> _mockGeneralSettingsService;

    public GeneralSettingControllerTests()
    {
        _mockGeneralSettingsService = new Mock<IGeneralSettingsService>();
        _controller = new GeneralSettingController(_mockGeneralSettingsService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region Get
    [Fact]
    public async Task GivenGetList_WhenValidFilter_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new GeneralSettingFilterDto();
        var expectedData = new List<GeneralSettingListDto>
        {
            new() { Id = Guid.NewGuid(), Key = "SiteName", Value = "Rishvi" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockGeneralSettingsService
            .Setup(s => s.ListAsync(filterDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<GeneralSettingListDto>)response.Data!).Count);
    }
    #endregion Get

    #region Put
    [Fact]
    public async Task GivenPut_WhenValidDtoList_ThenReturnsSuccessResponse()
    {
        // Arrange
        var editDtoList = new List<GeneralSettingEditDto>
        {
            new() { Id = Guid.NewGuid(),  value = "Dark" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = true
        };

        _mockGeneralSettingsService
            .Setup(s => s.EditAsync(editDtoList))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(editDtoList);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Put  
}
