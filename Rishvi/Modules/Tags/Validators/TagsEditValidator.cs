using Rishvi.Modules.Tags.Models.DTOs;

namespace Rishvi.Modules.Tags.Validators;

public class TagsEditValidator : RishviAbstractValidator<TagsEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public TagsEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.TagsName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(TagsName)
            .WithMessage("Tags is already exist");
    }

    private async Task<bool> TagsName(TagsEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Models.Tags>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.TagsName == dto.TagsName, cancellation);

        return !result;
    }
}
