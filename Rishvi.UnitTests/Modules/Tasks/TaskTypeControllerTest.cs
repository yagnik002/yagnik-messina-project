using Rishvi.Modules.Tasks.Controllers;
using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

using Task = System.Threading.Tasks.Task;

namespace Rishvi.UnitTests.Modules.Tasks;

public class TaskTypeControllerTest : BaseControllerTests
{
    private readonly TaskTypeController _controller;
    private readonly Mock<ITaskTypeService> _mockTaskTypeService;
    
    public TaskTypeControllerTest()
    {
        _mockTaskTypeService = new Mock<ITaskTypeService>();
        _controller = new TaskTypeController(_mockTaskTypeService.Object)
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
        var filterDto = new TaskTypeFilterDto();
        var expected = new Result { Success = true };

        _mockTaskTypeService
            .Setup(service => service.GetTaskTypeAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion

    #region Get

    [Fact]
    public async Task Get_ById_ReturnsCorrectTaskType()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Result { Success = true, Data = new TaskTypeDto { Id = id } };

        _mockTaskTypeService
            .Setup(service => service.ByIdAsync(id))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Get(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(id, ((TaskTypeDto)response.Data).Id);
    }


    #endregion Get


    #region Post

    [Fact]
    public async Task Post_ValidTaskType_ReturnsSuccess()
    {
        // Arrange
        var dto = new TaskType { TaskTypeName = "Feature" };
        var expected = new Result { Success = true };

        _mockTaskTypeService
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
    public async Task Put_ValidTaskType_ReturnsSuccess()
    {
        // Arrange
        var dto = new TaskType { Id = Guid.NewGuid(), TaskTypeName = "Bug" };
        var expected = new Result { Success = true };

        _mockTaskTypeService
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

        _mockTaskTypeService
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
