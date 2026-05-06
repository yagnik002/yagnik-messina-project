using Rishvi.Modules.ExpressionBuilder.Api;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.UnitTests.Modules.ExpressionBuilder;

public class ExpressionForControllerTests : BaseControllerTests
{
    private readonly ExpressionForController _controller;
    private readonly Mock<IExpressionForAdminService> _mockExpressionForAdminService;

    public ExpressionForControllerTests()
    {
        _mockExpressionForAdminService = new Mock<IExpressionForAdminService>();
        _controller = new ExpressionForController(_mockExpressionForAdminService.Object)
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
        var filterDto = new ExpressionForFilterDto();
        var expectedData = new List<ExpressionForListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Expression A" }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockExpressionForAdminService.Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>())).ReturnsAsync(expectedResult);

        var result = await _controller.Get(filterDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<ExpressionForListDto>)response.Data!).Count);
    }
    #endregion Get

    #region GetById
    [Fact]
    public async Task GivenGetById_WhenExists_ThenReturnsSuccessResponse()
    {
        var id = Guid.NewGuid();
        var expectedDto = new ExpressionForEditDto { Id = id, Name = "Expression B" };
        var expectedResult = new Result { Success = true, Data = expectedDto };

        _mockExpressionForAdminService.Setup(s => s.ByIdAsync(id)).ReturnsAsync(expectedResult);

        var result = await _controller.Get(id);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedDto, response.Data);
    }
    #endregion GetById

    #region Post
    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccessResponse()
    {
        var createDto = new ExpressionForCreateDto { Name = "New Expression" };
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForAdminService.Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>())).ReturnsAsync(expectedResult);

        var result = await _controller.Post(createDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Post

    #region Put
    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccessResponse()
    {
        var editDto = new ExpressionForEditDto { Id = Guid.NewGuid(), Name = "Updated Expression" };
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForAdminService.Setup(s => s.EditAsync(editDto)).ReturnsAsync(expectedResult);

        var result = await _controller.Put(editDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Put

    #region Delete
    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccessResponse()
    {
        var idsDto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid() } };
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForAdminService.Setup(s => s.DeleteAsync(idsDto)).ReturnsAsync(expectedResult);

        var result = await _controller.Delete(idsDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Delete

    #region GetExpressionForDropdown
    [Fact]
    public async Task GivenGetExpressionForDropdown_WhenCalled_ThenReturnsSuccessResponse()
    {
        var expectedData = new List<ExpressionForApplicableFieldListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Dropdown A" }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockExpressionForAdminService.Setup(s => s.GetExpressionForDropdown()).ReturnsAsync(expectedResult);

        var result = await _controller.GetExpressionForDropdown();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<ExpressionForApplicableFieldListDto>)response.Data!).Count);
    }
    #endregion GetExpressionForDropdown

    #region EditDelete
    [Fact]
    public async Task GivenEditDelete_WhenValidIds_ThenReturnsSuccessResponse()
    {
        var id = Guid.NewGuid();
        var deleteId = Guid.NewGuid();
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForAdminService.Setup(s => s.EditDeleteAsync(id, deleteId)).ReturnsAsync(expectedResult);

        var result = await _controller.EditDelete(id, deleteId);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion EditDelete
}
