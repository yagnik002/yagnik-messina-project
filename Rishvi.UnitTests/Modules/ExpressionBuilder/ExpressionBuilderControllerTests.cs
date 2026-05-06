using Rishvi.Modules.ExpressionBuilder.Api;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.UnitTests.Modules.ExpressionBuilder;

public class ExpressionBuilderControllerTests : BaseControllerTests
{
    private readonly ExpressionBuilderController _controller;
    private readonly Mock<IExpressionBuilderAdminService> _mockExpressionBuilderAdminService;

    public ExpressionBuilderControllerTests()
    {
        _mockExpressionBuilderAdminService = new Mock<IExpressionBuilderAdminService>();
        _controller = new ExpressionBuilderController(_mockExpressionBuilderAdminService.Object)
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
        var filterDto = new ExpressionBuilderFilterDto();
        var expectedData = new List<ExpressionBuilderListDto>
        {
            new() { Id = Guid.NewGuid(), ExpressionForName = "Sample Expression" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockExpressionBuilderAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<ExpressionBuilderListDto>)response.Data!).Count);
    }
    #endregion Get

    #region Post
    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccessResponse()
    {
        // Arrange
        var createDto = new ExpressionBuilderCustomDto
        {
            ExpressionForId = Guid.NewGuid(),
            Data = new List<dynamic> { new { Field = "Value" } },
            ExpressionForApplicableFields = new List<ExpressionForApplicableFieldCustom>
            {
                new() { Id = Guid.NewGuid(), Name = "Field1" }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = true
        };

        _mockExpressionBuilderAdminService
            .Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Post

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

        _mockExpressionBuilderAdminService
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

    #region ExportDataForDatabaseForm
    [Fact]
    public async Task GivenExportDataForDatabaseForm_WhenValidParams_ThenReturnsSuccessResponse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var studioId = Guid.NewGuid();
        var date = "2024-01-01";

        var expectedData = new List<object> { new { Field = "Value" } };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockExpressionBuilderAdminService
            .Setup(s => s.ExportDataForDatabaseForm(userId, studioId, date, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.ExportDataForDatabaseForm(userId, studioId, date);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData, response.Data);
    }
    #endregion ExportDataForDatabaseForm
}
