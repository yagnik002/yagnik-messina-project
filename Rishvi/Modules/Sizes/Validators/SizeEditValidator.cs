using FluentValidation.Results;

using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.Sizes.Models.DTOs;

namespace Rishvi.Modules.Sizes.Validators;

public class SizeEditValidator : RishviAbstractValidator<SizeEditDto>
{
    private readonly IRepository<Size> _sizeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SizeEditValidator(
        IRepository<Size> sizeRepository,
        IUnitOfWork unitOfWork)
    {
        _sizeRepository = sizeRepository;
        _unitOfWork = unitOfWork;

        RuleFor(v => v.SizeName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateSizeName)
            .WithMessage("Size is already exist");

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");
    }

    private async Task<bool> ValidateCategoryId(SizeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2, cancellation);

        return result;
    }

    private async Task<bool> ValidateSizeName(SizeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Size>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.SizeName == dto.SizeName, cancellation);

        return !result;
    }

    protected override bool PreValidate(ValidationContext<SizeEditDto> context, ValidationResult result)
    {
        var entity = _sizeRepository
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
