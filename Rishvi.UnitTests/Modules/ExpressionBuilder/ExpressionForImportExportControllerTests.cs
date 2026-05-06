using Rishvi.Modules.ExpressionBuilder.Api;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;
using System.Text;

namespace Rishvi.UnitTests.Modules.ExpressionBuilder;

public class ExpressionForImportExportControllerTests : BaseControllerTests
{
    private readonly ExpressionForImportExportController _controller;
    private readonly Mock<IExpressionForAdminService> _mockExpressionForAdminService;

    public ExpressionForImportExportControllerTests()
    {
        _mockExpressionForAdminService = new Mock<IExpressionForAdminService>();
        _controller = new ExpressionForImportExportController(_mockExpressionForAdminService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region Add

    [Fact]
    public async Task GivenAdd_WhenFileIsNull_ThenReturnsError()
    {
        // Arrange
        var uploadDto = new ExpressionForImportDto
        {
            ImportFile = null
        };

        // Act
        var result = await _controller.Add(uploadDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value); // Direct Result
        Assert.False(response.Success);
        Assert.Equal("Please upload .xlsx file.", response.Message);
    }

    [Fact]
    public async Task GivenAdd_WhenFileIsNotXlsx_ThenReturnsError()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.csv");
        fileMock.Setup(f => f.Length).Returns(100);
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(Encoding.UTF8.GetBytes("dummy content")));
        fileMock.Setup(f => f.ContentType).Returns("text/csv");

        var uploadDto = new ExpressionForImportDto
        {
            ImportFile = fileMock.Object
        };

        // Act
        var result = await _controller.Add(uploadDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultTask = Assert.IsAssignableFrom<Task<Result>>(okResult.Value);
        var response = await resultTask;

        Assert.False(response.Success);
        Assert.Equal("Please upload .xlsx file.", response.Message);
    }

    [Fact]
    public async Task GivenAdd_WhenFileHasNoData_ThenReturnsError()
    {
        // Arrange
        var invalidXlsxBytes = new byte[] { 0x50, 0x4B, 0x03, 0x04 }; // Minimal ZIP header
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.xlsx");
        fileMock.Setup(f => f.Length).Returns(invalidXlsxBytes.Length);
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(invalidXlsxBytes));
        fileMock.Setup(f => f.ContentType).Returns("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        var uploadDto = new ExpressionForImportDto
        {
            ImportFile = fileMock.Object
        };

        // Act
        var result = await _controller.Add(uploadDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultTask = Assert.IsAssignableFrom<Task<Result>>(okResult.Value);
        var response = await resultTask;

        Assert.False(response.Success);
        Assert.False(string.IsNullOrWhiteSpace(response.Message));
        Assert.Contains("corrupt", response.Message, System.StringComparison.OrdinalIgnoreCase);
    }

    #endregion Add
}
