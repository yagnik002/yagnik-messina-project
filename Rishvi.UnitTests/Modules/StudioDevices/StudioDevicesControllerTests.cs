using Rishvi.Modules.StudioDevices.Api;
using Rishvi.Modules.StudioDevices.Models.DTOs;
using Rishvi.Modules.StudioDevices.Services;

namespace Rishvi.UnitTests.Modules.StudioDevices;

public class StudioDevicesControllerTests : BaseControllerTests
{
    private readonly StudioDevicesController _controller;
    private readonly Mock<IStudioDevicesService> _mockStudioDevicesService;
    
    public StudioDevicesControllerTests()
    {
        _mockStudioDevicesService = new Mock<IStudioDevicesService>();
        _controller = new StudioDevicesController(_mockStudioDevicesService.Object)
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
        var filterDto = new StudioDevicesFilterDto {};
        var studioDevices = new List<StudioDevicesListDto>()
        {
            new StudioDevicesListDto()
            {
                Id = Guid.NewGuid(),
                StudioId = Guid.NewGuid(),
                StudioName = "Studio A",
                DeviceId = Guid.NewGuid(),
                DeviceName = "Device A",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "User A",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = studioDevices };

        _mockStudioDevicesService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<StudioDevicesListDto>)!).Count, ((response.Data as List<StudioDevicesListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenStudioDeviceExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var studioDeviceId = Guid.NewGuid();
        var studioDevice = new StudioDevicesGetByIdDto()
        {
            Id = studioDeviceId, 
            StudioId = Guid.NewGuid(),
            StudioName = "Studio A",
            DeviceId = Guid.NewGuid(),
            DeviceName = "Device A",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "User A",
            CreatedAt = DateTime.UtcNow
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = studioDevice };

        _mockStudioDevicesService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetById(studioDevice.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as StudioDevicesGetByIdDto)!), ((response.Data as StudioDevicesGetByIdDto)!));
    }
    #endregion GetById
    
    #region GetByDeviceId

    [Fact]
    public async Task GivenValidDeviceId_WhenStudioDeviceExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var deviceId = Guid.NewGuid().ToString(); // string as expected by the endpoint

        var studioDeviceDto = new StudioDevicesGetByIdDto
        {
            Id = Guid.NewGuid(),
            StudioId = Guid.NewGuid(),
            StudioName = "Studio A",
            DeviceId = Guid.NewGuid(),
            DeviceName = "Device A",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "User A",
            CreatedAt = DateTime.UtcNow
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = studioDeviceDto
        };

        _mockStudioDevicesService
            .Setup(s => s.ByDeviceIdAsync(deviceId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetByDeviceId(deviceId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actual = Assert.IsType<Result>(okResult.Value);

        Assert.True(actual.Success);
        Assert.Equal(expectedResult.Message, actual.Message);

        var actualDto = Assert.IsType<StudioDevicesGetByIdDto>(actual.Data);
        Assert.Equal(studioDeviceDto.Id, actualDto.Id);
        Assert.Equal(studioDeviceDto.DeviceName, actualDto.DeviceName);

        _mockStudioDevicesService.Verify(s => s.ByDeviceIdAsync(deviceId), Times.Once);
    }

    #endregion GetByDeviceId
    
    #region GetAllStudioDevices
    

    [Fact]
    public async Task GivenGetAllStudioDevices_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<StudioDevicesListDto> studioDevices = [new()
        {
            Id = Guid.NewGuid(),
            StudioId = Guid.NewGuid(),
            StudioName = "Studio A",
            DeviceId = Guid.NewGuid(),
            DeviceName = "Device A",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "User A",
            CreatedAt = DateTime.UtcNow
        }];

        var expectedResult = new Result { Success = true, Data = studioDevices };

        _mockStudioDevicesService
            .Setup(s => s.GetAllStudioDevicesAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllStudioDevices();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(studioDevices.Count, ((List<StudioDevicesListDto>)response.Data!).Count);
    }

    #endregion GetAllStudioDevices
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new StudioDevicesCreateDto
        {
            StudioId = Guid.NewGuid(),
            DeviceId = Guid.NewGuid()
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockStudioDevicesService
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
        var dto = new StudioDevicesEditDto
        {
            Id = Guid.NewGuid(), 
            StudioId = Guid.NewGuid(),
            DeviceId = Guid.NewGuid()
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockStudioDevicesService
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

        _mockStudioDevicesService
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
    
}
