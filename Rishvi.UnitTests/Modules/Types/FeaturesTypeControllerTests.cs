using Rishvi.Modules.Core.Content;
using Rishvi.Modules.Types.Api;
using Rishvi.Modules.Types.Models.DTOs;
using Rishvi.Modules.Types.Services;

namespace Rishvi.UnitTests.Modules.Types;

public class FeaturesTypeControllerTests : BaseControllerTests
{
    private readonly FeaturesTypeController _controller;
    private readonly Mock<IFeaturesTypeService> _mockFeaturesTypeService;
    
    public FeaturesTypeControllerTests()
    {
        _mockFeaturesTypeService = new Mock<IFeaturesTypeService>();
        _controller = new FeaturesTypeController(_mockFeaturesTypeService.Object)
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
        var filterDto = new FeaturesTypeFilterDto {};
        var fabricsFitsTypes = new List<FeaturesTypeListDto>()
        {
            new FeaturesTypeListDto()
            {
                Id = Guid.NewGuid(),
                GenderId = Guid.NewGuid(),
                GenderText = "Boys",
                CategoryId = Guid.NewGuid(),
                CategoryName = "Category 1",
                EbayCategoryId = Guid.NewGuid(),
                EbayCategoryName = "Ebay Category 1",
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = fabricsFitsTypes };

        _mockFeaturesTypeService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<FeaturesTypeListDto>)!).Count, ((response.Data as List<FeaturesTypeListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenReasonExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var fabricsFitsTypeId = Guid.NewGuid();
        var fabricsFitsType = new FeaturesTypeEditDto()
        {
            Id = fabricsFitsTypeId, 
            GenderId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            EbayCategoryId = Guid.NewGuid(), 
            FeatureName= "Fit Type 1"
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = fabricsFitsType };

        _mockFeaturesTypeService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(fabricsFitsType.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as FeaturesTypeEditDto)!), ((response.Data as FeaturesTypeEditDto)!));
    }
    #endregion GetById
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new FeaturesTypeCreateDto
        {
            GenderId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            EbayCategoryId = Guid.NewGuid(),
            FeatureName = "Fit Type 1",
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockFeaturesTypeService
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
        var dto = new FeaturesTypeEditDto()
        {
            Id = Guid.NewGuid(), 
            GenderId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            EbayCategoryId = Guid.NewGuid(),
            FeatureName = "Fit Type 1",
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockFeaturesTypeService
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

        _mockFeaturesTypeService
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
    
    [Fact]
    public async Task GivenEditDelete_WhenIdOrDeleteIdIsEmpty_ThenReturnsValidationError()
    {
        // Arrange
        var id = Guid.Empty;
        var deleteId = Guid.NewGuid();

        var expectedResult = new Result
        {
            Success = false,
            Message = Messages.SelectAtLeastOneItemFromList,
            Data = null
        };  

        _mockFeaturesTypeService
            .Setup(s => s.EditDeleteAsync(id, deleteId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(id, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.False(response.Success);
        Assert.Equal(Messages.SelectAtLeastOneItemFromList, response.Message);
    }
    #endregion Delete

    #region GetAllActiveFeaturesByCategoryAndEbayCategory

    [Fact]
    public async Task GivenValidDto_WhenGetAllActiveFeaturesByCategoryAndEbayCategoryCalled_ThenReturnsExpectedData()
    {
        // Arrange
        var dto = new GetFeaturesTypeDto
        {
            CategoryId = Guid.NewGuid(),
            EbayCategoryId = Guid.NewGuid(),
            GenderId = Guid.NewGuid()
        };

        var expectedList = new List<IdNameDto>
        {
            new IdNameDto { Id = Guid.NewGuid(), Name = "Slim Fit" },
            new IdNameDto { Id = Guid.NewGuid(), Name = "Regular Fit" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedList
        };

        _mockFeaturesTypeService
            .Setup(service => service.GetAllActiveFeaturesByCategoryAndEbayCategory(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllActiveFeaturesByCategoryAndEbayCategory(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Data, actualResult.Data);
        _mockFeaturesTypeService.Verify(service =>
            service.GetAllActiveFeaturesByCategoryAndEbayCategory(dto), Times.Once);
    }

    #endregion GetAllActiveFeaturesByCategoryAndEbayCategory
}
