using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Validators;

public class FabricsFitsTypeCreateValidator : RishviAbstractValidator<FabricsFitsTypeCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public FabricsFitsTypeCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.FabricsFitsName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'Category'.");

        RuleFor(v => v)
            .MustAsync(ValidateEbayCategoryId)
            .WithMessage("Invalid 'Ebay Category'.");

        RuleFor(v => v)
            .MustAsync(ValidateFabricFitsName)
            .WithMessage("Favric Fit name is already exist");
    }

    private async Task<bool> ValidateCategoryId(FabricsFitsTypeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2, cancellation);

        return result;
    }
    private async Task<bool> ValidateFabricFitsName(FabricsFitsTypeCreateDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<FabricsFitsType>()
            .AnyAsync(s =>
                s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryId == dto.EbayCategoryId
                && s.FabricsFitsName == dto.FabricsFitsName, cancellation);

        return !result;
    }

    private async Task<bool> ValidateEbayCategoryId(FabricsFitsTypeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s => s.Id == dto.EbayCategoryId, cancellation);

        return result;
    }
}
