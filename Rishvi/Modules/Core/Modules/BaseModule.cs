namespace Rishvi.Modules.Core.Modules;

/// <summary>
/// Represents an abstract base class for modules that can be compared based on their order ID.
/// </summary>
public abstract class BaseModule : IComparable<BaseModule>
{
    public string ModuleName { get; set; }
    public int OrderId { get; set; }

    /// <summary>
    /// Registers the routes for the module.
    /// </summary>
    /// <param name="routes">The collection of routes to register.</param>
    public abstract void RegisterRoutes(RouteCollection routes);

    /// <summary>
    /// Compares the current module with another module based on their order IDs.
    /// </summary>
    /// <param name="other">The other module to compare with.</param>
    /// <returns>
    /// A value that indicates the relative order of the modules being compared.
    /// </returns>
    public int CompareTo(BaseModule other)
    {
        return OrderId.CompareTo(other.OrderId);
    }
}