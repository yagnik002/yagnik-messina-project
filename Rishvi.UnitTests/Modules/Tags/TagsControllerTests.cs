using Rishvi.Modules.Tags.Api;
using Rishvi.Modules.Tags.Models.DTOs;
using Rishvi.Modules.Tags.Services;

namespace Rishvi.UnitTests.Modules.Tags;

public class TagsControllerTests : BaseControllerTests
{
    private readonly TagsController _controller;
    private readonly Mock<ITagsAdminService> _mockTagsAdminService;
    
    public TagsControllerTests()
    {
        _mockTagsAdminService = new Mock<ITagsAdminService>();
        _controller = new TagsController(_mockTagsAdminService.Object)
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
        var filterDto = new TagsFilterDto {};
        var tags = new List<TagsListDto>()
        {
            new TagsListDto()
            {
                Id = Guid.NewGuid(),
                TagsName = "Test",
                CreatedAt =  DateTime.UtcNow,
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin"
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = tags };

        _mockTagsAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<TagsListDto>)!).Count, ((response.Data as List<TagsListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenTagExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var tagId = Guid.NewGuid();
        var tag = new TagsEditDto()
        {
            Id = tagId, 
            TagsName = "Test",
            IsActive = true
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = tag };

        _mockTagsAdminService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(tag.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as TagsEditDto)!), ((response.Data as TagsEditDto)!));
    }
    #endregion GetById
    
    #region GetSearch

    [Fact]
    public async Task GivenSearch_WhenValidTerm_ThenReturnsSuccessResponse()
    {
        var searchTerm = "Tag1";
        var expectedData = new List<TagsListDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                TagsName = "Tag1",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockTagsAdminService
            .Setup(s => s.SearchAsync(searchTerm))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get(searchTerm);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<TagsListDto>)response.Data!).Count);
    }

    #endregion GetSearch
    
    #region GetTagsKeyValue

    [Fact]
    public async Task GivenGetTagsKeyValue_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        List<TagsListDto> tags = [new()
        {
            Id = Guid.NewGuid(),
            TagsName = "Tag1",
            CreatedById = Guid.NewGuid(),
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
            
        }];

        var expectedResult = new Result { Success = true, Data = tags };

        _mockTagsAdminService
            .Setup(s => s.GetTagsKeyValue(It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetTagsKeyValue();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(tags.Count, ((List<TagsListDto>)response.Data!).Count);
    }

    #endregion GetTagsKeyValue
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new TagsCreateDto { TagsName = "New Tags" };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockTagsAdminService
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
        var dto = new TagsEditDto
        {
            Id = Guid.NewGuid(), TagsName = "Updated Tags"
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockTagsAdminService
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

        _mockTagsAdminService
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
