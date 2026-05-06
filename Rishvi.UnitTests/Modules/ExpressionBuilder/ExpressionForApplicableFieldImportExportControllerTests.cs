using Rishvi.Modules.ExpressionBuilder.Api;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;
using System.Text;

namespace Rishvi.UnitTests.Modules.ExpressionBuilder;

public class ExpressionForApplicableFieldImportExportControllerTests : BaseControllerTests
{
    private readonly ExpressionForApplicableFieldImportExportController _controller;
    private readonly Mock<IExpressionForApplicableFieldAdminService> _mockService;

    public ExpressionForApplicableFieldImportExportControllerTests()
    {
        _mockService = new Mock<IExpressionForApplicableFieldAdminService>();
        _controller = new ExpressionForApplicableFieldImportExportController(_mockService.Object)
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
        var uploadDto = new ExpressionForApplicableFieldImportDto
        {
            ImportFile = null
        };

        // Act
        var result = await _controller.Add(uploadDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value); // Direct Result, not Task<Result>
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

        var uploadDto = new ExpressionForApplicableFieldImportDto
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

    #endregion Add
}
