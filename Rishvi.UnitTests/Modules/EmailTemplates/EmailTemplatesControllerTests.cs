using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Controllers;
using Rishvi.Modules.EmailTemplates.Models;
using Rishvi.Modules.EmailTemplates.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Services;

namespace Rishvi.UnitTests.Modules.EmailTemplates;

public class EmailTemplatesControllerTests : BaseControllerTests
{
    private readonly EmailTemplatesController _controller;
    private readonly Mock<IEmailTemplateService> _mockEmailTemplateService;

    public EmailTemplatesControllerTests()
    {
        _mockEmailTemplateService = new Mock<IEmailTemplateService>();
        _controller = new EmailTemplatesController(_mockEmailTemplateService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _httpContext
            }
        };
    }

    #region Get

    [Fact]
    public async Task GivenGet_WhenCalled_ThenReturnsAllTemplates()
    {
        // Arrange
        var expectedData = new List<EmailTemplateListtDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Welcome Email",
                Subject = "Welcome to Rishvi",
                EmailTemplateType = "System",
                TemplateType = "Welcome",
                IsActive = true,
                IsActiveText = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = expectedData
        };

        _mockEmailTemplateService
            .Setup(s => s.ListAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);

        var actualData = Assert.IsAssignableFrom<List<EmailTemplateListtDto>>(response.Data);
        Assert.Single(actualData);
        Assert.Equal("Welcome Email", actualData[0].Name);
        Assert.Equal("Welcome", actualData[0].TemplateType);
    }

    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenEmailTemplateExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var emailTemplateId = Guid.NewGuid();
        var emailTemplate = new EmailTemplateEditDto()
        {
            Id = emailTemplateId, 
            Name = "Test",
            Subject = "Test Subject",
            TemplateType = TemplateType.Admin,
            IsActive = true,
            FromName = "Test From Name",
            FromEmail = "Rishvi@Co.uk",
            ToEmails = new List<EmailClass> { new EmailClass { Email = "Rishssdvi@gmail.com" } },
            BccEmails = new List<EmailClass> { new EmailClass { Email = "Rishadavi@gmail.com " } },
            CcEmails = new List<EmailClass> { new EmailClass { Email = "Rishssvi@gmail.coms" } },
            Content = "Test Content"
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = emailTemplate };

        _mockEmailTemplateService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(emailTemplate.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as EmailTemplateEditDto)!), ((response.Data as EmailTemplateEditDto)!));
    }
    #endregion GetById
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new EmailTemplateEditDto
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Subject = "Test Subject",
            TemplateType = TemplateType.Admin,
            IsActive = true,
            FromName = "Test From Name",
            FromEmail = "Rishvi@Co.uk",
            ToEmails = new List<EmailClass> { new EmailClass { Email = "Yagnik@gmail.com" } },
            BccEmails = new List<EmailClass> { new EmailClass { Email = "Yagnsik@gmail.com " } },
            CcEmails = new List<EmailClass> { new EmailClass { Email = "Yagnsik@gmail.coms" } },
            Content = "Test Content"
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockEmailTemplateService
            .Setup(s => s.EditAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Updated", response.Message);
    }

    #endregion Put (Update)
    
    
}
