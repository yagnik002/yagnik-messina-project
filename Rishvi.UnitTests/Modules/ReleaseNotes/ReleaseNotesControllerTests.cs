using Rishvi.Modules.ReleaseNotes.Api;
using Rishvi.Modules.ReleaseNotes.Models.DTOs;
using Rishvi.Modules.ReleaseNotes.Services;

namespace Rishvi.UnitTests.Modules.ReleaseNotes;

public class ReleaseNotesControllerTests : BaseControllerTests
{
    private readonly ReleaseNotesController _controller;
    private readonly Mock<IReleaseNotesService> _mockReleaseNotesService;
    
    
    public ReleaseNotesControllerTests()
    {
        _mockReleaseNotesService = new Mock<IReleaseNotesService>();
        _controller = new ReleaseNotesController(_mockReleaseNotesService.Object)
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
        var filterDto = new ReleaseNoteFilterDto();

        var releaseNoteList = new List<ReleaseNoteListDto>
        {
            new ReleaseNoteListDto
            {
                Id = Guid.NewGuid(),
                Title = "Test Note",
                ReleaseDate = DateTime.UtcNow,
                Note = "Release note details",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResponse = new Result
        {
            Success = true,
            Message = "Success",
            Data = releaseNoteList
        };

        _mockReleaseNotesService
            .Setup(s => s.ListAsync(It.IsAny<ReleaseNoteFilterDto>(), It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var actionResult = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResponse = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResponse.Success);
        Assert.Equal("Success", actualResponse.Message);

        var actualData = Assert.IsAssignableFrom<List<ReleaseNoteListDto>>(actualResponse.Data);
        Assert.Single(actualData); // We added only one test item
        Assert.Equal(releaseNoteList[0].Id, actualData[0].Id);
        Assert.Equal(releaseNoteList[0].Title, actualData[0].Title);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenReleaseNoteExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var releaseNoteId = Guid.NewGuid();

        var expectedDto = new ReleaseNoteGetById
        {
            Id = releaseNoteId,
            Title = "Test Release Note",
            ReleaseDate = DateTime.UtcNow,
            Note = "Initial release note description.",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        var expectedResponse = new Result
        {
            Success = true,
            Message = "Success",
            Data = expectedDto
        };

        _mockReleaseNotesService
            .Setup(s => s.ByIdAsync(releaseNoteId))
            .ReturnsAsync(expectedResponse);

        // Act
        var actionResult = await _controller.Get(releaseNoteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResponse = Assert.IsType<Result>(okResult.Value);
    
        Assert.True(actualResponse.Success);
        Assert.Equal("Success", actualResponse.Message);

        var actualDto = Assert.IsType<ReleaseNoteGetById>(actualResponse.Data);
    
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.Title, actualDto.Title);
        Assert.Equal(expectedDto.Note, actualDto.Note);
        Assert.Equal(expectedDto.CreatedById, actualDto.CreatedById);
        Assert.Equal(expectedDto.CreatedBy, actualDto.CreatedBy);
    }
    #endregion GetById
    
    #region GetAllReleaseNotes

    [Fact]
    public async Task GivenGetAllReleaseNotes_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<ReleaseNoteListDto> releaseNote = [new() { Id = Guid.NewGuid(), Title = "Release Notes == 1" }];

        var expectedResult = new Result { Success = true, Data = releaseNote };

        _mockReleaseNotesService
            .Setup(s => s.GetAllReleaseNotesAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllReleaseNotes();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(releaseNote.Count, ((List<ReleaseNoteListDto>)response.Data!).Count);
    }

    #endregion GetAllReleaseNotes
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new ReleaseNoteCreateDto
        {
            Title = "New ReleaseNote",
            ReleaseDate = DateTime.UtcNow,
            Note = "Initial release note details."
        };
        
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockReleaseNotesService
            .Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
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
        var updateId = Guid.NewGuid();

        var dto = new ReleaseNoteEditDto
        {
            Id = updateId,
            Title = "Updated Release Note",
            ReleaseDate = DateTime.UtcNow,
            Note = "Updated release note details."
        };
        
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockReleaseNotesService
            .Setup(s => s.EditAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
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
        var ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var idsDto = new IdsDto { Ids = ids };

        var expectedMessage = $"Total {ids.Count} record(s) has been deleted.";

        var expectedResult = new Result
        {
            Success = true,
            Message = expectedMessage,
            Data = true
        };

        _mockReleaseNotesService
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
