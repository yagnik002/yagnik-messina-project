
using Rishvi.Modules.Tasks.Controllers;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Models.DTOs;
using Rishvi.Modules.Tasks.Services;

using Version = Rishvi.Modules.Tasks.Models.Version;
namespace Rishvi.UnitTests.Modules.Tasks;

public class VersionControllerTests : BaseControllerTests
{
    private readonly VersionController _controller;
    private readonly Mock<IVersionService> _mockVersionService;
    
    public VersionControllerTests()
    {
        _mockVersionService = new Mock<IVersionService>();
        _controller = new VersionController(_mockVersionService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    #region Get
    [Fact]
    public async Task GetVersions_WithValidFilter_ReturnsSuccess()
    {
        // Arrange
        var filter = new VersionFilterDto();
        var expected = new Result { Success = true };

        _mockVersionService
            .Setup(service => service.GetVersionsAsync(filter, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Get(filter);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion Get
    
    #region GetbyId
    [Fact]
    public async Task Get_ById_ReturnsVersion()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Result { Success = true, Data = new VersionDto { Id = id } };

        _mockVersionService
            .Setup(service => service.ByIdAsync(id))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Get(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(id, ((VersionDto)response.Data).Id);
    }
    
    #endregion GetbyId
    
    #region Post

    [Fact]
    public async Task Post_ValidVersion_ReturnsSuccess()
    {
        // Arrange
        var version = new Version { VersionNumber = "v1.0" };
        var expected = new Result { Success = true };

        _mockVersionService
            .Setup(service => service.CreateAsync(version, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Post(version);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion Post
    

    #region Put

    [Fact]
    public async Task Put_ValidVersion_ReturnsSuccess()
    {
        // Arrange
        var version = new Version { Id = Guid.NewGuid(), VersionNumber = "v1.1" };
        var expected = new Result { Success = true };

        _mockVersionService
            .Setup(service => service.EditAsync(version, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Put(version);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion Put
    

    #region Delete

    [Fact]
    public async Task Delete_WithValidIds_ReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid() } };
        var expected = new Result { Success = true };

        _mockVersionService
            .Setup(service => service.DeleteAsync(idsDto.Ids))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }

    #endregion
    

    #region EditDeleteAsync

    [Fact]
    public async Task EditDelete_WithValidIds_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var deleteId = Guid.NewGuid();
        var expected = new Result { Success = true };

        _mockVersionService
            .Setup(service => service.EditDeleteAsync(id, deleteId))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.EditDeleteAsync(id, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
    }
    #endregion EditDeleteAsync
    
}
