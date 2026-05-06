using Rishvi.Modules.Core.Content;
using Rishvi.Modules.Sizes.Api;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.Sizes.Models.DTOs;
using Rishvi.Modules.Sizes.Services;

namespace Rishvi.UnitTests.Modules.Sizes;

public class SizesAdminControllerTests : BaseControllerTests
{
    
    private readonly SizesAdminController _controller;
    private readonly Mock<ISizeAdminService> _mockSizeAdminService;
    
    public SizesAdminControllerTests()
    {
        _mockSizeAdminService = new Mock<ISizeAdminService>();
        _controller = new SizesAdminController(_mockSizeAdminService.Object)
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
        var filterDto = new SizeFilterDto();

        var testId = Guid.NewGuid();
        var sizeList = new List<SizeListDto>
        {
            new SizeListDto
            {
                Id = testId,
                CategoryId = Guid.NewGuid(),
                CategoryName = "Shirts",
                GenderId = Guid.NewGuid(),
                GenderText = "Unisex",
                SizeName = "M",
                SizeTitle = "Medium",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = sizeList
        };

        _mockSizeAdminService
            .Setup(s => s.ListAsync(It.IsAny<SizeFilterDto>(), It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal("Success", actualResult.Message);

        var actualList = Assert.IsAssignableFrom<List<SizeListDto>>(actualResult.Data);
        Assert.Single(actualList);
        Assert.Equal(testId, actualList[0].Id);
        Assert.Equal("Medium", actualList[0].SizeTitle);
        Assert.Equal("M", actualList[0].SizeName);
        Assert.Equal("Shirts", actualList[0].CategoryName);
        Assert.Equal("Unisex", actualList[0].GenderText);
    }
    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new SizeEditDto
        {
            Id = testId,
            CategoryId = Guid.NewGuid(),
            GenderId = Guid.NewGuid(),
            SizeName = "M",
            SizeTitle = "Medium",
            IsActive = true
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockSizeAdminService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<SizeEditDto>(actualResult.Data);
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.SizeName, actualDto.SizeName);
        Assert.Equal(expectedDto.SizeTitle, actualDto.SizeTitle);
        Assert.Equal(expectedDto.CategoryId, actualDto.CategoryId);
        Assert.Equal(expectedDto.GenderId, actualDto.GenderId);
        Assert.Equal(expectedDto.IsActive, actualDto.IsActive);
    }

    #endregion GetById
    
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var createDto = new SizeCreateDto
        {
            CategoryId = Guid.NewGuid(),
            GenderId = Guid.NewGuid(),
            SizeName = "M",
            SizeTitle = "Medium"
        };

        var expectedId = Guid.NewGuid();

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully",
            Data = expectedId
        };

        _mockSizeAdminService
            .Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Record saved successfully", response.Message);
        Assert.Equal(expectedId, response.Data);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new SizeEditDto
        {
            Id = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            GenderId = Guid.NewGuid(),
            SizeName = "L",
            SizeTitle = "Large",
            IsActive = true
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully",
            Data = dto.Id
        };

        _mockSizeAdminService
            .Setup(s => s.EditAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Record saved successfully", response.Message);
        Assert.Equal(dto.Id, response.Data);
    }

    #endregion Put (Update) 
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() } };

        var expectedMessage = $"Total {idsDto.Ids.Count} record(s) has been deleted.";

        var expectedResult = new Result
        {
            Success = true,
            Message = expectedMessage,
            Data = true
        };

        _mockSizeAdminService
            .Setup(s => s.DeleteAsync(idsDto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedMessage, actualResult.Message);
        Assert.True((bool)actualResult.Data);
    }
    
    [Fact]
    public async Task GivenEditDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var deleteId = Guid.NewGuid();

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record assigned successfully.",
            Data = true
        };

        _mockSizeAdminService
            .Setup(s => s.EditDeleteAsync(id, deleteId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(id, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Record assigned successfully.", response.Message);
        Assert.True((bool)response.Data);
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

        _mockSizeAdminService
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

    [Fact]
    public async Task GivenEditDelete_WhenExceptionOccurs_ThenReturnsErrorWithFailureMessage()
    {
        // Arrange
        var id = Guid.NewGuid();
        var deleteId = Guid.NewGuid();

        var expectedResult = new Result
        {
            Success = false,
            Message = "Record failed to assign.",
            Data = false
        };

        _mockSizeAdminService
            .Setup(s => s.EditDeleteAsync(id, deleteId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(id, deleteId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.False(response.Success);
        Assert.Equal("Record failed to assign.", response.Message);
        Assert.False((bool)response.Data);
    }
    
    #endregion Delete
    
    
    #region GetGender
    [Fact]  
    public async Task GivenGetGender_WhenCalled_ThenReturnsOrderedGenderList()
    {
        // Arrange
        var genders = new List<IdNameIntDto> 
        {
            new IdNameIntDto { Id = (int)Gender.Mens, Name = "Mens" },
            new IdNameIntDto { Id = (int)Gender.Boys, Name = "Boys" },
            new IdNameIntDto { Id = (int)Gender.BabyGirls, Name = "Baby Girls" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = genders.OrderBy(g => g.Name).ToList()
        };

        _mockSizeAdminService
            .Setup(s => s.GetGenderAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.GetGender();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);

        var genderList = Assert.IsAssignableFrom<List<IdNameIntDto>>(actualResult.Data);
        Assert.Equal(3, genderList.Count);
        Assert.Equal("Baby Girls", genderList[0].Name); // Ordered check
    }
    #endregion GetGender
    
    
    #region GetAllActiveSizeByCategoryAndGender
    
    [Fact]
    public async Task GivenValidDto_WhenNoSizesFound_ThenReturnsEmptyList()
    {
        // Arrange
        var dto = new GetSizeDto
        {
            CategoryId = Guid.NewGuid(),
            GenderId = Guid.NewGuid()
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = new List<SizeActiveListDto>()
        };

        _mockSizeAdminService
            .Setup(s => s.GetAllActiveSizeByCategoryAndGender(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllActiveSizeByCategoryAndGender(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var returnedList = Assert.IsType<List<SizeActiveListDto>>(actualResult.Data);
        Assert.Empty(returnedList);
    }
    #endregion GetAllActiveSizeByCategoryAndGender
    
    #region GetAllSize

    [Fact]
    public async Task GivenGetAllSize_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var sizes = new List<SizeListDto>
        {
            new SizeListDto
            {
                Id = testId,
                CategoryId = Guid.NewGuid(),
                CategoryName = "Shirts",
                GenderId = Guid.NewGuid(),
                GenderText = "Mens",
                SizeName = "M",
                SizeTitle = "Medium",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = sizes
        };

        _mockSizeAdminService
            .Setup(s => s.GetAllSizesAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllSizes();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);

        var returnedList = Assert.IsAssignableFrom<List<SizeListDto>>(response.Data);
        Assert.Single(returnedList);
        Assert.Equal("M", returnedList[0].SizeName);
        Assert.Equal("Medium", returnedList[0].SizeTitle);
        Assert.Equal("Mens", returnedList[0].GenderText);
        Assert.Equal("Shirts", returnedList[0].CategoryName);
    }

    #endregion GetAllSize
    
    
}
