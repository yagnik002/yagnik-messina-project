using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Validators;

public class ItemTypeCreateValidator : RishviAbstractValidator<ItemTypeCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public ItemTypeCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.ItemName)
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
            .MustAsync(ValidateItemType)
            .WithMessage("ItemType name is already exist");

    }

    private async Task<bool> ValidateCategoryId(ItemTypeCreateDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2,cancellation);

        return result;
    }
    private async Task<bool> ValidateItemType(ItemTypeCreateDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<ItemType>()
            .AnyAsync(s =>
                s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryId == dto.EbayCategoryId
                && s.ItemName == dto.ItemName,cancellation);

        return !result;
    }

    private async Task<bool> ValidateEbayCategoryId(ItemTypeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s => s.Id == dto.EbayCategoryId,cancellation);

        return result;
    }
}
