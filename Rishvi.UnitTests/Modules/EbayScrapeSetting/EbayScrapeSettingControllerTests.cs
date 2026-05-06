using Rishvi.Modules.EbayScrapeSettings.Api;
using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;
using Rishvi.Modules.EbayScrapeSettings.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Rishvi.UnitTests.Modules.EbayScrapeSettings;

public class EbayScrapeSettingControllerTests : BaseControllerTests
{
    private readonly EbayScrapeSettingController _controller;
    private readonly Mock<IEbayScrapeSettingAdminService> _mockEbayScrapeSettingAdminService;

    public EbayScrapeSettingControllerTests()
    {
        _mockEbayScrapeSettingAdminService = new Mock<IEbayScrapeSettingAdminService>();
        _controller = new EbayScrapeSettingController(_mockEbayScrapeSettingAdminService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region Get
    [Fact]
    public async Task GivenGet_WhenSettingExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedDto = new EbayScrapeSettingEditDto
        {
            Id = id,
            ProductSearchText = "Test Setting"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = expectedDto
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.ByIdAsync(id))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedDto, response.Data);
    }
    #endregion Get

    #region Get
    [Fact]
    public async Task GivenGet_WhenValidFilter_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new EbayScrapeSettingFilterDto();
        var expectedData = new List<EbayScrapeSettingListDto>
        {
            new() { Id = Guid.NewGuid(), ProductSearchText = "Sample" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<EbayScrapeSettingListDto>)response.Data!).Count);
    }
    #endregion Get

    #region UpdateSystemId
    [Fact]
    public async Task GivenUpdateSystemId_WhenCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var expectedResult = new Result
        {
            Success = true,
            Data = true
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.UpdateExistingRecordSystemId())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.UpdateSystemId();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion UpdateSystemId

    #region ScrapeOverview
    [Fact]
    public async Task GivenScrapeOverview_WhenCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var expectedData = new ScrapeOverviewDto { today_count = 5 };
        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.ScrapeOverview())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.ScrapeOverview();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData, response.Data);
    }
    #endregion ScrapeOverview

    #region EbayScrapeDataList
    [Fact]
    public async Task GivenEbayScrapeDataList_WhenValidFilter_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new EbayScrapeListFilterDto();
        var expectedData = new List<EbayScrapeSettingFilterDto>
        {
            new() { CreatedById = Guid.NewGuid(), ProductSearchText = "Item 1" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.EbayScrapeDataList(filterDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EbayScrapeDataList(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<EbayScrapeSettingFilterDto>)response.Data!).Count);
    }
    #endregion EbayScrapeDataList

    #region Post
    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccessResponse()
    {
        // Arrange
        var createDto = new EbayScrapeSettingCreateDto
        {
            ProductSearchText = "New Setting"
        };

        var expectedDto = new EbayScrapeSettingEditDto
        {
            Id = Guid.NewGuid(),
            ProductSearchText = createDto.ProductSearchText
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedDto
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedDto, response.Data);
    }
    #endregion Post

    #region Put
    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccessResponse()
    {
        // Arrange
        var editDto = new EbayScrapeSettingEditDto
        {
            Id = Guid.NewGuid(),
            ProductSearchText = "Updated Setting"
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = editDto
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.EditAsync(editDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(editDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(editDto, response.Data);
    }
    #endregion Put

    #region Delete
    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccessResponse()
    {
        // Arrange
        var idsDto = new IdsDto
        {
            Ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = true
        };

        _mockEbayScrapeSettingAdminService
            .Setup(s => s.DeleteAsync(idsDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Delete


}
