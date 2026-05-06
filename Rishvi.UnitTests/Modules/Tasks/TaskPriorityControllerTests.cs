
using Rishvi.Modules.Tasks.Controllers;
using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

using Task = System.Threading.Tasks.Task;


namespace Rishvi.UnitTests.Modules.Tasks;

public class TaskPriorityControllerTests : BaseControllerTests
{
    private readonly TaskPriorityController _controller;
    private readonly Mock<ITaskPriorityService> _mockTaskPriorityService;
    
    public TaskPriorityControllerTests()
    {
        _mockTaskPriorityService = new Mock<ITaskPriorityService>();
        _controller = new TaskPriorityController(_mockTaskPriorityService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region Get

    [Fact]
    public async Task Get_FilteredList_ReturnsSuccess()
    {
        var dto = new TaskPriorityFilterDto();
        var expected = new Result { Success = true, Data = new List<TaskPriorityDto>() };

        _mockTaskPriorityService.Setup(s => s.GetTaskPriorityAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        var result = await _controller.Get(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion Get

    #region GetById
    [Fact]
    public async Task Get_ById_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        var expected = new Result { Success = true, Data = new TaskPriorityDto { Id = id } };

        _mockTaskPriorityService.Setup(s => s.ByIdAsync(id)).ReturnsAsync(expected);

        var result = await _controller.Get(id);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(id, ((TaskPriorityDto)response.Data).Id);
    }
    

    #endregion GetById
    
    #region Post
    [Fact]
    public async Task Post_CreatesTaskPriority_ReturnsSuccess()
    {
        var dto = new TaskPriority { TaskPriorityName = "High" };
        var expected = new Result { Success = true };

        _mockTaskPriorityService.Setup(s => s.CreateAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        var result = await _controller.Post(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion Post


    #region Put

    [Fact]
    public async Task Put_UpdatesTaskPriority_ReturnsSuccess()
    {
        var dto = new TaskPriority { Id = Guid.NewGuid(), TaskPriorityName = "Medium" };
        var expected = new Result { Success = true };

        _mockTaskPriorityService.Setup(s => s.EditAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        var result = await _controller.Put(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion Put

    #region Delete

    
    [Fact]
    public async Task Delete_RemovesTaskPriority_ReturnsSuccess()
    {
        var idsDto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid() } };
        var expected = new Result { Success = true };

        _mockTaskPriorityService.Setup(s => s.DeleteAsync(idsDto.Ids)).ReturnsAsync(expected);

        var result = await _controller.Delete(idsDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion Delete
    
}
