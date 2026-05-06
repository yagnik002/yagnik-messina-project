using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Models.Mappers;

/// <summary>
/// Represents a mapping profile for AutoMapper.
/// </summary>
public class AdminRoleMappingProfile : Profile
{
    public AdminRoleMappingProfile()
    {
        // Create
        CreateMap<AdminRoleCreateDto, AdminRole>();

        // Edit
        CreateMap<AdminRoleEditDto, AdminRole>();
    }
}
