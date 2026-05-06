using Humanizer;

using RazorEngine;
using RazorEngine.Templating;

using System.Reflection;

namespace Rishvi.Modules.Core.CodeGenerator;

public interface ICodeGeneratorService
{
	List<string> GetModules();
	List<string> GetModels(string module);
	List<ModuleProperty> GetModuleProperties(string module, string model);

	void CreateModuleBlankFolderStructure(string module, string contentRootPath);
	void GenerateModuleCode(string contentRootPath, string module, string model);

	void GenerateDataConfiguration(string contentRootPath, string module, string model);
	void GenerateDto(string contentRootPath, string module, string model);
	void GenerateMapper(string contentRootPath, string module, string model);
	void GenerateValidations(string contentRootPath, string module, string model);
	void GenerateListOrders(string contentRootPath, string module, string model);
	void GenerateFilters(string contentRootPath, string module, string model);
	void GenerateAdminService(string contentRootPath, string module, string model);
	void GenerateAdminApi(string contentRootPath, string module, string model);
}

public class CodeGeneratorService : ICodeGeneratorService
{
    private static readonly string[] _moduleFolders = new[]
        {
            "Api",
            "CacheManagers",
            "Data", "Data/Configurations", "Data/Permissions", "Data/Seed",
            "Filters",
            "ListOrders",
            "Models", "Models/DTOs", "Models/Mappers",
            "Services",
            "Validators"
        };

    public List<string> GetModules()
	{
		return Directory.GetDirectories("Modules")
				.Select(s => s.Split("\\").Last())
				.ToList();
	}

	public List<string> GetModels(string module)
	{
		return
			Assembly.GetExecutingAssembly().GetTypes()
				.Where(t => $"Rishvi.Modules.{module}.Models" == t.Namespace &&
							t.IsClass && t.IsPublic)
				.OrderBy(o => o.Namespace)
				.Select(s => s.Name)
				.ToList();
	}

	private List<string> GetModulesModelNamespace()
	{
		return GetModules()
			.Select(s => $"Rishvi.Modules.{s}.Models")
			.ToList();
	}

    private static List<Type> GetTypesInNamespace(IEnumerable<string> nameSpaces)
	{
		return
			Assembly.GetExecutingAssembly().GetTypes()
				.Where(t => nameSpaces.Contains(t.Namespace) &&
							t.IsClass && t.IsPublic)
				.OrderBy(o => o.Namespace)
				.ToList();
	}

	public List<ModuleProperty> GetModuleProperties(string module, string model)
	{
		var cls = Assembly.GetExecutingAssembly().GetTypes()
			.First(t => t.FullName == $"Rishvi.Modules.{module}.Models.{model}");

		return cls.GetProperties().Select(s => new ModuleProperty
		{
			Name = s.Name,
			PropertyType = s.PropertyType.Name,
			PropertySubType = s.PropertyType.GetGenericArguments().FirstOrDefault()?.Name,
			IsEnum = s.PropertyType.IsEnum
		})
		.ToList();
	}

	public void CreateModuleBlankFolderStructure(string module, string contentRootPath)
	{
		var modulePath = Path.Combine(contentRootPath, $"Modules/{module}/");
        Array.ForEach(_moduleFolders, folder => Directory.CreateDirectory(Path.Combine(modulePath, folder)));
    }

    private static dynamic GenerateModel(string module, string model)
	{
		return new
		{
			Module = module,
			Model = model,
			PluralizeModel = model.Pluralize(),
			PluralizeCamelCaseModel = model.Pluralize().Camelize(),
			CamelCaseModel = model.Camelize(),
			TitleCaseModel = model.Humanize(LetterCasing.Title),
			TitleCaseModule = module.Pluralize().Humanize(LetterCasing.Title),
			PluralizeKebaberizeModel = model.Pluralize().Kebaberize(),
			PluralizeTitleCaseModel = model.Pluralize().Humanize(LetterCasing.Title),
			KebaberizeModel = model.Pluralize().Kebaberize(),
		};
	}

