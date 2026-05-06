

using Rishvi.Modules.Core.Content;
using Rishvi.Modules.Tiktok.Api;
using Rishvi.Modules.Tiktok.Models.DTOs;
using Rishvi.Modules.Tiktok.Services;

namespace Rishvi.UnitTests.Modules.Tiktok;

public class TiktokControllerTests : BaseControllerTests
{
    private readonly TiktokController _controller;
    private readonly Mock<ITiktokAdminService> _mockTiktokAdminService;
    
    public TiktokControllerTests()
    {
        _mockTiktokAdminService = new Mock<ITiktokAdminService>();
        _controller = new TiktokController(_mockTiktokAdminService.Object)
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
        var filterDto = new TiktokFilterDto {};
        var tiktoks = new List<TiktokListDto>()
        {
            new TiktokListDto()
            {
                Id = Guid.NewGuid(),
                CategoryName = "Test",
                CategoryCode = "TEST",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = tiktoks };

        _mockTiktokAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<TiktokListDto>)!).Count, ((response.Data as List<TiktokListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenTiktokExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var tiktokId = Guid.NewGuid();
        var tiktok = new TiktokEditDto()
        {
            Id = tiktokId, 
            CategoryName = "Test",
            CategoryCode = "TEST",
            IsActive = true
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = tiktok };

        _mockTiktokAdminService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(tiktok.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as TiktokEditDto)!), ((response.Data as TiktokEditDto)!));
    }
    #endregion GetById
    
    #region GetTiktokKeyValue

    [Fact]
    public async Task GivenGetTiktokKeyValue_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<TiktokListDto> tiktokLists = [new()
        {
            Id = Guid.NewGuid(),
            CategoryName = "Test",
            CategoryCode = "TEST",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
        }];

        var expectedResult = new Result { Success = true, Data = tiktokLists };

        _mockTiktokAdminService
            .Setup(s => s.GetTiktokKeyValue(It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetTiktokKeyValue();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(tiktokLists.Count, ((List<TiktokListDto>)response.Data!).Count);
    }

    #endregion GetTiktokKeyValue
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new TiktokCreateDto
        {
            CategoryName = "New Category",
            CategoryCode = "NEW_CAT"
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockTiktokAdminService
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
        var dto = new TiktokEditDto
        {
            Id = Guid.NewGuid(), 
            CategoryName = "Updated Category",
            CategoryCode = "UPDATED_CAT",
            IsActive = true
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockTiktokAdminService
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

        _mockTiktokAdminService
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
    
    [Fact]
    public async Task GivenEditDelete_WhenIdOrDeleteIdIsEmpty_ThenReturnsValidationError()
    {
        // Arrange
        var id = Guid.Empty; // Simulate missing/invalid id
        var deleteId = Guid.NewGuid(); // Valid deleteId

        var expectedResult = new Result
        {
            Success = false,
            Message = Messages.SelectAtLeastOneItemFromList
        };

        _mockTiktokAdminService
            .Setup(s => s.EditDeleteAsync(id, deleteId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDelete(id, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.False(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);

        _mockTiktokAdminService.Verify(s => s.EditDeleteAsync(id, deleteId), Times.Once);
    }
    #endregion Delete
}
