using FluentValidation.Results;

using Rishvi.Modules.CategoryOptions.Models;
using Rishvi.Modules.CategoryOptions.Models.DTOs;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.CategoryOptions.Validators;

public class CategoryOptionEditValidator : RishviAbstractValidator<CategoryOptionEditDto>
{
    private readonly IRepository<CategoryOption> _categoryOptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryOptionEditValidator(IUnitOfWork unitOfWork,
        IRepository<CategoryOption> categoryOptionRepository)
    {
        _categoryOptionRepository = categoryOptionRepository;
        _unitOfWork = unitOfWork;

        RuleFor(v => v.CategoryOptionName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

    }
    private async Task<bool> ValidateCategoryId(CategoryOptionEditDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<LookUp>()
            .Where(s => dto.CategoryId.Contains(s.Id) && s.LookUpMasterId == 2)
            .ToListAsync(cancellation);

        if (result.Count == dto.CategoryId.Count)
            return true;
        else
            return false;
    }
    protected override bool PreValidate(ValidationContext<CategoryOptionEditDto> context, ValidationResult result)
    {
        var entity = _categoryOptionRepository
            .AsNoTracking()
            .FirstOrDefault(s => s.Id == context.InstanceToValidate.Id);

        if (entity.IsNull())
        {
            result.Errors.Add(new ValidationFailure("", Messages.RecordNotFound));
            return false;
        }

        return true;
    }
}
