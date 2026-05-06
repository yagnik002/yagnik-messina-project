using Microsoft.AspNetCore.Hosting;

using Rishvi.Modules.Core.Content;
using Rishvi.Modules.RecurringCronJobs.Services;
using Rishvi.Modules.ShopifyPricingDiscounters.Api;
using Rishvi.Modules.ShopifyPricingDiscounters.Models;
using Rishvi.Modules.ShopifyPricingDiscounters.Models.DTOs;
using Rishvi.Modules.ShopifyPricingDiscounters.Services;

namespace Rishvi.UnitTests.Modules.ShopifyPricingDiscounter;

public class ShopifyPricingDiscounterControllerTests : BaseControllerTests
{
    private readonly ShopifyPricingDiscounterController _controller;
    private readonly Mock<IShopifyPricingDiscounterService> _mockShopifyPricingDiscounterService;
    private readonly Mock<IWebHostEnvironment> _mockEnvironment;
    private readonly Mock<IRecurringCronJobsService> _mockCronService;

    public ShopifyPricingDiscounterControllerTests()
    {
        _mockShopifyPricingDiscounterService = new Mock<IShopifyPricingDiscounterService>();
        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockCronService = new Mock<IRecurringCronJobsService>();

        _controller = new ShopifyPricingDiscounterController(
            _mockShopifyPricingDiscounterService.Object,
            _mockEnvironment.Object,
            _mockCronService.Object
        )
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    
    #region Post (Create)

    [Fact]
    public async Task GivenValidCreateDto_WhenPostCalled_ThenReturnsSuccessResult()
    {
        // Arrange
        var createDto = new ShopifyPricingDiscounterCreateDto
        {
            ReduceByPercentage = 5,
            IncreaseByPercentage = 10,
            IncreaseByEveryWeeks = 2,
            BestOfferAcceptPercentage = 15,
            ExceptionList = new List<ShopifyExceptionList>
            {
                new ShopifyExceptionList
                {
                    Id = Guid.NewGuid(),
                    Name = "SKU123"
                }
            },
            ShopifyPricingData = new List<ShopifyPricingData>
            {
                new ShopifyPricingData
                {
                    Id = Guid.NewGuid(),
                    AgeOfListingInWeeks = 1,
                    PricePercentage = 5
                }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = Messages.RecordSaved,
            Data = Guid.NewGuid()
        };

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        _mockShopifyPricingDiscounterService
            .Setup(service => service.CreateAsync(
                It.Is<ShopifyPricingDiscounterCreateDto>(d =>
                    d.ReduceByPercentage == createDto.ReduceByPercentage &&
                    d.IncreaseByPercentage == createDto.IncreaseByPercentage &&
                    d.IncreaseByEveryWeeks == createDto.IncreaseByEveryWeeks &&
                    d.BestOfferAcceptPercentage == createDto.BestOfferAcceptPercentage),
                It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
        Assert.Equal(expectedResult.Data, actualResult.Data);

        _mockShopifyPricingDiscounterService.Verify(service =>
            service.CreateAsync(It.IsAny<ShopifyPricingDiscounterCreateDto>(), It.IsAny<IHeaderDictionary>()),
            Times.Once);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new ShopifyPricingDiscounterEditDto
        {
            Id = Guid.NewGuid(),
            ReduceByPercentage = 10,
            IncreaseByPercentage = 5,
            IncreaseByEveryWeeks = 2,
            BestOfferAcceptPercentage = 15,
            ExceptionList = new List<ShopifyExceptionList>
            {
                new ShopifyExceptionList
                {
                    Id = Guid.NewGuid(),
                    Name = "SKU123"
                }
            },
            ShopifyPricingData = new List<ShopifyPricingData>
            {
                new ShopifyPricingData
                {
                    Id = Guid.NewGuid(),
                    AgeOfListingInWeeks = 1,
                    PricePercentage = 5
                }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record has been updated successfully."
        };

        _mockShopifyPricingDiscounterService
            .Setup(s => s.EditAsync(It.IsAny<ShopifyPricingDiscounterEditDto>(), It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Record has been updated successfully.", response.Message);
    }

    #endregion Put (Update)
    
    #region GetAsync (GetAsync)
    [Fact]
    public async Task GivenPricingDiscounterExists_WhenGetAsync_ThenReturnsSuccessResultWithDto()
    {
        // Arrange
        var dto = new ShopifyPricingDiscounterEditDto
        {
            Id = Guid.NewGuid(),
            ReduceByPercentage = 10,
            IncreaseByPercentage = 5,
            IncreaseByEveryWeeks = 2,
            BestOfferAcceptPercentage = 20,
            IsActive = true,
            ExceptionList = new List<ShopifyExceptionList>
            {
                new ShopifyExceptionList
                {
                    Id = Guid.NewGuid(),
                    Name = "SKU123"
                }
            },
            ShopifyPricingData = new List<ShopifyPricingData>
            {
                new ShopifyPricingData
                {
                    Id = Guid.NewGuid(),
                    AgeOfListingInWeeks = 1,
                    PricePercentage = 5
                }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = dto
        };

        _mockShopifyPricingDiscounterService
            .Setup(s => s.GetAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
        var returnedDto = Assert.IsType<ShopifyPricingDiscounterEditDto>(result.Data);
        Assert.Equal(dto.Id, returnedDto.Id);
        Assert.Equal(dto.ShopifyPricingData.Count, returnedDto.ShopifyPricingData.Count);
        Assert.Equal(dto.ExceptionList.Count, returnedDto.ExceptionList.Count);
    }
    #endregion GetAsync (GetAsync)
}
