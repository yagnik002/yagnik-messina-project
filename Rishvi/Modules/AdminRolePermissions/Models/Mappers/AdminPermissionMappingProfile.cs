using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Models.Mappers;

/// <summary>
/// Represents a mapping profile for AutoMapper.
/// </summary>
public class AdminPermissionMappingProfile : Profile
{
    public AdminPermissionMappingProfile()
    {
        // Create
        CreateMap<AdminPermissionDto, AdminPermission>()
          .AfterMap((dto, entity) => entity.ParentId = dto.IsParentSelected == true ? dto.ParentId : null);

        // Edit
        CreateMap<AdminPermission, AdminPermissionDto>()
          .AfterMap((dto, entity) => entity.IsParentSelected = dto.ParentId != null);
    }
}
