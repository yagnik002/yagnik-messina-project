

using Rishvi.Modules.StudioFormKeyboardMappings.Api;
using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;
using Rishvi.Modules.StudioFormKeyboardMappings.Services;

namespace Rishvi.UnitTests.Modules.StudioFormKeyboardMappings;

public class StudioFormKeyboardMappingsControllerTests : BaseControllerTests
{
    private readonly StudioFormKeyboardMappingsController _controller;
    private readonly Mock<IStudioFormKeyboardMappingsService> _mockStudioFormKeyboardMappingsService;
    
    public StudioFormKeyboardMappingsControllerTests()
    {
        _mockStudioFormKeyboardMappingsService = new Mock<IStudioFormKeyboardMappingsService>();
        _controller = new StudioFormKeyboardMappingsController(_mockStudioFormKeyboardMappingsService.Object)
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
        var filterDto = new StudioFormKeyboardMappingFilterDto {};
        var studioFormKeyboardMappings = new List<StudioFormKeyboardMappingListDto>()
        {
            new StudioFormKeyboardMappingListDto()
            {
                Id = Guid.NewGuid(),
                KeyCombination = "Ctrl+S",
                StudioFormComponentId = Guid.NewGuid(),
                StudioFormComponentName = "Test Component",
                HtmlId = "Test Form",
                CreatedAt = DateTime.UtcNow,
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                UpdatedAt = DateTime.UtcNow.AddMinutes(5)
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = studioFormKeyboardMappings };

        _mockStudioFormKeyboardMappingsService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<StudioFormKeyboardMappingListDto>)!).Count, ((response.Data as List<StudioFormKeyboardMappingListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenStudioFormKeyboardMappingExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var studioFormKeyboardMapping = new StudioFormKeyboardMappingGetByIdDto()
        {
            Id = Guid.NewGuid(),
            KeyCombination = "Ctrl+S",
            StudioFormComponentId = Guid.NewGuid(),
            StudioFormComponentName = "Test Component",
            CreatedAt = DateTime.UtcNow,
            CreatedById = Guid.NewGuid(),
            CreatedBy = "Admin",
            UpdatedAt = DateTime.UtcNow.AddMinutes(5)
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = studioFormKeyboardMapping };

        _mockStudioFormKeyboardMappingsService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(studioFormKeyboardMapping.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as StudioFormKeyboardMappingGetByIdDto)!), ((response.Data as StudioFormKeyboardMappingGetByIdDto)!));
    }
    #endregion GetById
    
    #region GetAllStudioFormComponent

    [Fact]
    public async Task GivenGetAllStudioFormComponent_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<StudioFormComponentListDto> studioFormComponentLists = [new()
        {
            Id = Guid.NewGuid(),
            StudioFormComponentName = "Test Component",
            HtmlId = "Test Form",
            CreatedAt = DateTime.UtcNow,
            CreatedById = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow.AddMinutes(5)
        }];

        var expectedResult = new Result { Success = true, Data = studioFormComponentLists };

        _mockStudioFormKeyboardMappingsService
            .Setup(s => s.GetAllStudioFormComponentsAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllStudioFormComponent();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(studioFormComponentLists.Count, ((List<StudioFormComponentListDto>)response.Data!).Count);
    }

    #endregion GetAllStudioFormComponent
    
    
    #region GetAllStudioFormKeyboardMapping

    [Fact]
    public async Task GivenGetAllStudioFormKeyboardMapping_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<StudioFormKeyboardMappingListDto> studioFormKeyboardMappings = [new()
        {
            Id = Guid.NewGuid(),
            KeyCombination = "Ctrl+S",
            StudioFormComponentId = Guid.NewGuid(),
            StudioFormComponentName = "Test Component",
            HtmlId = "Test Form",
            CreatedAt = DateTime.UtcNow,
            CreatedById = Guid.NewGuid(),
            CreatedBy = "Admin",
            UpdatedAt = DateTime.UtcNow.AddMinutes(5)
        }];

        var expectedResult = new Result { Success = true, Data = studioFormKeyboardMappings };

        _mockStudioFormKeyboardMappingsService
            .Setup(s => s.GetAllStudioFormKeyboardMappingsAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllStudioFormKeyboardMapping();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(studioFormKeyboardMappings.Count, ((List<StudioFormKeyboardMappingListDto>)response.Data!).Count);
    }

    #endregion GetAllStudioFormKeyboardMapping
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new CreateStudioFormKeyboardMappingRequest
        {
            KeyCombination = "Ctrl+S",
            StudioFormComponentId = Guid.NewGuid()
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockStudioFormKeyboardMappingsService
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
        var dto = new UpdateStudioFormKeyboardMappingRequest
        {
            Id = Guid.NewGuid(), 
            KeyCombination = "Ctrl+S",
            StudioFormComponentId = Guid.NewGuid()
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockStudioFormKeyboardMappingsService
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

        _mockStudioFormKeyboardMappingsService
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
