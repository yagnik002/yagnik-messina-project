using Rishvi.Modules.BrandLookupPercentages.Api;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;

namespace Rishvi.UnitTests.Modules.BrandLookupPercentages;

public class PriceSoldControllerControllerTests : BaseControllerTests
{
    private readonly PriceSoldControllerController _controller;
    private readonly Mock<IPriceSoldSuggestionService> _mockPriceSoldSuggestionService;

    public PriceSoldControllerControllerTests()
    {
        _mockPriceSoldSuggestionService = new Mock<IPriceSoldSuggestionService>();
        _controller = new PriceSoldControllerController(
            _mockPriceSoldSuggestionService.Object
        )
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }
    #region GetSoldPriceByBrandAndEbay

    [Fact]
    public async Task GivenGetSoldPriceByBrandAndEbay_WhenDataExists_ThenReturnsAvgSoldPriceSuccessfully()
    {
        // Arrange
        var brandId = Guid.NewGuid();
        var ebayCategoryId = Guid.NewGuid();

        var filterDto = new PriceSoldFilterDto
        {
            BrandId = brandId,
            EbayCategoryId = ebayCategoryId
        };

        var expectedData = new AvgSoldPriceDto
        {
            AvgSoldPrice = 100,
            AvgRetailPrice = 150,
            RecommendedPrice = 20
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = expectedData
        };

        _mockPriceSoldSuggestionService
            .Setup(s => s.GetSoldPriceByBrandAndEbay(It.Is<PriceSoldFilterDto>(f =>
                f.BrandId == brandId && f.EbayCategoryId == ebayCategoryId)))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.GetSoldPriceByBrandAndEbay(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal(expectedResult.Message, response.Message);

        var actualData = Assert.IsType<AvgSoldPriceDto>(response.Data);
        Assert.Equal(expectedData.AvgSoldPrice, actualData.AvgSoldPrice);
        Assert.Equal(expectedData.AvgRetailPrice, actualData.AvgRetailPrice);
        Assert.Equal(expectedData.RecommendedPrice, actualData.RecommendedPrice);
    }

    #endregion  
    
}
