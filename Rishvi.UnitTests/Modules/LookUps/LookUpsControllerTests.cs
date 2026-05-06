using Microsoft.Extensions.Caching.Memory;
using Rishvi.Modules.Core.Content;
using Rishvi.Modules.LookUps.Api;
using Rishvi.Modules.LookUps.Models.DTOs;
using Rishvi.Modules.LookUps.Services;

namespace Rishvi.UnitTests.Modules.LookUps;

public class LookUpsControllerTests : BaseControllerTests
{
    private readonly LookUpsController _controller;
    private readonly Mock<ILookUpService> _mockLookUpService;
    private readonly Mock<IMemoryCache> _memoryCache;


    public LookUpsControllerTests()
    {
        _mockLookUpService = new Mock<ILookUpService>();
        _memoryCache = new Mock<IMemoryCache>();

        _controller = new LookUpsController(
            _mockLookUpService.Object,
            _memoryCache.Object
        )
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
        var filterDto = new LookUpFilterDto {};
        var lookUp = new List<LookUpListDto>()
        {
            new LookUpListDto()
            {
                Id = Guid.NewGuid(),
                LookUpMasterId = 1,
                Name = "Shirts",
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = lookUp };

        _mockLookUpService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<LookUpListDto>)!).Count, ((response.Data as List<LookUpListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new LookUpEditDto
        {
            Id = testId,
            LookUpMasterId = 1,
            BrandName = "Medium",
  
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = expectedDto
        };

        _mockLookUpService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<LookUpEditDto>(actualResult.Data);
        Assert.Equal(expectedDto.Id, actualDto.Id);
        Assert.Equal(expectedDto.LookUpMasterId, actualDto.LookUpMasterId);
        Assert.Equal(expectedDto.BrandName, actualDto.BrandName);
        
    }

    #endregion GetById
    
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var createDto = new LookUpCreateDto
        {
            CreatedById = Guid.NewGuid(),
            LookUpMasterId = 1,
            BrandName = "levis"
        };
        
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockLookUpService
            .Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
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
        var dto = new LookUpEditDto
        {
            Id = Guid.NewGuid(),
            LookUpMasterId = 1,
            BrandName = "Levis"
        };
        
        var expectedResult = new Result { Success = true, Message = "Updated" };
        
        _mockLookUpService
            .Setup(s => s.EditAsync(It.IsAny<LookUpEditDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);
        
        Assert.True(response.Success);
        Assert.Equal("Updated", response.Message);
    }

    #endregion Put (Update)
    
    #region Delete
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
        
        _mockLookUpService
            .Setup(s => s.EditDeleteAsync(It.IsAny<LookUpEditDeleteDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(new LookUpEditDeleteDto { Id = id, DeleteId = deleteId });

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

        _mockLookUpService
            .Setup(s => s.EditDeleteAsync(It.IsAny<LookUpEditDeleteDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(new LookUpEditDeleteDto { Id = id, DeleteId = deleteId });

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
        
        _mockLookUpService
            .Setup(s => s.EditDeleteAsync(It.IsAny<LookUpEditDeleteDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.EditDeleteAsync(new LookUpEditDeleteDto { Id = id, DeleteId = deleteId });

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.False(response.Success);
        Assert.Equal("Record failed to assign.", response.Message);
        Assert.False((bool)response.Data);
    }
    
    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };

        var expectedMessage = $"Total {idsDto.Ids.Count} record(s) has been deleted.";

        var expectedResult = new Result
        {
            Success = true,
            Message = expectedMessage,
            Data = true
        };
        
        _mockLookUpService
            .Setup(s => s.DeleteAsync(It.IsAny<IdsDto>()))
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
    public async Task GivenDelete_WhenIdsAreEmpty_ThenReturnsValidationError()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = new List<Guid>() };

        var expectedResult = new Result
        {
            Success = false,
            Message = Messages.SelectAtLeastOneItemFromList,
            Data = null
        };

        _mockLookUpService
            .Setup(s => s.DeleteAsync(It.IsAny<IdsDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.False(response.Success);
        Assert.Equal(Messages.SelectAtLeastOneItemFromList, response.Message);
    }
    [Fact]
    public async Task GivenDelete_WhenDeleteFails_ThenReturnsFailureMessage()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid()] };
        
        var expectedResult = new Result
        {
            Success = false,
            Message = "Record(s) not deleted due to dependency.",
            Data = false
        };
        
        _mockLookUpService
            .Setup(s => s.DeleteAsync(It.IsAny<IdsDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.False(actualResult.Success);
        Assert.Equal("Record(s) not deleted due to dependency.", actualResult.Message);
        Assert.False((bool)actualResult.Data);
    }
    #endregion Delete
    
    
    
    #region GetAllLookUpMaster

    [Fact]
    public async Task GivenGetAllLookUpMaster_WhenCalled_ReturnsSuccessWithLookUpMasters()
    {
        // Arrange
        List<IdNameIntDto> lookUpMasters =
        [
            new IdNameIntDto { Id = 1, Name = "Gender" },
            new IdNameIntDto { Id = 2, Name = "Category" }
        ];

        var expectedResult = new Result
        {
            Success = true,
            Data = lookUpMasters
        };

        _mockLookUpService
            .Setup(s => s.GetAllLookUpMaster())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetAllLookUpMaster();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        var data = Assert.IsAssignableFrom<List<IdNameIntDto>>(response.Data);
        Assert.Equal(2, data.Count);
        Assert.Equal("Gender", data[0].Name);
        Assert.Equal("Category", data[1].Name);
    }

    #endregion GetAllLookUpMaster
    
    
    #region GetLookUpForDropdown

    [Fact]
    public async Task GivenGetLookUpForDropdown_WhenCalled_ReturnsSuccessWithLookUpData()
    {
        // Arrange
        var lookUpMasterId = 1;
        var lookUpList = new List<IdNameDto>
        {
            new IdNameDto { Id = Guid.NewGuid(), Name = "Brand 1" },
            new IdNameDto { Id = Guid.NewGuid(), Name = "Brand 2" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = lookUpList
        };
        
        _mockLookUpService
            .Setup(s => s.GetLookUpForDropdown(lookUpMasterId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetLookUpForDropdown(lookUpMasterId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        var data = Assert.IsAssignableFrom<List<IdNameDto>>(response.Data);
        Assert.Equal(2, data.Count);
        Assert.Equal("Brand 1", data[0].Name);
        Assert.Equal("Brand 2", data[1].Name);
    }

    #endregion GetLookUpForDropdown
    
    #region GetStudioLookUpForDropdown

    [Fact]
    public async Task GivenGetStudioLookUpForDropdown_WhenCalled_ReturnsSuccessWithLookUpData()
    {
        // Arrange
        var lookUpMasterId = 1; 
        var lookUpList = new List<IdNameDto>
        {
            new IdNameDto { Id = Guid.NewGuid(), Name = "Brand 1" },
            new IdNameDto { Id = Guid.NewGuid(), Name = "Brand 2" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = lookUpList
        };

        
        _mockLookUpService
            .Setup(s => s.GetStudioLookUpForDropdown(lookUpMasterId))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetStudioLookUpForDropdown(lookUpMasterId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        var data = Assert.IsAssignableFrom<List<IdNameDto>>(response.Data);
        Assert.Equal(2, data.Count);
        Assert.Equal("Brand 1", data[0].Name);
        Assert.Equal("Brand 2", data[1].Name);
    }

    #endregion GetStudioLookUpForDropdown
    
}
