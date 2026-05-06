using FluentValidation.Results;

using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Validators;

public class FabricsFitsTypeEditValidator : RishviAbstractValidator<FabricsFitsTypeEditDto>
{
    private readonly IRepository<FabricsFitsType> _fabricsFitsTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FabricsFitsTypeEditValidator(
        IRepository<FabricsFitsType> fabricsFitsTypeRepository,
        IUnitOfWork unitOfWork)
    {
        _fabricsFitsTypeRepository = fabricsFitsTypeRepository;
        _unitOfWork = unitOfWork;

        RuleFor(v => v.FabricsFitsName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

        RuleFor(v => v)
            .MustAsync(ValidateEbayCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

        RuleFor(v => v)
            .MustAsync(ValidateFabricFitsName)
            .WithMessage("Favric Fit name is already exist");

    }

    private async Task<bool> ValidateCategoryId(FabricsFitsTypeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2,cancellation);

        return result;
    }

    private async Task<bool> ValidateFabricFitsName(FabricsFitsTypeEditDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<FabricsFitsType>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryId == dto.EbayCategoryId
                && s.FabricsFitsName == dto.FabricsFitsName, cancellation);

        return !result;
    }

    private async Task<bool> ValidateEbayCategoryId(FabricsFitsTypeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s => s.Id == dto.EbayCategoryId, cancellation);

        return result;
    }

    protected override bool PreValidate(ValidationContext<FabricsFitsTypeEditDto> context, ValidationResult result)
    {
        var entity = _fabricsFitsTypeRepository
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
