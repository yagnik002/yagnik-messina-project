using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Rishvi.Modules.CategoryOptions.Api;
using Rishvi.Modules.CategoryOptions.Models.DTOs;
using Rishvi.Modules.CategoryOptions.Services;
using Rishvi.Modules.Core.Content;
using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.UnitTests.Modules.CategoryOptions;

public class CategoryOptionsAdminControllerTests : BaseControllerTests
{
    private readonly CategoryOptionsAdminController _controller;
    private readonly Mock<ICategoryOptionAdminService> _mockCategoryOptionAdminService;
    
    public CategoryOptionsAdminControllerTests()
    {
        _mockCategoryOptionAdminService = new Mock<ICategoryOptionAdminService>();
        _controller = new CategoryOptionsAdminController(_mockCategoryOptionAdminService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    
    #region Get

    [Fact]
    public async Task GivenGet_WhenValidData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new CategoryOptionFilterDto();
        var expectedData = new List<CategoryOptionListDto>
        {
            new CategoryOptionListDto
            {
                Id = Guid.NewGuid(),
                CategoryOptionName = "Test Category",
                ShortOrder = 1,
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow,
                MasterCategoryIds = new List<Guid> { Guid.NewGuid() },
                MasterCategory = new List<string> { "Category A" }
            }
        };

        var expectedResponse = new Result
        {
            Success = true,
            Message = "Success",
            Data = expectedData
        };

        _mockCategoryOptionAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var actionResult = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResponse = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResponse.Success);
        Assert.Equal(expectedResponse.Message, actualResponse.Message);
    
        var actualList = Assert.IsAssignableFrom<List<CategoryOptionListDto>>(actualResponse.Data);
        Assert.Equal(expectedData.Count, actualList.Count);
        Assert.Equal(expectedData[0].CategoryOptionName, actualList[0].CategoryOptionName);
    }

    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();
        var expectedDto = new CategoryOptionEditDto
        {
            Id = testId,
            ShortOrder = 1,
            CategoryOptionName = "Test Option",
            CategoryId = new List<Guid> { Guid.NewGuid() }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockCategoryOptionAdminService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<CategoryOptionEditDto>(actualResult.Data);
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.ShortOrder, actualDto.ShortOrder);
        Assert.Equal(expectedDto.CategoryOptionName, actualDto.CategoryOptionName);
        Assert.Equal(expectedDto.CategoryId.Count, actualDto.CategoryId.Count);
        
    }

    #endregion GetById
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var createDto = new CategoryOptionCreateDto
        {
            ShortOrder = 1,
            CategoryOptionName = "New Option",
            CategoryId = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = Messages.RecordSaved
        };

        _mockCategoryOptionAdminService
            .Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
        Assert.Equal(Messages.RecordSaved, result.Message);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new CategoryOptionEditDto
        {
            Id = Guid.NewGuid(), 
            ShortOrder = 1,
            CategoryOptionName = "Updated Reason",
            CategoryId = new List<Guid>()
            
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockCategoryOptionAdminService
            .Setup(s => s.EditAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Updated", response.Message);
    }

    #endregion Put (Update)
    
    #region EditDelete (Measurement Option)

    [Fact]
    public async Task GivenEditDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var deleteId = Guid.NewGuid();

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record assigned successfully.",
            Data = true
        };

        _mockCategoryOptionAdminService
            .Setup(s => s.EditDeleteAsync(id, deleteId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(id, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal("Record assigned successfully.", actualResult.Message);
        Assert.True((bool)actualResult.Data);
    }

    #endregion EditDelete
    
    #region Delete
    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockCategoryOptionAdminService
            .Setup(s => s.DeleteAsync(idsDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Deleted", response.Message);
    }
    #endregion Delete
    
    #region GetCategoryWiseCategoryOptions

    [Fact]
    public async Task GivenCategoryId_WhenGetCategoryWiseCategoryOptions_ThenReturnsExpectedData()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var expectedData = new List<StudioFormCategoryOptionEditDto>
        {
            new StudioFormCategoryOptionEditDto
            {
                CategoryOptionId = Guid.NewGuid(),
                CategoryOptionName = "Option 1",
                CategoryOptionValue = ""
            },
            new StudioFormCategoryOptionEditDto
            {
                CategoryOptionId = Guid.NewGuid(),
                CategoryOptionName = "Option 2",
                CategoryOptionValue = ""
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedData
        };

        _mockCategoryOptionAdminService
            .Setup(s => s.GetCategoryWiseCategoryOptions(categoryId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetCategoryWiseCategoryOptions(categoryId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Null(actualResult.Message);
        var actualData = Assert.IsType<List<StudioFormCategoryOptionEditDto>>(actualResult.Data);
        Assert.Equal(expectedData.Count, actualData.Count);
        Assert.Equal(expectedData[0].CategoryOptionId, actualData[0].CategoryOptionId);
        Assert.Equal(expectedData[1].CategoryOptionName, actualData[1].CategoryOptionName);
    }

    #endregion GetCategoryWiseCategoryOptions
}

