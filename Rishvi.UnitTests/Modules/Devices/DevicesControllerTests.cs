using Rishvi.Modules.Devices.Api;
using Rishvi.Modules.Devices.Models.DTOs;
using Rishvi.Modules.Devices.Services;

namespace Rishvi.UnitTests.Modules.Devices;

public class DevicesControllerTests : BaseControllerTests
{
    private readonly DevicesController _controller;
    private readonly Mock<IDevicesService> _mockDevicesService;
    
    public DevicesControllerTests()
    {
        _mockDevicesService = new Mock<IDevicesService>();
        _controller = new DevicesController(_mockDevicesService.Object)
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
        var filterDto = new DevicesFilterDto {};
        var devices = new List<DevicesListDto>()
        {
            new DevicesListDto()
            {
                Id = Guid.NewGuid(),
                DeviceId = "Test",
                CreatedById= Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = devices };

        _mockDevicesService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<DevicesListDto>)!).Count, ((response.Data as List<DevicesListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenDeviceExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new DevicesGetByIdDto()
        {
            Id = deviceId, 
            DeviceId = "Test",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = device };

        _mockDevicesService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetById(device.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as DevicesGetByIdDto)!), ((response.Data as DevicesGetByIdDto)!));
    }
    #endregion GetById
    #region GetAllDevices

    [Fact]
    public async Task GivenGetAllDevices_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<DevicesListDto> devices = [new()
        {
            Id = Guid.NewGuid(),
            DeviceId = "Test",
            CreatedById= Guid.NewGuid(),
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
        }];

        var expectedResult = new Result { Success = true, Data = devices };

        _mockDevicesService
            .Setup(s => s.GetAllDevicesAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllDevices();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(devices.Count, ((List<DevicesListDto>)response.Data!).Count);
    }

    #endregion GetAllDevices
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new DevicesCreateDto { DeviceId = "New Device 1" };
        
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockDevicesService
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
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockDevicesService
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
