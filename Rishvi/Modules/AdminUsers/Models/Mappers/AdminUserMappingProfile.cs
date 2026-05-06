using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminUsers.Models.DTOs;
using Rishvi.Modules.Core.Encryption;

namespace Rishvi.Modules.AdminUsers.Models.Mappers;

/// <summary>
/// Mapping profile for AutoMapper
/// </summary>
public class AdminUserMappingProfile : Profile
{
    public AdminUserMappingProfile()
    {
        //Create
        CreateMap<AdminUserCreateDto, AdminUser>()
            .AfterMap((dto, entity) =>
            {
                entity.Salt = SecurityHelper.GenerateSalt();
                entity.Password = SecurityHelper.GenerateHash(dto.Password, entity.Salt);
                entity.AdminUsersAdminRoles = new List<AdminUsersAdminRoles>();
            });

        //Edit
        CreateMap<AdminUserEditDto, AdminUser>()
            .ForMember(m => m.Password, opt => opt.Ignore())
            .AfterMap((dto, entity) =>
            {
                if (!string.IsNullOrEmpty(dto.NewPassword))
                {
                    entity.Salt = SecurityHelper.GenerateSalt();
                    entity.Password = SecurityHelper.GenerateHash(dto.NewPassword, entity.Salt);
                }
            });

        CreateMap<AdminUser, AdminUserEditDto>()
            .ForMember(m => m.Roles, opt => opt.MapFrom(v => v.AdminUsersAdminRoles.Select(s => s.AdminRoleId).ToList()))
            .ForMember(m => m.Users, opt => opt.MapFrom(v => v.AdminUserMappings.Select(s => s.UserId).ToList()));

        //Edit Profile
        CreateMap<AdminEditProfileDto, AdminUser>();

        CreateMap<AdminUser, AdminEditProfileDto>();
    }

}
