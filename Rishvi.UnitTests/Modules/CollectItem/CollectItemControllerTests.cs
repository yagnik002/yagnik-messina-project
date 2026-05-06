using Microsoft.AspNetCore.Mvc;

using Rishvi.Modules.CollectItems.Api;
using Rishvi.Modules.CollectItems.Models.DTOs;
using Rishvi.Modules.CollectItems.Services;

namespace Rishvi.UnitTests.Modules.CollectItem;

public class CollectItemControllerTests : BaseControllerTests
{
    private readonly CollectItemController _controller;
    private readonly Mock<ICollectItemService> _mockCollectItemService;
    
    public CollectItemControllerTests()
    {
        _mockCollectItemService = new Mock<ICollectItemService>();
        
        _controller = new CollectItemController(_mockCollectItemService.Object)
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
        var filterDto = new CollectItemFilterDto {};
        var reasons = new List<CollectItemListDto>()
        {
            new CollectItemListDto()
            {
                Id = Guid.NewGuid(),
                StudioName = "Test",
                SKU = "Test",
                ImageUrl = "Test",
                Reason = "Test",
                BinRack = "Test",
                CreatedById = Guid.NewGuid(),
                CreatedBy = "Admin",
                CreatedAt = DateTime.UtcNow,
                IsCollected = true,
                CollectedById = Guid.NewGuid(),
                CollectedBy = "Admin",
                CollectedAt = DateTime.UtcNow
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = reasons };

        _mockCollectItemService
            .Setup(s => s.ListAsync(filterDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<CollectItemListDto>)!).Count, ((response.Data as List<CollectItemListDto>)!).Count);
    }
    #endregion Get

    #region MoveToCollected

    [Fact]
    public async Task GivenValidDto_WhenPostedToMoveToCollected_ThenReturnsSuccessResult()
    {
        // Arrange
        var dto = new MoveToCollectedItemDto
        {
            Id = Guid.NewGuid()
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully"
        };

        _mockCollectItemService
            .Setup(service => service.MoveToCollectedAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.MoveToCollected(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
    }

    #endregion MoveToCollected
    

    #region MoveToCollect

    [Fact]
    public async Task GivenValidDto_WhenPostedToMoveToCollect_ThenReturnsSuccessResponse()
    {
        // Arrange
        var inputDto = new MoveToCollectItemDto
        {
            DatabaseFormId = Guid.NewGuid(),
            Reason = "Item moved for processing"
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully"
        };

        _mockCollectItemService
            .Setup(service => service.MoveToCollectAsync(inputDto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var response = await _controller.MoveToCollect(inputDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var result = Assert.IsType<Result>(okResult.Value);

        Assert.True(result.Success);
        Assert.Equal(expectedResult.Message, result.Message);
    }

    #endregion MoveToCollect
    

    #region RecoverFromCollect

    [Fact]
    public async Task GivenValidDto_WhenPostedToRecoverFromCollect_ThenReturnsSuccessResult()
    {
        // Arrange
        var dto = new RecoverFromCollectItemDto
        {
            Id = Guid.NewGuid()
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Record saved successfully" // or Messages.RecordSaved if using constants
        };

        _mockCollectItemService
            .Setup(service => service.RecoverFromCollectAsync(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.RecoverFromCollect(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
    }

    #endregion RecoverFromCollect
    
    
    
    
}
