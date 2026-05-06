using Rishvi.Modules.Reasons.Api;
using Rishvi.Modules.Reasons.Models.DTOs;
using Rishvi.Modules.Reasons.Services;

namespace Rishvi.UnitTests.Modules.Reasons;

public class ReasonsControllerTests : BaseControllerTests
{
    private readonly ReasonsController _controller;
    private readonly Mock<IReasonsService> _mockReasonsService;
    
    public ReasonsControllerTests()
    {
        _mockReasonsService = new Mock<IReasonsService>();
        _controller = new ReasonsController(_mockReasonsService.Object)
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
        var filterDto = new ReasonsFilterDto {};
        var reasons = new List<ReasonsListDto>()
        {
            new ReasonsListDto()
            {
                Id = Guid.NewGuid(),
                Reason = "Test"
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = reasons };

        _mockReasonsService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<ReasonsListDto>)!).Count, ((response.Data as List<ReasonsListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenReasonExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var reasonId = Guid.NewGuid();
        var reason = new ReasonsGetByIdDto() { Id = reasonId, Reason = "Test" };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = reason };

        _mockReasonsService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetById(reason.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as ReasonsGetByIdDto)!), ((response.Data as ReasonsGetByIdDto)!));
    }
    #endregion GetById
    
    #region GetAllReasons

    [Fact]
    public async Task GivenGetAllReasons_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<ReasonsListDto> reasons = [new() { Id = Guid.NewGuid(), Reason = "Reason 1" }];

        var expectedResult = new Result { Success = true, Data = reasons };

        _mockReasonsService
            .Setup(s => s.GetAllReasonsAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllReasons();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(reasons.Count, ((List<ReasonsListDto>)response.Data!).Count);
    }

    #endregion GetAllReasons
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new ReasonsCreateDto { Reason = "New Reason" };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockReasonsService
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
        var dto = new ReasonsEditDto { Id = Guid.NewGuid(), Reason = "Updated Reason" };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockReasonsService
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

        _mockReasonsService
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
