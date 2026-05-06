using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Filters;

/// <summary>
/// Represents a filter for querying <see cref="EmailTemplate"/> entities based on the specified criteria.
/// </summary>
public class EmailTemplateFilter : BaseFilter<EmailTemplate, EmailTemplateFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailTemplateFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="EmailTemplate"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public EmailTemplateFilter(IQueryable<EmailTemplate> query, EmailTemplateFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="EmailTemplate.Id"/> property.
    /// </summary>
    internal void Id()
    {
        Query = Query.Where(w => w.Id == Dto.Id);
    }

    /// <summary>
    /// Filters the query based on the <see cref="EmailTemplate.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.Contains(Dto.Name));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EmailTemplate.Subject"/> property.
    /// </summary>
    internal void Subject()
    {
        Query = Query.Where(w => w.Subject.Contains(Dto.Subject));
    }

    /// <summary>
    /// Filters the query based on the <see cref="EmailTemplate.IsActive"/> property.
    /// </summary>
    internal void IsActive()
    {
        Query = Query.Where(w => w.IsActive == Dto.IsActive);
    }
}
