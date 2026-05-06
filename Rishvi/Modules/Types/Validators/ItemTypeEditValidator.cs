using FluentValidation.Results;

using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Validators;

public class ItemTypeEditValidator : RishviAbstractValidator<ItemTypeEditDto>
{
    private readonly IRepository<ItemType> _itemTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ItemTypeEditValidator(
        IRepository<ItemType> itemTypeRepository,
        IUnitOfWork unitOfWork)
    {
        _itemTypeRepository = itemTypeRepository;
        _unitOfWork = unitOfWork;

        RuleFor(v => v.ItemName)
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
            .MustAsync(ValidateItemType)
            .WithMessage("ItemType name is already exist");
    }

    private async Task<bool> ValidateCategoryId(ItemTypeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2,cancellation);

        return result;
    }

    private async Task<bool> ValidateEbayCategoryId(ItemTypeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s => s.Id == dto.EbayCategoryId,cancellation);

        return result;
    }
    private async Task<bool> ValidateItemType(ItemTypeEditDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<ItemType>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryId == dto.EbayCategoryId
                && s.ItemName == dto.ItemName,cancellation);

        return !result;
    }
    protected override bool PreValidate(ValidationContext<ItemTypeEditDto> context, ValidationResult result)
    {
        var entity = _itemTypeRepository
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
