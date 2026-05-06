using Rishvi.Modules.DescriptionLabels.Api;
using Rishvi.Modules.DescriptionLabels.Models.DTOs;
using Rishvi.Modules.DescriptionLabels.Services;

namespace Rishvi.UnitTests.Modules.DescriptionLabel;

public class DescriptionLabelControllerTests : BaseControllerTests
{
    private readonly DescriptionLabelController _controller;
    private readonly Mock<IDescriptionLabelAdminService> _mockDescriptionLabelAdminService;

    public DescriptionLabelControllerTests()
    {
        _mockDescriptionLabelAdminService = new Mock<IDescriptionLabelAdminService>();
        _controller = new DescriptionLabelController(_mockDescriptionLabelAdminService.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = _httpContext }
        };
    }

    #region Get

    [Fact]
    public async Task GivenGetList_WhenValidFilter_ThenReturnsSuccessResponse()
    {
        var filterDto = new DescriptionLabelFilterDto();
        var expectedData = new List<DescriptionLabelListDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                DescriptionLabelName = "Label 1",
                Size = "Large",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockDescriptionLabelAdminService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get(filterDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<DescriptionLabelListDto>)response.Data!).Count);
    }

    #endregion Get

    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidId_ThenReturnsSuccessResponse()
    {
        var labelId = Guid.NewGuid();
        var expectedLabel = new DescriptionLabelEditDto
        {
            Id = labelId, DescriptionLabelName = "Label 1", SizeId = Guid.NewGuid(), IsActive = true
        };

        var expectedResult = new Result { Success = true, Data = expectedLabel };

        _mockDescriptionLabelAdminService
            .Setup(s => s.ByIdAsync(labelId))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get(labelId);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedLabel.Id, ((DescriptionLabelEditDto)response.Data!).Id);
    }

    #endregion GetById

    #region Get

    [Fact]
    public async Task GivenSearch_WhenValidTerm_ThenReturnsSuccessResponse()
    {
        var searchTerm = "Label";
        var expectedData = new List<DescriptionLabelListDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                DescriptionLabelName = "Label 1",
                Size = "Large",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedResult = new Result { Success = true, Data = expectedData };

        _mockDescriptionLabelAdminService
            .Setup(s => s.SearchAsync(searchTerm))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Get(searchTerm);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(expectedData.Count, ((List<DescriptionLabelListDto>)response.Data!).Count);
    }

    #endregion Get

    #region Post

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccessResponse()
    {
        var createDto = new DescriptionLabelCreateDto
        {
            DescriptionLabelName = "New Label", SizeId = Guid.NewGuid()
        };

        var expectedResult = new Result { Success = true, Data = true };

        _mockDescriptionLabelAdminService
            .Setup(s => s.CreateAsync(createDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Post(createDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }

    #endregion Post

    #region Put

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccessResponse()
    {
        var editDto = new DescriptionLabelEditDto
        {
            Id = Guid.NewGuid(),
            DescriptionLabelName = "Updated Label",
            SizeId = Guid.NewGuid(),
            IsActive = true
        };

        var expectedResult = new Result { Success = true, Data = true };

        _mockDescriptionLabelAdminService
            .Setup(s => s.EditAsync(editDto))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Put(editDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }

    #endregion Put

    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccessResponse()
    {
        var idsDto = new IdsDto { Ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() } };

        var expectedResult = new Result { Success = true, Data = true };

        _mockDescriptionLabelAdminService
            .Setup(s => s.DeleteAsync(idsDto))
            .ReturnsAsync(expectedResult);

        var result = await _controller.Delete(idsDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.True((bool)response.Data!);
    }

    #endregion Delete
}
