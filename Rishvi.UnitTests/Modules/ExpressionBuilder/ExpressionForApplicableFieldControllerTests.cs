using Rishvi.Modules.ExpressionBuilder.Api;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.UnitTests.Modules.ExpressionBuilder;

public class ExpressionForApplicableFieldControllerTests : BaseControllerTests
{
    private readonly ExpressionForApplicableFieldController _controller;
    private readonly Mock<IExpressionForApplicableFieldAdminService> _mockExpressionForApplicableFieldAdminService;

    public ExpressionForApplicableFieldControllerTests()
    {
        _mockExpressionForApplicableFieldAdminService = new Mock<IExpressionForApplicableFieldAdminService>();
        _controller = new ExpressionForApplicableFieldController(_mockExpressionForApplicableFieldAdminService.Object)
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
        var filterDto = new ExpressionForApplicableFieldFilterDto();
        var expectedData = new List<ExpressionForApplicableFieldListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Field A" }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>())).ReturnsAsync(expectedResult);

        var result = await _controller.Get(filterDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<ExpressionForApplicableFieldListDto>)response.Data!).Count);
    }
    #endregion Get

    #region GetById
    [Fact]
    public async Task GivenGetById_WhenExists_ThenReturnsSuccessResponse()
    {
        var id = Guid.NewGuid();
        var expectedDto = new ExpressionForApplicableFieldEditDto { Id = id, Name = "Field B" };
        var expectedResult = new Result { Success = true, Data = expectedDto };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.ByIdAsync(id)).ReturnsAsync(expectedResult);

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
        var createDto = new ExpressionForApplicableFieldCreateDto { Name = "New Field" };
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>())).ReturnsAsync(expectedResult);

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
        var editDto = new ExpressionForApplicableFieldEditDto { Id = Guid.NewGuid(), Name = "Updated Field" };
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.EditAsync(editDto)).ReturnsAsync(expectedResult);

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

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.DeleteAsync(idsDto)).ReturnsAsync(expectedResult);

        var result = await _controller.Delete(idsDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion Delete

    #region EditDelete
    [Fact]
    public async Task GivenEditDelete_WhenValidIds_ThenReturnsSuccessResponse()
    {
        var id = Guid.NewGuid();
        var deleteId = Guid.NewGuid();
        var expectedResult = new Result { Success = true, Data = true };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.EditDeleteAsync(id, deleteId)).ReturnsAsync(expectedResult);

        var result = await _controller.EditDelete(id, deleteId);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion EditDelete

    #region GetExpressionForApplicableFieldForDropdown
    [Fact]
    public async Task GivenGetExpressionForApplicableFieldForDropdown_WhenCalled_ThenReturnsSuccessResponse()
    {
        var expectedData = new List<ExpressionForApplicableFieldListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Dropdown Field" }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.GetExpressionForApplicableFieldForDropdown()).ReturnsAsync(expectedResult);

        var result = await _controller.GetExpressionForApplicableFieldForDropdown();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<ExpressionForApplicableFieldListDto>)response.Data!).Count);
    }
    #endregion GetExpressionForApplicableFieldForDropdown

    #region GetAllTableNames
    [Fact]
    public async Task GivenGetAllTableNames_WhenCalled_ThenReturnsSuccessResponse()
    {
        var expectedData = new List<string> { "Table1", "Table2" };
        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.GetAllTableNames()).ReturnsAsync(expectedResult);

        var result = await _controller.GetAllTableNames();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData, response.Data);
    }
    #endregion GetAllTableNames

    #region GetAllColumnNamesByTable
    [Fact]
    public async Task GivenGetAllColumnNamesByTable_WhenValidTableName_ThenReturnsSuccessResponse()
    {
        var tableName = "Users";
        var expectedData = new List<string> { "Id", "Name", "Email" };
        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockExpressionForApplicableFieldAdminService.Setup(s => s.GetAllColumnNamesByTable(tableName)).ReturnsAsync(expectedResult);

        var result = await _controller.GetAllColumnNamesByTable(tableName);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData, response.Data);
    }
    #endregion GetAllColumnNamesByTable
}
