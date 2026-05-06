using Microsoft.AspNetCore.Hosting;
using Rishvi.Modules.PricingDiscounters.Api;
using Rishvi.Modules.PricingDiscounters.Models;
using Rishvi.Modules.PricingDiscounters.Models.DTOs;
using Rishvi.Modules.PricingDiscounters.Services;
using Rishvi.Modules.RecurringCronJobs.Services;

namespace Rishvi.UnitTests.Modules.PricingDiscounter;

public class PricingDiscounterControllerTests : BaseControllerTests
{
    private readonly PricingDiscounterController _controller;
    private readonly Mock<IPricingDiscounterService> _mockPricingDiscounterService;
    private readonly Mock<IWebHostEnvironment> _mockEnvironment;
    private readonly Mock<IRecurringCronJobsService> _mockCronService;

    public PricingDiscounterControllerTests()
    {
        _mockPricingDiscounterService = new Mock<IPricingDiscounterService>();
        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockCronService = new Mock<IRecurringCronJobsService>();

        _controller = new PricingDiscounterController(
            _mockPricingDiscounterService.Object,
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
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var createDto = new PricingDiscounterCreateDto
        {
            ReduceByPercentage = 10,
            IncreaseByPercentage = 5,
            IncreaseByEveryWeeks = 2,
            BestOfferAcceptPercentage = 15,
            ExceptionList = new List<ExceptionList>
            {
                new ExceptionList
                {
                    Id = Guid.NewGuid(),
                    Name = "SKU123"
                }
            },
            PricingData = new List<PricingData>
            {
                new PricingData
                {
                    Id = Guid.NewGuid(),
                    AgeOfListingInWeeks = 3,
                    PricePercentage = 95
                }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record has been saved."
        };

        _mockPricingDiscounterService
            .Setup(service => service.CreateAsync(It.IsAny<PricingDiscounterCreateDto>(), It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var response = await _controller.Post(createDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
    }

    #endregion Post (Create)
    
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new PricingDiscounterEditDto
        {
            Id = Guid.NewGuid(),
            ReduceByPercentage = 10,
            IncreaseByPercentage = 5,
            IncreaseByEveryWeeks = 2,
            BestOfferAcceptPercentage = 15,
            ExceptionList = new List<ExceptionList>
            {
                new ExceptionList { Name = "EX001" }
            },
            PricingData = new List<PricingData>
            {
                new PricingData { AgeOfListingInWeeks = 3, PricePercentage = 85 }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record has been updated successfully."
        };

        _mockPricingDiscounterService
            .Setup(s => s.EditAsync(It.IsAny<PricingDiscounterEditDto>(), It.IsAny<IHeaderDictionary>()))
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
        var dto = new PricingDiscounterEditDto
        {
            Id = Guid.NewGuid(),
            ReduceByPercentage = 10,
            IncreaseByPercentage = 5,
            IncreaseByEveryWeeks = 2,
            BestOfferAcceptPercentage = 20,
            IsActive = true,
            PricingData = new List<PricingData>
            {
                new PricingData
                {
                    Id = Guid.NewGuid(),
                    AgeOfListingInWeeks = 4,
                    PricePercentage = 90,
                    IsActive = true
                }
            },
            ExceptionList = new List<ExceptionList>
            {
                new ExceptionList
                {
                    Id = Guid.NewGuid(),
                    Name = "EX001",
                    IsActive = true
                }
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = dto
        };

        _mockPricingDiscounterService
            .Setup(s => s.GetAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
        var returnedDto = Assert.IsType<PricingDiscounterEditDto>(result.Data);
        Assert.Equal(dto.Id, returnedDto.Id);
        Assert.Equal(dto.PricingData.Count, returnedDto.PricingData.Count);
        Assert.Equal(dto.ExceptionList.Count, returnedDto.ExceptionList.Count);
    }
    #endregion GetAsync (GetAsync)
}
