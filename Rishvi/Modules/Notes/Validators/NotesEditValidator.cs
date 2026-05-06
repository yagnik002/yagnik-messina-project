using Rishvi.Modules.Notes.Models.DTOs;

namespace Rishvi.Modules.Notes.Validators;

public class NotesEditValidator : RishviAbstractValidator<NotesEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public NotesEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.NoteName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(NotesName)
            .WithMessage("Notes is already exist");
    }

    private async Task<bool> NotesName(NotesEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Models.Notes>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.NoteName == dto.NoteName, cancellation);

        return !result;
    }
}
