using Rishvi.Modules.BrandLookupPercentages.Api;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;

namespace Rishvi.UnitTests.Modules.BrandLookupPercentages;

public class BrandLookupPercentagesControllerTests : BaseControllerTests
{
    private readonly BrandLookupPercentagesController _controller;
    private readonly Mock<IBrandLookupPercentageService> _mockBrandLookupPercentagesService;

    public BrandLookupPercentagesControllerTests()
    {
        _mockBrandLookupPercentagesService = new Mock<IBrandLookupPercentageService>();
        _controller = new BrandLookupPercentagesController(
            _mockBrandLookupPercentagesService.Object
        )
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }
    
    #region Get
    [Fact]
    public async Task GivenGet_WhenValidData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new BrandLookupPercentageFilterDto {};
        var brandLookupPercentages = new List<BrandLookupPercentageListDto>()
        {
            new BrandLookupPercentageListDto()
            {
                Id = Guid.NewGuid(),
                BrandId = Guid.NewGuid(),
                BrandName = "Test Brand",
                Percentage = 10,
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = brandLookupPercentages };

        _mockBrandLookupPercentagesService
            .Setup(s => s.ListAsync(filterDto))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<BrandLookupPercentageListDto>)!).Count, ((response.Data as List<BrandLookupPercentageListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenReasonExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var brandLookupPercentageId = Guid.NewGuid();
        var brandLookupPercentage = new BrandLookupPercentageEditDto()
        {
            Id = brandLookupPercentageId, 
            BrandId = Guid.NewGuid(),
            Percentage = 10
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = brandLookupPercentage };

        _mockBrandLookupPercentagesService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(brandLookupPercentage.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as BrandLookupPercentageEditDto)!), ((response.Data as BrandLookupPercentageEditDto)!));
    }
    #endregion GetById
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new BrandLookupPercentageCreateDto
        {
            BrandId = Guid.NewGuid(),
            Percentage = 10
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockBrandLookupPercentagesService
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
        var dto = new BrandLookupPercentageEditDto
        {
            Id = Guid.NewGuid(), 
            BrandId = Guid.NewGuid(),
            Percentage = 10
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockBrandLookupPercentagesService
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

        _mockBrandLookupPercentagesService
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
