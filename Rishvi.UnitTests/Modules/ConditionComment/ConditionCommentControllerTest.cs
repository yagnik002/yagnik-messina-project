using Rishvi.Modules.ConditionComments.Api;
using Rishvi.Modules.ConditionComments.Models.DTOs;
using Rishvi.Modules.ConditionComments.Services;

namespace Rishvi.UnitTests.Modules.ConditionComment;

public class ConditionCommentControllerTest : BaseControllerTests
{
    private readonly ConditionCommentController _controller;
    private readonly Mock<IConditionCommentAdminService> _mockConditionCommentAdminService;
    
    public ConditionCommentControllerTest()
    {
        _mockConditionCommentAdminService = new Mock<IConditionCommentAdminService>();
        
        _controller = new ConditionCommentController(_mockConditionCommentAdminService.Object)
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
        var filterDto = new ConditionCommentFilterDto {};
        var conditionComments = new List<ConditionCommentListDto>()
        {
            new ConditionCommentListDto()
            {
                Id = Guid.NewGuid(),
                ConditionCommentName = "Test Release Note",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = conditionComments };

        _mockConditionCommentAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<ConditionCommentListDto>)!).Count, ((response.Data as List<ConditionCommentListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new ConditionCommentEditDto
        {
            Id = testId,
            ConditionCommentName = "Medium",
            IsActive = true
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockConditionCommentAdminService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<ConditionCommentEditDto>(actualResult.Data);
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.ConditionCommentName, actualDto.ConditionCommentName);
        Assert.Equal(expectedDto.IsActive, actualDto.IsActive);
    }

    #endregion GetById
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new ConditionCommentCreateDto { ConditionCommentName = "New ConditionCommentName" };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockConditionCommentAdminService
            .Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Created", response.Message);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new ConditionCommentEditDto { Id = Guid.NewGuid(), ConditionCommentName = "Updated" , IsActive = true };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockConditionCommentAdminService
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
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockConditionCommentAdminService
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
    
    #region SearchTerm (SearchTerm)
    [Fact]
    public async Task GivenSearchTerm_WhenNoNotesExist_ThenReturnsEmptyResult()
    {
        // Arrange
        var searchTerm = "NonExistingNote";
        var expectedResult = new Result
        {
            Success = true,
            Data = null
        };

        _mockConditionCommentAdminService
            .Setup(service => service.SearchAsync(searchTerm))
            .ReturnsAsync(expectedResult);

        // Act
        var response = await _controller.Get(searchTerm);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
        Assert.Null(result.Data);
    }
    #endregion SearchTerm (SearchTerm)
}
