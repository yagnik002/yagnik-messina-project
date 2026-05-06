using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.ListOrders;

/// <summary>
/// Represents a list order for EmailTemplate entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order EmailTemplate entities.
/// </remarks>
public class EmailTemplateListOrder : BaseListOrder<EmailTemplate>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailTemplateListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of EmailTemplate entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public EmailTemplateListOrder(IQueryable<EmailTemplate> query, BaseFilterDto dto) : base(query, dto)
    { }

    /// <summary>
    /// Orders the query by the Id property of EmailTemplate.
    /// </summary>
    internal void Id()
    {
        Query = OrderBy(t => t.Id);
    }

    /// <summary>
    /// Orders the query by the Name property of EmailTemplate.
    /// </summary>
    internal void Name()
    {
        Query = OrderBy(t => t.Name);
    }

    /// <summary>
    /// Orders the query by the Subject property of EmailTemplate.
    /// </summary>
    internal void Subject()
    {
        Query = OrderBy(t => t.Subject);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of EmailTemplate.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by the UpdatedAt property of EmailTemplate.
    /// </summary>
    internal void UpdatedAt()
    {
        Query = OrderBy(t => t.UpdatedAt);
    }

    /// <summary>
    /// Orders the query by the IsActive property of EmailTemplate.
    /// </summary>
    internal void IsActive()
    {
        Query = OrderBy(t => t.IsActive);
    }
}
