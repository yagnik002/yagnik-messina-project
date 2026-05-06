using Rishvi.Modules.TiktokConfiguration.Api;
using Rishvi.Modules.TiktokConfiguration.Models;
using Rishvi.Modules.TiktokConfiguration.Models.DTOs;
using Rishvi.Modules.TiktokConfiguration.Services;

namespace Rishvi.UnitTests.Modules.TiktokConfiguration;

public class TiktokConfigurationControllerTests : BaseControllerTests
{
    private readonly TiktokConfigurationController _controller;
    private readonly Mock<ITiktokConfigurationService> _mockTiktokConfigurationService;
    
    public TiktokConfigurationControllerTests()
    {
        _mockTiktokConfigurationService = new Mock<ITiktokConfigurationService>();
        _controller = new TiktokConfigurationController(_mockTiktokConfigurationService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region CreateMapping

    [Fact]
    public async Task GivenValidMapList_WhenCreateMappingCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var mapList = new List<string>
        {
            $"{Guid.NewGuid()},{Guid.NewGuid()}",
            $"{Guid.NewGuid()},{Guid.NewGuid()}"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Mapping saved successfully"
        };

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.ControllerContext.HttpContext.Request.Headers.Append("Authorization", "Bearer mock-token");

        _mockTiktokConfigurationService
            .Setup(service => service.CreateTiktokEbayCategoryMappingAsync(mapList, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.CreateMapping(mapList);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal(expectedResult.Message, response.Message);
        _mockTiktokConfigurationService.Verify(s =>
            s.CreateTiktokEbayCategoryMappingAsync(mapList, It.IsAny<IHeaderDictionary>()), Times.Once);
    }

    #endregion CreateMapping
    
    #region GetAllTiktokMapping
    [Fact]
    public async Task WhenGetAllTiktokMappingCalled_ThenReturnsSuccessResponse()
    {
        var expectedResult = new Result { Success = true, Data = new List<TiktokEbayCategoryMapping>() };
        _mockTiktokConfigurationService.Setup(x => x.GetTiktokMappingAsync()).ReturnsAsync(expectedResult);

        var result = await _controller.GetAllTiktokMapping();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);
        Assert.True(actual.Success);
    }
    #endregion GetAllTiktokMapping

    #region Post

    [Fact]
    public async Task GivenValidCreateDto_WhenPostCalled_ThenReturnsSuccessResponse()
    {
        var dto = new TiktokConfigurationCreateDto { Pricing = 9.99M, NoOfTtemplateCreation = 2 };
        var expectedResult = new Result { Success = true };

        _mockTiktokConfigurationService
            .Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Post(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);
        Assert.True(actual.Success);
    }

    #endregion Post

    #region Put

    [Fact]
    public async Task GivenValidEditDto_WhenPutCalled_ThenReturnsSuccessResponse()
    {
        var dto = new TiktokConfigurationEditDto { Id = Guid.NewGuid(), Pricing = 12.34M };
        var expectedResult = new Result { Success = true };

        _mockTiktokConfigurationService
            .Setup(s => s.EditAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Put(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);
        Assert.True(actual.Success);
    }

    #endregion Put


    #region Get

    [Fact]
    public async Task WhenGetCalled_ThenReturnsTiktokConfiguration()
    {
        var expectedResult = new Result { Success = true, Data = new Rishvi.Modules.Tiktok.Data.Configurations.TiktokConfiguration() };

        _mockTiktokConfigurationService
            .Setup(s => s.GetAsync())
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);
        Assert.True(actual.Success);
    }
    #endregion Get

    #region GetAllTiktokAsync

    [Fact]
    public async Task WhenGetAllTiktokCalled_ThenReturnsKeyValueList()
    {
        var expectedResult = new Result { Success = true, Data = new List<KeyValueDto>() };

        _mockTiktokConfigurationService
            .Setup(s => s.GetAllTiktok())
            .ReturnsAsync(expectedResult);

        var result = await _controller.GetAllTiktokAsync();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);
        Assert.True(actual.Success);
    }

    #endregion GetAllTiktokAsync


    #region GetAllEbayCategoryAsync

    [Fact]
    public async Task WhenGetAllEbayCategoryCalled_ThenReturnsKeyValueList()
    {
        var expectedResult = new Result { Success = true, Data = new List<KeyValueDto>() };

        _mockTiktokConfigurationService
            .Setup(s => s.GetAllEbayCategoryAsync())
            .ReturnsAsync(expectedResult);

        var result = await _controller.GetAllEbayCategoryAsync();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);
        Assert.True(actual.Success);
    }

    #endregion GetAllEbayCategoryAsync
    
    
}