	public void GenerateDataConfiguration(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Data/Configurations/Configuration.cshtml", $"Data/Configurations/{model}Configuration.cs"},
			});
	}

	public void GenerateDto(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Models/DTOs/CreateDto.cshtml", $"Models/DTOs/{model}CreateDto.cs"},
				{ "Models/DTOs/EditDto.cshtml", $"Models/DTOs/{model}EditDto.cs"},
				{ "Models/DTOs/FilterDto.cshtml", $"Models/DTOs/{model}FilterDto.cs"},
				{ "Models/DTOs/ListDto.cshtml", $"Models/DTOs/{model}ListDto.cs"},
			});
	}

	public void GenerateMapper(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Models/Mappers/MappingProfile.cshtml", $"Models/Mappers/{model}MappingProfile.cs"},
			});
	}

	public void GenerateValidations(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Validators/CreateValidator.cshtml", $"Validators/{model}CreateValidator.cs"},
				{ "Validators/EditValidator.cshtml", $"Validators/{model}EditValidator.cs"},
				{ "Validators/DeleteValidator.cshtml", $"Validators/{model}DeleteValidator.cs"},
				{ "Validators/ActiveValidator.cshtml", $"Validators/{model}ActiveValidator.cs"},
				{ "Validators/InActiveValidator.cshtml", $"Validators/{model}InActiveValidator.cs"},
			});
	}

	public void GenerateListOrders(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "ListOrders/ListOrder.cshtml", $"ListOrders/{model}ListOrder.cs"},
			});
	}

	public void GenerateFilters(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Filters/Filter.cshtml", $"Filters/{model}Filter.cs"},
			});
	}

	public void GenerateAdminService(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Services/AdminService.cshtml", $"Services/{model}Service.cs"},
			});
	}

	public void GenerateAdminApi(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Api/AdminController.cshtml", $"Api/{model}Controller.cs"},
			});
	}

	public void GenerateModuleCode(string contentRootPath, string module, string model)
	{
		GenerateModuleBackendCode(contentRootPath, module, model, new Dictionary<string, string>
			{
				{ "Api/AdminController.cshtml", $"Api/{model}Controller.cs"},

				{ "CacheManagers/CacheManager.cshtml", $"CacheManagers/{model}CacheManager.cs"},

				{ "Data/Configurations/Configuration.cshtml", $"Data/Configurations/{model}Configuration.cs"},
				{ "Data/Permissions/Permission.cshtml", $"Data/Permissions/{model}Permission.cs"},
				{ "Data/Seed/Seed.cshtml", $"Data/Seed/{model}Seed.cs"},

				{ "Filters/Filter.cshtml", $"Filters/{model}Filter.cs"},
				{ "ListOrders/ListOrder.cshtml", $"ListOrders/{model}ListOrder.cs"},

				{ "Models/DTOs/CreateDto.cshtml", $"Models/DTOs/{model}CreateDto.cs"},
				{ "Models/DTOs/EditDto.cshtml", $"Models/DTOs/{model}EditDto.cs"},
				{ "Models/DTOs/FilterDto.cshtml", $"Models/DTOs/{model}FilterDto.cs"},
				{ "Models/DTOs/ListDto.cshtml", $"Models/DTOs/{model}ListDto.cs"},

				{ "Models/Mappers/MappingProfile.cshtml", $"Models/Mappers/{model}MappingProfile.cs"},

				{ "Validators/CreateValidator.cshtml", $"Validators/{model}CreateValidator.cs"},
				{ "Validators/EditValidator.cshtml", $"Validators/{model}EditValidator.cs"},
				{ "Validators/DeleteValidator.cshtml", $"Validators/{model}DeleteValidator.cs"},
				{ "Validators/ActiveValidator.cshtml", $"Validators/{model}ActiveValidator.cs"},
				{ "Validators/InActiveValidator.cshtml", $"Validators/{model}InActiveValidator.cs"},

				{ "Services/AdminService.cshtml", $"Services/{model}Service.cs"},
			});
	}

	private static void GenerateModuleBackendCode(string contentRootPath, string module, string model, Dictionary<string, string> distFiles)
	{
		var tempModel = GenerateModel(module, model);

		distFiles.ForEach(obj =>
		{
			var newFilePath = Path.Combine(contentRootPath, $"Modules/{module}/{obj.Value}");
			if (File.Exists(newFilePath)) return;

			var templatePath = Path.Combine(contentRootPath, $"Modules/Core/CodeGenerator/ModuleTemplates/{obj.Key}");
			var template = File.ReadAllText(templatePath ?? throw new InvalidOperationException());

			var result = Engine.Razor.RunCompile(template, "temp_" + DateTime.Now.Ticks, null, (object)tempModel);

			File.WriteAllText(newFilePath, result);
		});
	}
}

public class ModuleProperty
{
	public string Name { get; set; }
	public string PropertyType { get; set; }
	public string PropertySubType { get; set; }
	public bool IsEnum { get; set; }
}
