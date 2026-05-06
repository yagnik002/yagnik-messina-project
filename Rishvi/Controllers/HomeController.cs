namespace Rishvi.Controllers;

/// <summary>
/// Controller for handling home-related actions.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HomeController"/> class.
    /// </summary>
    public HomeController()
    {
    }

    /// <summary>
    /// Handles the request for the home page.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> that renders the home page view.</returns>
    public IActionResult Index()
    {
        return View();
    }
}
