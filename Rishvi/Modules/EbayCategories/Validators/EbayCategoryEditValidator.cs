using FluentValidation.Results;

using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.EbayCategories.Models.DTOs;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.EbayCategories.Validators;

public class EbayCategoryEditValidator : RishviAbstractValidator<EbayCategoryEditDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<EbayCategory> _ebayCategoryRepository;

    public EbayCategoryEditValidator(
        IUnitOfWork unitOfWork,
        IRepository<EbayCategory> ebayCategoryRepository)
    {
        _unitOfWork = unitOfWork;
        _ebayCategoryRepository = ebayCategoryRepository;

        RuleFor(v => v.EbayCategoryCode)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v.EbayCategoryName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

        RuleFor(v => v)
            .MustAsync(EbayCategoryName)
            .WithMessage("Ebay Category is already exist");

    }

    private async Task<bool> ValidateCategoryId(EbayCategoryEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2, cancellation);

        return result;
    }

    private async Task<bool> EbayCategoryName(EbayCategoryEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryName == dto.EbayCategoryName, cancellation);

        return !result;
    }

    protected override bool PreValidate(ValidationContext<EbayCategoryEditDto> context, ValidationResult result)
    {
        var entity = _ebayCategoryRepository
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
