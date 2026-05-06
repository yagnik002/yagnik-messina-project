using Rishvi.Modules.ReleaseNotes.Models;
using Rishvi.Modules.ReleaseNotes.Models.DTOs;

namespace Rishvi.Modules.ReleaseNotes.Validators;

public class ReleaseNoteCreateValidator : RishviAbstractValidator<ReleaseNoteCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public ReleaseNoteCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Title)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(v => v.Note)
            .NotEmpty();

        RuleFor(v => v.ReleaseDate)
            .NotEmpty();

        RuleFor(v => v)
            .MustAsync(ReleaseNote)
            .WithMessage("Release note already exist with this title");
    }

    private async Task<bool> ReleaseNote(
        ReleaseNoteCreateDto dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<ReleaseNote>()
            .AnyAsync(s => s.Title == dto.Title, cancellationToken: cancellation);

        return !result;
    }
}
