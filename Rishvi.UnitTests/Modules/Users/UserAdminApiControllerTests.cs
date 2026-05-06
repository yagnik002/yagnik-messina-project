using Rishvi.Modules.Users.Api;
using Rishvi.Modules.Users.Models.DTOs;
using Rishvi.Modules.Users.Services;

namespace Rishvi.UnitTests.Modules.Users;

public class UserAdminApiControllerTests : BaseControllerTests
{
    private readonly UserAdminApiController _controller;
    private readonly Mock<IUserAdminService> _mockUserAdminService;
    
    public UserAdminApiControllerTests()
    {
        _mockUserAdminService = new Mock<IUserAdminService>();
        _controller = new UserAdminApiController(_mockUserAdminService.Object)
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
        var filterDto = new UserAdminFilterDto {};
        var reasons = new List<UserAdminListDto>()
        {
            new UserAdminListDto()
            {
                UserId = Guid.NewGuid(),
                Firstname = "Test",
                Lastname = "User",
                Username = "tester",
                EmailAddress = "rishvi@rishvi.co.uk",   
                Company = "Rishvi",
                IsActive = true,
                IsDeleted = false,
                LinnworksId = Guid.NewGuid(),
                LinnworksApplicationToken = Guid.NewGuid(),
                LinnworksUserToken = Guid.NewGuid(),
                LinnworksServerUrl = "https://example.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
                
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = reasons };

        _mockUserAdminService
            .Setup(s => s.ListAsync(filterDto))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<UserAdminListDto>)!).Count, ((response.Data as List<UserAdminListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenReasonExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var userAdmin = new UserAdminEditDto()
        {
            UserId = Guid.NewGuid(),
            Firstname = "Test",
            Lastname = "User",
            Username = "tester",
            EmailAddress = "rishvi@rishvi.co.uk",   
            Company = "Rishvi",
            IsActive = true,
            IsDeleted = false,
            LinnworksId = Guid.NewGuid(),
            LinnworksApplicationToken = Guid.NewGuid(),
            LinnworksUserToken = Guid.NewGuid(),
            LinnworksServerUrl = "https://example.com"
            
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = userAdmin };

        _mockUserAdminService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(userAdmin.UserId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as UserAdminEditDto)!), ((response.Data as UserAdminEditDto)!));
    }
    #endregion GetById
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new UserAdminCreateDto
        {
            Firstname = "New Reason",
            Lastname = "User",
            Username = "new user",
            EmailAddress = "rishvi@rishvi.co.uk",
            Company = "Rishvi",
            LinnworksId = Guid.NewGuid(),
            LinnworksApplicationToken = Guid.NewGuid(),
            LinnworksUserToken = Guid.NewGuid(),
            LinnworksServerUrl = "https://example.com"
            
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockUserAdminService
            .Setup(s => s.CreateAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Created", response.Message);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new UserAdminEditDto
        {
            UserId = Guid.NewGuid(),
            Firstname = "Test",
            Lastname = "User",
            Username = "tester",
            EmailAddress = "rishvi@rishvi.co.uk",   
            Company = "Rishvi",
            IsActive = true,
            IsDeleted = false,
            LinnworksId = Guid.NewGuid(),
            LinnworksApplicationToken = Guid.NewGuid(),
            LinnworksUserToken = Guid.NewGuid(),
            LinnworksServerUrl = "https://example.com"
        };
        var expectedResult = new Result { Success = true, Message = "Updated" };

        _mockUserAdminService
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

    #region Active

    [Fact]
    public async Task GivenValidUserIds_WhenActiveCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var dto = new IdsDto { Ids = ids };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Users activated successfully",
            Data = ids.Count
        };

        _mockUserAdminService
            .Setup(service => service.ActiveAsync(It.Is<IdsDto>(d => d.Ids.SequenceEqual(ids))))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Active(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
        Assert.Equal(expectedResult.Data, actualResult.Data);

        _mockUserAdminService.Verify(service => service.ActiveAsync(It.IsAny<IdsDto>()), Times.Once);
    }

    #endregion Active
    
    #region InActive
    
    [Fact]
    public async Task GivenValidUserIds_WhenInActiveCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var userIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var dto = new IdsDto { Ids = userIds };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Users deactivated successfully",
            Data = userIds.Count
        };

        _mockUserAdminService
            .Setup(service => service.InActiveAsync(It.Is<IdsDto>(d => d.Ids.SequenceEqual(userIds))))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.InActive(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
        Assert.Equal(expectedResult.Data, actualResult.Data);

        _mockUserAdminService.Verify(service => service.InActiveAsync(It.IsAny<IdsDto>()), Times.Once);
    }
    #endregion InActive
    
    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockUserAdminService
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

    #region GetKlaviyoEmailAndTokenByEmailId

    [Fact]
    public async Task GivenValidEmail_WhenGetlaviyoEmailAndTokenByEmailIdCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testEmail = "test@example.com";
        var userAdminEmailDto = new UserAdminEmailDto { EmailAddress = testEmail };
        var expectedResult = new Result
        {
            Success = true,
            Data = userAdminEmailDto
        };

        _mockUserAdminService
            .Setup(service => service.GetKlaviyoEmailAndTokenByEmailIdAsync(testEmail))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetKlaviyoEmailAndTokenByEmailId(testEmail);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(testEmail, ((UserAdminEmailDto)actualResult.Data).EmailAddress);
        _mockUserAdminService.Verify(s => s.GetKlaviyoEmailAndTokenByEmailIdAsync(testEmail), Times.Once);
    }

    #endregion GetKlaviyoEmailAndTokenByEmailId

    #region UpdateKlaviyoEmailAndTokenByEmailIdAsync

    [Fact]
    public async Task GivenValidDto_WhenUpdateKlaviyoEmailAndTokenByEmailIdAsyncCalled_ThenReturnsSuccessResponse()
    {
        // Arrange
        var testEmail = "test@example.com";
        var dto = new UserAdminEmailDto { EmailAddress = testEmail };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Saved Successfully",
            Data = testEmail
        };

        _mockUserAdminService
            .Setup(service => service.UpdateKlaviyoEmailAndTokenByEmailIdAsync(It.Is<UserAdminEmailDto>(d => d.EmailAddress == testEmail)))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.UpdateKlaviyoEmailAndTokenByEmailIdAsync(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualResult = Assert.IsType<Result>(okResult.Value);

        Assert.True(actualResult.Success);
        Assert.Equal(expectedResult.Message, actualResult.Message);
        Assert.Equal(expectedResult.Data, actualResult.Data);

        _mockUserAdminService.Verify(service => service.UpdateKlaviyoEmailAndTokenByEmailIdAsync(It.IsAny<UserAdminEmailDto>()), Times.Once);
    }

    #endregion UpdateKlaviyoEmailAndTokenByEmailIdAsync
    
}
