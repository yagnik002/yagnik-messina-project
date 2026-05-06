using Rishvi.Modules.CollectItems.Models;
using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.Validators;

public class MoveToCollectItemDtoValidator : RishviAbstractValidator<MoveToCollectItemDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public MoveToCollectItemDtoValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.DatabaseFormId)
            .NotEmpty();

        RuleFor(x => x.Reason)
            .NotEmpty();

        RuleFor(x => x)
            .MustAsync(ValidateDatabaseFormId)
            .WithMessage("Item is already moved to collect.");
    }

    private async Task<bool> ValidateDatabaseFormId(
        MoveToCollectItemDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context
            .Set<CollectItem>()
            .AnyAsync(
                x => x.DatabaseFormId == dto.DatabaseFormId && !x.IsDeleted,
                cancellationToken: cancellation);

        return !result;
    }
}
