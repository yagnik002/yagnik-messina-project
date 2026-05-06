using Rishvi.Modules.Notes.Api;
using Rishvi.Modules.Notes.Models.DTOs;
using Rishvi.Modules.Notes.Services;

namespace Rishvi.UnitTests.Modules.Notes;

public class NotesControllerTests : BaseControllerTests
{
    private readonly NotesController _controller;
    private readonly Mock<INotesAdminService> _mockNotesAdminService;
    
    public NotesControllerTests()
    {
        _mockNotesAdminService = new Mock<INotesAdminService>();
        _controller = new NotesController(_mockNotesAdminService.Object)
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
        var filterDto = new NotesFilterDto {};
        var notes = new List<NotesListDto>()
        {
            new NotesListDto()
            {
                Id = Guid.NewGuid(),
                NoteName = "Test Note",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = notes };

        _mockNotesAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<NotesListDto>)!).Count, ((response.Data as List<NotesListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new NotesEditDto
        {
            Id = testId,
            NoteName = "Test",
            IsActive = true
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockNotesAdminService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<NotesEditDto>(actualResult.Data);
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.NoteName, actualDto.NoteName);
        Assert.Equal(expectedDto.IsActive, actualDto.IsActive);
    }

    #endregion GetById
    
    #region SearchTerm (SearchTerm)
    [Fact]
    public async Task GivenSearchTerm_WhenNoNotesExist_ThenReturnsEmptyResult()
    {
        // Arrange
        var searchTerm = "NonExistingNote";
        var expectedResult = new Result();
        
        _mockNotesAdminService
            .Setup(s => s.SearchAsync(searchTerm))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get(searchTerm);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);
        Assert.True(actualResult.Success);
        Assert.Null(actualResult.Data);
    }
    #endregion SearchTerm (SearchTerm)
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new NotesCreateDto
        {
            NoteName = "New ReleaseNote"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully",
            Data = Guid.NewGuid()
        };

        _mockNotesAdminService
            .Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Record saved successfully", response.Message);
        Assert.NotNull(response.Data);
        Assert.IsType<Guid>(response.Data);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var updateId = Guid.NewGuid();

        var dto = new NotesEditDto
        {
            Id = updateId,
            NoteName = "Updated NoteName"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully",
            Data = updateId
        };

        _mockNotesAdminService
            .Setup(s => s.EditAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Record saved successfully", response.Message);
        Assert.Equal(updateId, response.Data);
    }

    #endregion Put (Update)
    
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var idsDto = new IdsDto { Ids = ids };

        var expectedMessage = $"Total {ids.Count} record(s) has been deleted.";

        var expectedResult = new Result
        {
            Success = true,
            Message = expectedMessage,
            Data = true
        };

        _mockNotesAdminService
            .Setup(s => s.DeleteAsync(idsDto))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal(expectedMessage, response.Message);
        Assert.True((bool)response.Data);
    }
    #endregion Delete
    
    
}
