using Rishvi.Modules.ErrorLogs.Api;
using Rishvi.Modules.ErrorLogs.Models.DTOs;
using Rishvi.Modules.ErrorLogs.Services;

namespace Rishvi.UnitTests.Modules.ErrorLogs;

public class SystemLogApiControllerTests : BaseControllerTests
{
   
    private readonly SystemLogApiController _controller;
    private readonly Mock<ISystemLogService> _mockSystemLogService;
    
    public SystemLogApiControllerTests()
    {
        _mockSystemLogService = new Mock<ISystemLogService>();
        _controller = new SystemLogApiController(_mockSystemLogService.Object)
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
        var filterDto = new SystemLogFilterDto(); 
        var expectedResponse = new Result
        {
            Success = true,
            Message = "Success",
            Data = new List<SystemLogListDto>
            {
                new SystemLogListDto
                {
                    SystemLogID = Guid.NewGuid(),
                    ModuleName = "Test Module",
                    RequestHeader = "TestHeader",
                    RequestJson = "{ 'key': 'value' }",
                    ResponseJson = "{ 'response': 'ok' }",
                    Status = "Completed",
                    Message = "No errors",
                    IsError = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow.AddMinutes(5)
                }
            }
        };
        
        _mockSystemLogService
            .Setup(s => s.ListAsync(filterDto)) 
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResponse = Assert.IsType<Result>(okResult.Value);
        
        Assert.True(actualResponse.Success);
        Assert.Equal(expectedResponse.Message, actualResponse.Message);
        
        var actualData = Assert.IsAssignableFrom<List<SystemLogListDto>>(actualResponse.Data);
        Assert.Single(actualData);
        Assert.Equal(expectedResponse.Data[0].SystemLogID, actualData[0].SystemLogID);
        Assert.Equal(expectedResponse.Data[0].ModuleName, actualData[0].ModuleName);
        Assert.Equal(expectedResponse.Data[0].RequestHeader, actualData[0].RequestHeader);
        Assert.Equal(expectedResponse.Data[0].RequestJson, actualData[0].RequestJson);
        Assert.Equal(expectedResponse.Data[0].ResponseJson, actualData[0].ResponseJson);
        Assert.Equal(expectedResponse.Data[0].Status, actualData[0].Status);
        Assert.Equal(expectedResponse.Data[0].Message, actualData[0].Message);
        Assert.Equal(expectedResponse.Data[0].IsError, actualData[0].IsError);
        Assert.Equal(expectedResponse.Data[0].CreatedAt, actualData[0].CreatedAt);
        Assert.Equal(expectedResponse.Data[0].UpdatedAt, actualData[0].UpdatedAt);
    }

    #endregion Get
    
    #region GetById

    [Fact]
    public async Task GivenGetById_WhenValidIdExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testId = Guid.NewGuid();

        var expectedDto = new SystemLogListDto
        {
            SystemLogID = Guid.NewGuid(),
            ModuleName = "Test Module",
            RequestHeader = "TestHeader",
            RequestJson = "{ 'key': 'value' }",
            ResponseJson = "{ 'response': 'ok' }",
            Status = "Completed",
            Message = "No errors",
            IsError = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow.AddMinutes(5)
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = null,
            Data = expectedDto
        };

        _mockSystemLogService
            .Setup(s => s.ByIdAsync(testId))
            .ReturnsAsync(expectedResult);

        // Act
        var actionResult = await _controller.Get(testId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        var actualDto = Assert.IsType<SystemLogListDto>(actualResult.Data);
        Assert.Equal(expectedDto.SystemLogID, actualDto.SystemLogID);
        Assert.Equal(expectedDto.ModuleName, actualDto.ModuleName);
        Assert.Equal(expectedDto.RequestHeader, actualDto.RequestHeader);
        Assert.Equal(expectedDto.RequestJson, actualDto.RequestJson);
        Assert.Equal(expectedDto.ResponseJson, actualDto.ResponseJson);
        Assert.Equal(expectedDto.Status, actualDto.Status);
        Assert.Equal(expectedDto.Message, actualDto.Message);
        Assert.Equal(expectedDto.IsError, actualDto.IsError);
        Assert.Equal(expectedDto.CreatedAt, actualDto.CreatedAt);
        Assert.Equal(expectedDto.UpdatedAt, actualDto.UpdatedAt);
        
    }

    #endregion GetById
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockSystemLogService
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
    
    #region GetStatus

    [Fact]
    public async Task GivenGetStatus_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var statusList = new List<KeyValueDto>
        {
            new KeyValueDto { Key = "Completed", Value = "Completed" },
            new KeyValueDto { Key = "Failed", Value = "Failed" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = statusList
        };
        
        _mockSystemLogService
            .Setup(s => s.GetStatus())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetStatus();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResponse = Assert.IsType<Result>(okResult.Value);
        
        Assert.True(actualResponse.Success);
        Assert.Equal(expectedResult.Message, actualResponse.Message);
        
        var actualData = Assert.IsAssignableFrom<List<KeyValueDto>>(actualResponse.Data);
        Assert.Equal(statusList.Count, actualData.Count);
    }

    #endregion GetStatus
    
    
    
    
    
    
}
