using Rishvi.Modules.Core.CodeGenerator;

namespace Rishvi.Modules.Core.Api;

/// <summary>
/// Controller for generating code for modules and models.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[Route("api/code-generator")]
public class CodeGeneratorController : BaseController
{
	private readonly ICodeGeneratorService _codeGeneratorService;
	private readonly IWebHostEnvironment _webHostEnvironment;

	/// <summary>
	/// Initializes a new instance of the <see cref="CodeGeneratorController"/> class.
	/// </summary>
	/// <param name="webHostEnvironment">The web host environment.</param>
	/// <param name="codeGeneratorService">The code generator service.</param>
	public CodeGeneratorController(IWebHostEnvironment webHostEnvironment,
		ICodeGeneratorService codeGeneratorService)
	{
		_codeGeneratorService = codeGeneratorService;
		_webHostEnvironment = webHostEnvironment;
	}

	/// <summary>
	/// Gets the list of modules.
	/// </summary>
	/// <returns>A list of modules.</returns>
	[Route("modules")]
	[HttpGet]
	public IActionResult GetModules()
	{
		return OriginalResult(_codeGeneratorService.GetModules());
	}

	/// <summary>
	/// Gets the list of models for a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <returns>A list of models for the specified module.</returns>
	[Route("modules/{module}")]
	[HttpGet]
	public IActionResult GetModels(string module)
	{
		return OriginalResult(_codeGeneratorService.GetModels(module));
	}

	/// <summary>
	/// Gets the properties of a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>The properties of the specified model in the specified module.</returns>
	[Route("modules/{module}/properties/{model}")]
	[HttpGet]
	public IActionResult GetModuleProperties(string module, string model)
	{
		return OriginalResult(_codeGeneratorService.GetModuleProperties(module, model));
	}

	/// <summary>
	/// Generates the folder structure for a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/generate-folders")]
	[HttpGet]
	public IActionResult GenerateModuleFolder(string module)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;

		_codeGeneratorService.CreateModuleBlankFolderStructure(module, contentRootPath);

		return Ok();
	}

	/// <summary>
	/// Generates the code for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-code")]
	[HttpGet]
	public IActionResult GenerateModelCode(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateModuleCode(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the data configuration for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-data-configuration")]
	[HttpGet]
	public IActionResult GenerateDataConfiguration(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateDataConfiguration(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the DTO for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-dto")]
	[HttpGet]
	public IActionResult GenerateDto(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateDto(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the mapper for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-mapper")]
	[HttpGet]
	public IActionResult GenerateMapper(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateMapper(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the validations for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-validations")]
	[HttpGet]
	public IActionResult GenerateValidations(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateValidations(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the list orders for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-list-orders")]
	[HttpGet]
	public IActionResult GenerateListOrders(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateListOrders(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the filters for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-filters")]
	[HttpGet]
	public IActionResult GenerateFilters(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateFilters(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the admin service for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-admin-service")]
	[HttpGet]
	public IActionResult GenerateAdminService(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateAdminService(contentRootPath, module, model);

		return Ok();
	}

	/// <summary>
	/// Generates the admin API for a model in a specific module.
	/// </summary>
	/// <param name="module">The module name.</param>
	/// <param name="model">The model name.</param>
	/// <returns>An Ok result.</returns>
	[Route("modules/{module}/properties/{model}/generate-admin-api")]
	[HttpGet]
	public IActionResult GenerateAdminApi(string module, string model)
	{
		string contentRootPath = _webHostEnvironment.ContentRootPath;
		_codeGeneratorService.GenerateAdminApi(contentRootPath, module, model);

		return Ok();
	}
}
