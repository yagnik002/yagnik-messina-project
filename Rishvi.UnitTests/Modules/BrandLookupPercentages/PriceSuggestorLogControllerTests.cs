using Rishvi.Modules.BrandLookupPercentages.Api;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;

namespace Rishvi.UnitTests.Modules.BrandLookupPercentages;

public class PriceSuggestorLogControllerTests : BaseControllerTests
{
    private readonly PriceSuggestorLogController _controller;
    private readonly Mock<IPriceSuggestorLogService> _mockPriceSuggestorLogService;

    public PriceSuggestorLogControllerTests()
    {
        _mockPriceSuggestorLogService = new Mock<IPriceSuggestorLogService>();
        _controller = new PriceSuggestorLogController(
            _mockPriceSuggestorLogService.Object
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
        var filterDto = new PriceSuggestorLogFilterDto {};
        var priceSuggestorLog = new List<PriceSuggestorLogListDto>()
        {
            new PriceSuggestorLogListDto()
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                Description = "Test",
                Status = "Test",
                NextExecutionDate = DateTime.MaxValue,
                CreatedAt = DateTime.MaxValue
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = priceSuggestorLog };

        _mockPriceSuggestorLogService
            .Setup(s => s.ListAsync(filterDto))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<PriceSuggestorLogListDto>)!).Count, ((response.Data as List<PriceSuggestorLogListDto>)!).Count);
    }
    #endregion Get
}
