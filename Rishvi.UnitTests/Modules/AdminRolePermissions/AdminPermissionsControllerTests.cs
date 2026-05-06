using Rishvi.Modules.AdminRolePermissions.Controllers;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;
using Rishvi.Modules.AdminRolePermissions.Services;

namespace Rishvi.UnitTests.Modules.AdminRolePermissions;

public class AdminPermissionsControllerTests : BaseControllerTests
{
    private readonly AdminPermissionsController _controller;
    private readonly Mock<IAdminPermissionService> _mockAdminPermissionService;

    public AdminPermissionsControllerTests()
    {
        _mockAdminPermissionService = new Mock<IAdminPermissionService>();
        _controller = new AdminPermissionsController(
            _mockAdminPermissionService.Object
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
        var filterDto = new AdminPermissionFilterDto {};
        var adminPermission = new List<AdminPermissionListDto>()
        {
            new AdminPermissionListDto()
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                DisplayName = "Test Display",
                Depth = 10
            }
        };

        var expectedResponse = new Result { Success = true, Message = "Success", Data = adminPermission };

        _mockAdminPermissionService
            .Setup(s => s.ListAsync(filterDto))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Get(filterDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);
        Assert.NotNull(response);
        Assert.Equal(expectedResponse.Success, response.Success);
        Assert.Equal(((expectedResponse.Data as List<AdminPermissionListDto>)!).Count, ((response.Data as List<AdminPermissionListDto>)!).Count);
    }
    #endregion Get
    
    #region GetById
    [Fact]
    public async Task GivenGetById_WhenAdminPermissionExists_ThenReturnsSuccessResponse()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var permissionDto = new AdminPermissionDto
        {
            Id = permissionId,
            Name = "Permission.Read",
            DisplayName = "Read Permission",
            Depth = 1,
            Left = 1,
            Right = 2,
            IsParentSelected = false,
            ParentId = null
        };

        var expectedResponse = new Result
        {
            Success = true,
            Message = "Success",
            Data = permissionDto
        };

        _mockAdminPermissionService
            .Setup(s => s.ByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(expectedResponse);
    
        // Act
        var result = await _controller.Get(permissionId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);

        var returnedData = Assert.IsType<AdminPermissionDto>(response.Data);
        Assert.Equal(permissionDto.Id, returnedData.Id);
        Assert.Equal(permissionDto.Name, returnedData.Name);
        Assert.Equal(permissionDto.DisplayName, returnedData.DisplayName);
        Assert.Equal(permissionDto.Left, returnedData.Left);
        Assert.Equal(permissionDto.Right, returnedData.Right);
        Assert.Equal(permissionDto.Depth, returnedData.Depth);
        Assert.Equal(permissionDto.IsParentSelected, returnedData.IsParentSelected);
        Assert.Equal(permissionDto.ParentId, returnedData.ParentId);
    }
    #endregion GetById
    
    #region Post (Create)

    [Fact]
    public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new AdminPermissionDto
        {
            Id = Guid.NewGuid(),
            Name = "Permission.Manage",
            DisplayName = "Manage Permissions",
            Depth = 0,
            Left = 1,
            Right = 2,
            IsParentSelected = false,
            ParentId = null
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Created"
        };

        _mockAdminPermissionService
            .Setup(s => s.CreateAsync(dto))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Post(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Equal("Created", response.Message);
    }

    #endregion Post (Create)
    
    #region Put (Update)

    [Fact]
    public async Task GivenPut_WhenValidDto_ThenReturnsSuccess()
    {
        // Arrange
        var dto = new AdminPermissionDto
        {
            Id = Guid.NewGuid(),
            Name = "Permission.Manage",
            DisplayName = "Manage Permissions",
            Depth = 0,
            Left = 1,
            Right = 2,
            IsParentSelected = false,
            ParentId = null
        };

        var expectedResult = new Result
        {
            Success = true,
            Message = "Updated"
        };

        _mockAdminPermissionService
            .Setup(s => s.EditAsync(dto))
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
        var idsDto = new IdsDto { Ids = [Guid.NewGuid(), Guid.NewGuid()] };
        var expectedResult = new Result { Success = true, Message = "Deleted" };

        _mockAdminPermissionService
            .Setup(s => s.DeleteAsync(idsDto.Ids))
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
    
    #region GetSequence

    [Fact]
    public async Task GivenGetSequence_WhenCalled_ThenReturnsOrderedPermissionsWithDepth()
    {
        // Arrange
        var mockPermissions = new List<AdminPermissionDto>
        {
            new AdminPermissionDto
            {
                Id = Guid.NewGuid(),
                Name = "Permission.Manage",
                DisplayName = "Manage",
                Depth = 0,
                Left = 1,
                Right = 4,
                ParentId = null
            },
            new AdminPermissionDto
            {
                Id = Guid.NewGuid(),
                Name = "Permission.Edit",
                DisplayName = "Edit",
                Depth = 1,
                Left = 2,
                Right = 3,
                ParentId = Guid.NewGuid()
            }
        };

        var expectedResult = new Result
        {
            Success = true,
            Data = mockPermissions
        };

        _mockAdminPermissionService
            .Setup(s => s.GetSequenceDataAsync())
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.GetSequence();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Result>(okResult.Value);

        Assert.True(response.Success);
        Assert.IsType<List<AdminPermissionDto>>(response.Data);
        Assert.Equal(2, ((List<AdminPermissionDto>)response.Data).Count);
    }

    #endregion GetSequence
    
    
}
