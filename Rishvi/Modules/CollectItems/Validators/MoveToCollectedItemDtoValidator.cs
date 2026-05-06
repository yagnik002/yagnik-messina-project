using Rishvi.Modules.CollectItems.Models;
using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.Validators;

public class MoveToCollectedItemDtoValidator : RishviAbstractValidator<MoveToCollectedItemDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public MoveToCollectedItemDtoValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x)
            .MustAsync(ValidateId)
            .WithMessage("Item is already moved to collected.");
    }

    private async Task<bool> ValidateId(
        MoveToCollectedItemDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context
            .Set<CollectItem>()
            .AnyAsync(
                x => x.Id == dto.Id && x.IsCollected,
                cancellationToken: cancellation);

        return !result;
    }
}
