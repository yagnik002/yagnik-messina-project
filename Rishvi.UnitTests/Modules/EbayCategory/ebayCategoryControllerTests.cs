using Rishvi.Modules.EbayCategories.Api;
using Rishvi.Modules.EbayCategories.Models.DTOs;
using Rishvi.Modules.EbayCategories.Services;

namespace Rishvi.UnitTests.Modules.EbayCategory;

public class EbayCategoriesAdminControllerTests : BaseControllerTests
{
    private readonly EbayCategoriesAdminController _controller;
    private readonly Mock<IEbayCategoryAdminService> _mockServiceEbayCategoryAdminService;

    public EbayCategoriesAdminControllerTests()
    {
        _mockServiceEbayCategoryAdminService = new Mock<IEbayCategoryAdminService>();
        _controller = new EbayCategoriesAdminController(_mockServiceEbayCategoryAdminService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region Get
    [Fact]
    public async Task GivenGet_WhenValidFilter_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new EbayCategoryFilterDto();
        var expectedData = new List<EbayCategoryListDto>
        {
            new() { Id = Guid.NewGuid(), EbayCategoryName = "Electronics" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockServiceEbayCategoryAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<EbayCategoryListDto>)response.Data!).Count);
    }
    #endregion Get

    #region GetById
    [Fact]
    public async Task GivenGetById_WhenCategoryExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedDto = new EbayCategoryEditDto
        {
            Id = id,
            EbayCategoryName = "Fashion"
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedDto
        };

        _mockServiceEbayCategoryAdminService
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
    #endregion GetById

    #region Post
    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccessResponse()
    {
        // Arrange
        var createDto = new EbayCategoryCreateDto
        {
            EbayCategoryName = "Home & Garden"
        };

        var expectedDto = new EbayCategoryEditDto
        {
            Id = Guid.NewGuid(),
            EbayCategoryName = createDto.EbayCategoryName
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedDto
        };

        _mockServiceEbayCategoryAdminService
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
        var editDto = new EbayCategoryEditDto
        {
            Id = Guid.NewGuid(),
            EbayCategoryName = "Updated Category"
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = editDto
        };

        _mockServiceEbayCategoryAdminService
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

        _mockServiceEbayCategoryAdminService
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

    #region EditDeleteAsync
    [Fact]
    public async Task GivenEditDeleteAsync_WhenValidIds_ThenReturnsSuccessResponse()
    {
        // Arrange
        var editId = Guid.NewGuid();
        var deleteId = Guid.NewGuid();

        var expectedResult = new Result
        {
            Success = true,
            Data = true
        };

        _mockServiceEbayCategoryAdminService
            .Setup(s => s.EditDeleteAsync(editId, deleteId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(editId, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }
    #endregion EditDeleteAsync

    #region GetAllEbayCategoryOfCategory
    [Fact]
    public async Task GivenGetAllEbayCategoryOfCategory_WhenValidId_ThenReturnsSuccessResponse()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var expectedData = new List<EbayCategoryListDto>
    {
        new() { Id = Guid.NewGuid(), EbayCategoryName = "Shoes" }
    };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockServiceEbayCategoryAdminService
            .Setup(s => s.GetAllEbayCategoryOfCategoryAsync(categoryId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllEbayCategoryOfCategory(categoryId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<EbayCategoryListDto>)response.Data!).Count);
    }
    #endregion GetAllEbayCategoryOfCategory

    #region GetEbayCategoryFromGenderAndCategory
    [Fact]
    public async Task GivenGetEbayCategoryFromGenderAndCategory_WhenValidIds_ThenReturnsSuccessResponse()
    {
        // Arrange
        var genderId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var expectedData = new List<EbayCategoryListDto>
    {
        new() { Id = Guid.NewGuid(), EbayCategoryName = "Men's Fashion" }
    };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockServiceEbayCategoryAdminService
            .Setup(s => s.GetEbayCategoryFromGenderAndCategory(categoryId, genderId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetEbayCategoryFromGenderAndCategory(genderId, categoryId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<EbayCategoryListDto>)response.Data!).Count);
    }
    #endregion GetEbayCategoryFromGenderAndCategory

    #region GetEbaytiktokCategories
    [Fact]
    public async Task GivenGetEbaytiktokCategories_WhenCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var expectedData = new List<object> { new { Ebay = "Electronics", TikTok = "Gadgets" } };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockServiceEbayCategoryAdminService
            .Setup(s => s.GetEbaytiktokCategoriesAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetEbaytiktokCategories();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData, response.Data);
    }
    #endregion GetEbaytiktokCategories

}
