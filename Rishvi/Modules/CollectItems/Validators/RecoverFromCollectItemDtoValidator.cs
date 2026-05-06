using Rishvi.Modules.CollectItems.Models;
using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.Validators;

public class RecoverFromCollectItemDtoValidator : RishviAbstractValidator<RecoverFromCollectItemDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public RecoverFromCollectItemDtoValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x)
            .MustAsync(ValidateId)
            .WithMessage("Item is already recovered to database forms.");
    }

    private async Task<bool> ValidateId(
        RecoverFromCollectItemDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context
            .Set<CollectItem>()
            .AnyAsync(
                x => x.Id == dto.Id && x.IsDeleted,
                cancellationToken: cancellation);

        return !result;
    }
}
