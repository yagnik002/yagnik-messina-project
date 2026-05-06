using Rishvi.Modules.Dashboard.Api;
using Rishvi.Modules.Dashboard.Models.DTOs;
using Rishvi.Modules.Dashboard.Services;
using Rishvi.Modules.DatabaseForms.Services;

namespace Rishvi.UnitTests.Modules.Dashbaord;

public class DashbaordControllerTests : BaseControllerTests
{
    private readonly DashbaordController _controller;
    private readonly Mock<IDashboardService> _mockDashboardService;
    private readonly Mock<IDatabaseFormService> _mockDatabaseFormService;
    
    
    public DashbaordControllerTests()
    {
        _mockDashboardService = new Mock<IDashboardService>();
        _mockDatabaseFormService = new Mock<IDatabaseFormService>();
        _controller = new DashbaordController(_mockDashboardService.Object,_mockDatabaseFormService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }
    
    #region ExportDatabaseFromByGrouplist

    [Fact]
    public async Task ExportDatabaseFromByGrouplist_WhenValidInput_ReturnsSuccessResponse()
    {
        // Arrange
        var inputDto = new DashboardCountDto
        {
            userIds = "12345",
            fromDate = "2024-01-01",
            toDate = "2024-01-31"
        };

        var mockData = new List<dynamic>
        {
            new { Field1 = "Value1", Field2 = 100 },
            new { Field1 = "Value2", Field2 = 200 }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = mockData
        };

        _mockDashboardService
            .Setup(s => s.Get_DashboardDetail(It.IsAny<DashboardCountDto>(), It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.ExportDatabaseFromByGrouplist(inputDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);
        var actualData = Assert.IsAssignableFrom<List<dynamic>>(response.Data);
        Assert.Equal(mockData.Count, actualData.Count);
    }

    #endregion ExportDatabaseFromByGrouplist
    
    #region Get_DashboardChartDetail

    [Fact]
    public async Task Get_DashboardChartDetail_WhenValidInput_ReturnsSuccessResponse()
    {
        // Arrange
        var inputDto = new DashboardDetailChartDto
        {
            UserIds = "user1,user2",
            StartDate = "2024-01-01",
            EndDate = "2024-01-31",
            FilterType = CustomFilterType.StudioForm
        };

        var mockData = new List<dynamic>
        {
            new { Field1 = "Data1", Count = 10 },
            new { Field1 = "Data2", Count = 20 }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = mockData
        };

        _mockDashboardService
            .Setup(s => s.Get_DashboardChartDetail(It.IsAny<DashboardDetailChartDto>(), It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get_DashboardChartDetail(inputDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);
        var actualData = Assert.IsAssignableFrom<List<dynamic>>(response.Data);
        Assert.Equal(mockData.Count, actualData.Count);
    }

    #endregion Get_DashboardChartDetail
    
    #region GetTvScreen

    [Fact]
    public async Task GetTvScreen_WhenValidInput_ReturnsSuccessResponse()
    {
        // Arrange
        var dto = new TVScreenDto
        {
            UserIds = "user1,user2",
            StartDate = "2024-01-01",
            EndDate = "2024-01-31"
        };

        var expectedData = new IdNameValueListDto
        {
            ReviewUsers = new List<dynamic> { new { User = "Test Reviewer" } },
            DatabaseFormSubmission = new List<dynamic> { new { Count = 5 } },
            StudioFormSubmissiont = new List<dynamic> { new { Count = 8 } }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData,
            Message = "Success"
        };

        _mockDatabaseFormService
            .Setup(s => s.TVScreen(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetTvScreen(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResponse = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResponse.Success);
        Assert.Equal("Success", actualResponse.Message);

        var actualData = Assert.IsType<IdNameValueListDto>(actualResponse.Data);
        Assert.Equal(expectedData.ReviewUsers.Count, actualData.ReviewUsers.Count);
        Assert.Equal(expectedData.DatabaseFormSubmission.Count, actualData.DatabaseFormSubmission.Count);
        Assert.Equal(expectedData.StudioFormSubmissiont.Count, actualData.StudioFormSubmissiont.Count);
    }

    #endregion GetTvScreen
    
    #region Get_DashboardReviewerAccuracy

    [Fact]
    public async Task Get_DashboardReviewerAccuracy_WhenValidInput_ReturnsSuccessResponse()
    {
        // Arrange
        var dto = new DashboardDetailChartDto
        {
            UserIds = "user1,user2",
            StartDate = "2024-01-01",
            EndDate = "2024-01-31",
            FilterType = CustomFilterType.ReviewDatabaseForm
        };

        var dynamicData = new List<dynamic> { new { Reviewer = "John", Accuracy = 98.5 } };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Success",
            Data = dynamicData
        };

        _mockDashboardService
            .Setup(s => s.GetReviewerAccuracy(dto, It.IsAny<IHeaderDictionary>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get_DashboardReviewerAccuracy(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResponse = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResponse.Success);
        Assert.Equal("Success", actualResponse.Message);
        Assert.Equal(dynamicData.Count, ((List<dynamic>)actualResponse.Data).Count);
    }

    #endregion Get_DashboardReviewerAccuracy
    
    
}
