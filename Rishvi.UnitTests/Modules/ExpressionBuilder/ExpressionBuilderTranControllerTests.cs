using Rishvi.Modules.ExpressionBuilder.Api;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;


namespace Rishvi.UnitTests.Modules.ExpressionBuilder;

public class ExpressionBuilderTranControllerTests : BaseControllerTests
{
    private readonly ExpressionBuilderTranController _controller;
    private readonly Mock<IExpressionBuilderTranAdminService> _mockExpressionBuilderTranAdminService;

    public ExpressionBuilderTranControllerTests()
    {
        _mockExpressionBuilderTranAdminService = new Mock<IExpressionBuilderTranAdminService>();
        _controller = new ExpressionBuilderTranController(_mockExpressionBuilderTranAdminService.Object)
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
        var filterDto = new ExpressionBuilderTranFilterDto();
        var expectedData = new List<ExpressionBuilderTranListDto>
        {
            new() { Id = Guid.NewGuid(), ExpressionForApplicableFieldName = "Transaction 1" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockExpressionBuilderTranAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<ExpressionBuilderTranListDto>)response.Data!).Count);
    }
    #endregion Get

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

        _mockExpressionBuilderTranAdminService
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
    #endregion
}
