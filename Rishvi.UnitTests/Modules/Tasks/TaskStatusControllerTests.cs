using Rishvi.Modules.Tasks.Controllers;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

using TaskStatus = Rishvi.Modules.Tasks.Models.TaskStatus;

namespace Rishvi.UnitTests.Modules.Tasks;

public class TaskStatusControllerTests : BaseControllerTests
{
    private readonly TaskStatusController _controller;
    private readonly Mock<ITaskStatusService> _mockTaskStatusService;
    
    public TaskStatusControllerTests()
    {
        _mockTaskStatusService = new Mock<ITaskStatusService>();
        _controller = new TaskStatusController(_mockTaskStatusService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    #region Get
    [Fact]
    public async Task Get_WithFilter_ReturnsSuccessResult()
    {
        // Arrange
        var filterDto = new TaskStatusFilterDto();
        var expected = new Result { Success = true, Data = new List<TaskStatusDto>() };

        _mockTaskStatusService
            .Setup(service => service.GetTaskStatusAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion Get

    #region GetById
    [Fact]
    public async Task Get_ById_ReturnsCorrectTaskStatus()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Result { Success = true, Data = new TaskStatusDto { Id = id } };

        _mockTaskStatusService
            .Setup(service => service.ByIdAsync(id))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Get(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(id, ((TaskStatusDto)response.Data).Id);
    }
    #endregion GetById

    #region Post
    [Fact]
    public async Task Post_ValidTaskStatus_ReturnsSuccess()
    {
        // Arrange
        var dto = new TaskStatus { TaskStatusName = "In Progress" };
        var expected = new Result { Success = true };

        _mockTaskStatusService
            .Setup(service => service.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion Post

    #region Put
    [Fact]
    public async Task Put_ValidTaskStatus_ReturnsSuccess()
    {
        // Arrange
        var dto = new TaskStatus { Id = Guid.NewGuid(), TaskStatusName = "Completed" };
        var expected = new Result { Success = true };

        _mockTaskStatusService
            .Setup(service => service.EditAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion Put

    #region Delete
    [Fact]
    public async Task Delete_ValidIds_ReturnsSuccess()
    {
        // Arrange
        var dto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid() } };
        var expected = new Result { Success = true };

        _mockTaskStatusService
            .Setup(service => service.DeleteAsync(dto.Ids))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Delete(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion Delete
    
    
}
