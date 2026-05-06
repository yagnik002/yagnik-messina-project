using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Models.Mappers;

/// <summary>
/// Represents a mapping profile for email templates.
/// </summary>
public class EmailTemplateMappingProfile : Profile
{
    public EmailTemplateMappingProfile()
    {
        // Edit
        CreateMap<EmailTemplateEditDto, EmailTemplate>();

        CreateMap<EmailTemplate, EmailTemplateEditDto>()
            .ForMember(m => m.ToEmail,
                opt => opt.MapFrom(m =>
                    m.ToEmails.Count <= 0
                        ? string.Empty
                        : m.ToEmails.Select(s => s.Email.ToString()).StringJoin(',')))

            .ForMember(m => m.CcEmail,
                opt => opt.MapFrom(m =>
                    m.CcEmails.Count <= 0
                        ? string.Empty
                        : m.CcEmails.Select(s => s.Email.ToString()).StringJoin(',')))

            .ForMember(m => m.BccEmail,
                opt => opt.MapFrom(m =>
                    m.BccEmails.Count <= 0
                        ? string.Empty
                        : m.BccEmails.Select(s => s.Email.ToString()).StringJoin(',')));
    }
}
