using Rishvi.Modules.AdminRolePermissions.Controllers;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;
using Rishvi.Modules.AdminRolePermissions.Services;


namespace Rishvi.UnitTests.Modules.AdminRolePermissions;

public class AdminRolesControllerTests : BaseControllerTests
{
    private readonly AdminRolesController _controller;
    private readonly Mock<IAdminRoleService> _mockAdminRoleService;

    public AdminRolesControllerTests()
    {
        _mockAdminRoleService = new Mock<IAdminRoleService>();
        _controller = new AdminRolesController(
            _mockAdminRoleService.Object
        )
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }
    #region Get
    [Fact]
    public async Task GivenGet_WhenValidData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var filterDto = new AdminRoleFilterDto {};
        var adminRole = new List<AdminRoleListDto>()
        {
            new AdminRoleListDto()
            {
                Id = Guid.NewGuid(),
                Name = "Test Name",
                SystemName = "Test Display",
                Permissions =
                [
                    new IdNameDto { Id = Guid.NewGuid(), Name = "Permission 1" },
                    new IdNameDto { Id = Guid.NewGuid(), Name = "Permission 2" }
                ]
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = adminRole };

        _mockAdminRoleService
            .Setup(s => s.ListAsync(filterDto))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<AdminRoleListDto>)!).Count, ((response.Data as List<AdminRoleListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenAdminRoleExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var adminRoleId = Guid.NewGuid();
        var adminRole = new AdminRoleEditDto()
        {
            Id = adminRoleId, 
            Name = "Test",
            PermissionIds = new List<Guid>() ,
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = adminRole };

        _mockAdminRoleService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(adminRole.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as AdminRoleEditDto)!), ((response.Data as AdminRoleEditDto)!));
    }
    #endregion GetById
    
    #region All

    [Fact]
    public async Task GivenGetAllAdminRole_WhenServiceReturnsData_ThenReturnsSuccessResponse()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var roles = new List<IdNameDto>
        {
            new IdNameDto { Id = roleId, Name = "Admin" }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = roles
        };

        _mockAdminRoleService
            .Setup(s => s.GetRolesAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.All();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        var actualData = Assert.IsType<List<IdNameDto>>(response.Data);
        Assert.Single(actualData);
        Assert.Equal(roleId, actualData[0].Id);
        Assert.Equal("Admin", actualData[0].Name);
    }

    #endregion All
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new AdminRoleCreateDto
        {
            Name = "Create Role",
            Permissions = new List<Guid>()
        };
        var expectedResult = new Result { Success = true, Message = "Created" };

        _mockAdminRoleService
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
        var roleId = Guid.NewGuid();
        var permission1Id = Guid.NewGuid();
        var permission2Id = Guid.NewGuid();

        var dto = new AdminRoleEditDto
        {
            Id = roleId,
            Name = "Updated Role",
            AllPermissions = new List<AdminPermissionDropDownDto>
            {
                new AdminPermissionDropDownDto { Id = permission1Id, Name = "Permission 1" },
                new AdminPermissionDropDownDto { Id = permission2Id, Name = "Permission 2" }
            },
            PermissionIds = new List<Guid> { permission1Id, permission2Id }
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Updated",
            Data = null
        };

        _mockAdminRoleService
            .Setup(s => s.EditAsync(It.IsAny<AdminRoleEditDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Put(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Equal("Updated", response.Message);
    }

    #endregion Put (Update)

    #region Delete

    [Fact]
    public async Task GivenDelete_WhenValidIds_ThenReturnsSuccess()
    {
        // Arrange
        var roleId1 = Guid.NewGuid();
        var roleId2 = Guid.NewGuid();

        var idsDto = new IdsDto { Ids = new List<Guid> { roleId1, roleId2 } };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Deleted"
        };
        
        _mockAdminRoleService
            .Setup(s => s.DeleteAsync(idsDto.Ids))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Delete(idsDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Equal("Deleted", response.Message);
    }
    #endregion Delete
}
