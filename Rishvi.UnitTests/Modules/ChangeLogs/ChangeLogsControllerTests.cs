using Microsoft.AspNetCore.Mvc;

using Rishvi.Modules.ChangeLog.Controllers;
using Rishvi.Modules.ChangeLog.Models.DTO;
using Rishvi.Modules.ChangeLog.Services;
using Rishvi.Modules.Core.Content;

namespace Rishvi.UnitTests.Modules.ChangeLogs;

public class ChangeLogsControllerTests : BaseControllerTests
{
    private readonly ChangeLogsController _controller;
    private readonly Mock<IChangeLogService> _mockChangeLogService;
    
    public ChangeLogsControllerTests()
    {
        _mockChangeLogService = new Mock<IChangeLogService>();
        _controller = new ChangeLogsController(_mockChangeLogService.Object)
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
        var filterDto = new ChangeLogFilterDto
        { 
                Id = Guid.NewGuid(),
                VersionId = Guid.NewGuid(),
                ChangeLogDescription = "Initial release",
                CreatedById = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                UpdatedById = Guid.NewGuid(),
                UpdatedAt = DateTime.UtcNow,
                PublishedById = Guid.NewGuid(),
                PublishedAt = DateTime.UtcNow
        };

        var expectedChangeLogs = new List<ChangeLogDto>
        {
            new ChangeLogDto
            {
                Id = Guid.NewGuid(),
                VersionId = Guid.NewGuid(),
                VersionNumber = "v1.0.0",
                ChangeLogDescription = "Initial release",
                CreatedBy = "Admin",
                CreatedById = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = expectedChangeLogs
        };

        _mockChangeLogService
            .Setup(s => s.GetChangeLogsAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var response = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
        Assert.Equal("Success", result.Message);

        var actualData = Assert.IsType<List<ChangeLogDto>>(result.Data);
        Assert.Single(actualData); // assuming 1 entry in mock
        Assert.Equal(expectedChangeLogs[0].ChangeLogDescription, actualData[0].ChangeLogDescription);
    }
    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new Rishvi.Modules.ChangeLog.Models.ChangeLogs
        {
            Id = testId,
            VersionId = Guid.NewGuid(),
            ChangeLogDescription = "Initial version",
            CreatedById = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedById = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            PublishedById = Guid.NewGuid(),
            PublishedAt = DateTime.UtcNow
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockChangeLogService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<Rishvi.Modules.ChangeLog.Models.ChangeLogs>(actualResult.Data);

        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.VersionId, actualDto.VersionId);
        Assert.Equal(expectedDto.ChangeLogDescription, actualDto.ChangeLogDescription);
        Assert.Equal(expectedDto.CreatedById, actualDto.CreatedById);
        Assert.Equal(expectedDto.PublishedById, actualDto.PublishedById);
    }

    #endregion GetById
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new Rishvi.Modules.ChangeLog.Models.ChangeLogs
        {
            Id = Guid.NewGuid(),
            VersionId = Guid.NewGuid(),
            ChangeLogDescription = "Updated changelog description"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = Messages.RecordSaved,
            Data = dto.Id
        };

        _mockChangeLogService
            .Setup(s => s.EditAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);
    
        Assert.True(actualResult.Success);
        Assert.Equal(Messages.RecordSaved, actualResult.Message);
        Assert.Equal(dto.Id, actualResult.Data);
    }

    #endregion Put (Update)
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var idsDto = new IdsDto { Ids = ids };

        var expectedResult = new Result
        {
            Success = true,
            Message = Messages.RecordDelete,
            Data = ids.Count
        };

        _mockChangeLogService
            .Setup(s => s.DeleteAsync(ids))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(Messages.RecordDelete, actualResult.Message);
        Assert.Equal(ids.Count, actualResult.Data);
    }

    #endregion Delete
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new Rishvi.Modules.ChangeLog.Models.ChangeLogs
        {
            VersionId = Guid.NewGuid(),
            ChangeLogDescription = "Initial change log"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = Messages.RecordSaved
        };

        _mockChangeLogService
            .Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal(Messages.RecordSaved, response.Message);
    }

    #endregion Post (Create)
    
    
}
