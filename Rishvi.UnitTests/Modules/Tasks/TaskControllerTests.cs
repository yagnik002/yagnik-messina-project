using Rishvi.Modules.Tasks.Controllers;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;
using TaskModels = Rishvi.Modules.Tasks.Models.Task;
namespace Rishvi.UnitTests.Modules.Tasks;

public class TaskControllerTests : BaseControllerTests
{
    private readonly TaskController _controller;
    private readonly Mock<ITaskService> _mockTaskService;
    
    public TaskControllerTests()
    {
        _mockTaskService = new Mock<ITaskService>();
        _controller = new TaskController(_mockTaskService.Object)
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
        var filterDto = new TaskFilterDto();
        var tasks = new List<TaskDto>
        {
            new TaskDto { Id = Guid.NewGuid(), TaskTitle = "Test Task" }
        };
        var expectedResult = new Result { Success = true, Data = tasks };

        _mockTaskService
            .Setup(s => s.GetTasksAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get(filterDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Single((List<TaskDto>)response.Data);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GivenGetById_WhenTaskExists_ThenReturnsSuccessResponse()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskDto { Id = taskId, TaskTitle = "Test" };
        var expectedResult = new Result { Success = true, Data = task };

        _mockTaskService
            .Setup(s => s.ByIdAsync(taskId))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get(taskId);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(taskId, ((TaskDto)response.Data).Id);
    }

    #endregion

    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        var dto = new TaskModels { Id = Guid.NewGuid(), TaskTitle = "New Task" };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockTaskService
            .Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Post(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Created", response.Message);
    }

    #endregion

    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        var dto = new TaskModels { Id = Guid.NewGuid(), TaskTitle = "Updated Task" };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockTaskService
            .Setup(s => s.EditAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Put(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Updated", response.Message);
    }

    #endregion

    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        var idsDto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() } };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockTaskService
            .Setup(s => s.DeleteAsync(idsDto.Ids))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Delete(idsDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Deleted", response.Message);
    }

    #endregion
}
