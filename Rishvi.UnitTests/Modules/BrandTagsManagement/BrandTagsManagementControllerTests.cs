using Rishvi.Modules.BrandTagsManagement.Api;
using Rishvi.Modules.BrandTagsManagement.Models.DTOs;
using Rishvi.Modules.BrandTagsManagement.Services;


namespace Rishvi.UnitTests.Modules.BrandTagsManagement;

public class BrandTagsManagementControllerTests : BaseControllerTests
{
    private readonly BrandTagsManagementController _controller;
    private readonly Mock<IBrandTagsAdminService> _mockBrandTagsAdminService;
    
    public BrandTagsManagementControllerTests()
    {
        _mockBrandTagsAdminService = new Mock<IBrandTagsAdminService>();
        _controller = new BrandTagsManagementController(_mockBrandTagsAdminService.Object)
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
        var filterDto = new BrandTagsFilterDto {};
        var brandTags = new List<BrandTagsListDto>()
        {
            new BrandTagsListDto()
            {
                Id = Guid.NewGuid(),
                BrandName = "Test",
                Tags = "Test",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow,
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = brandTags };

        _mockBrandTagsAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<BrandTagsListDto>)!).Count, ((response.Data as List<BrandTagsListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new BrandTagsEditDto
        {
            Id = testId,
            BrandId = Guid.NewGuid(),
            BrandName = "Test",
            TagsId = "Tesqsdadadt",
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockBrandTagsAdminService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<BrandTagsEditDto>(actualResult.Data);
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.BrandId, actualDto.BrandId);
        Assert.Equal(expectedDto.BrandName, actualDto.BrandName);
    }

    #endregion GetById
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new BrandTagsCreateDto
        {
            BrandId = Guid.NewGuid(),
            BrandName = "New BrandName",
            TagsId = "New TagsId"
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockBrandTagsAdminService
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
        var dto = new BrandTagsEditDto
        {
            Id = Guid.NewGuid(), 
            BrandId = Guid.NewGuid(),
            BrandName = "Updated Reason",
            TagsId = "Updated TagsId"
            
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockBrandTagsAdminService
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

        _mockBrandTagsAdminService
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
    
    #region GetBrands

    [Fact]
    public async Task GivenGetBrands_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<BrandTagsListDto> brand = [
            new()
            {
                Id = Guid.NewGuid(), 
                BrandName = "levies",
                Tags = "levies",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
                
            }
        ];

        var expectedResult = new Result { Success = true, Data = brand };

        _mockBrandTagsAdminService
            .Setup(s => s.GetAllBrand())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetBrands();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(brand.Count, ((List<BrandTagsListDto>)response.Data!).Count);
    }

    #endregion GetBrands
    
    #region getBrandTagsById

    [Fact]
    public async Task GivengetBrandTagsById_WhenGetBrandTagsById_ThenReturnsExpectedTags()
    {
        // Arrange
        var brandId = Guid.NewGuid();
        var expectedTags = new List<string> { "Tag1", "Tag2", "Tag3" };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedTags
        };

        _mockBrandTagsAdminService
            .Setup(s => s.GetTagsByBrandId(brandId))
            .ReturnsAsync(expectedTags);

        // Act
        var result = await _controller.getBrandTagsById(brandId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualTags = Assert.IsType<List<string>>(actualResult.Data);
        Assert.Equal(expectedTags.Count, actualTags.Count);
        Assert.Contains("Tag1", actualTags);
        Assert.Contains("Tag2", actualTags);
        Assert.Contains("Tag3", actualTags);
    }

    #endregion getBrandTagsById
}
