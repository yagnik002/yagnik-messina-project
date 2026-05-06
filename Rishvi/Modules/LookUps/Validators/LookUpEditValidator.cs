using FluentValidation.Results;

using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.LookUps.Models.DTOs;

namespace Rishvi.Modules.LookUps.Validators;

public class LookUpEditValidator : RishviAbstractValidator<LookUpEditDto>
{

    private readonly IRepository<LookUp> _lookUpRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LookUpEditValidator(
        IRepository<LookUp> lookUpRepository,
        IUnitOfWork unitOfWork)
    {
        _lookUpRepository = lookUpRepository;
        _unitOfWork = unitOfWork;

        RuleFor(v => v.LookUpMasterId)
            .GreaterThan(0);

        RuleFor(v => v.BrandName)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateBrandName)
            .WithMessage("Already exist");

    }

    private async Task<bool> ValidateBrandName(LookUpEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.LookUpMasterId == dto.LookUpMasterId
                && s.BrandName == dto.BrandName, cancellation);

        return !result;
    }

    protected override bool PreValidate(ValidationContext<LookUpEditDto> context, ValidationResult result)
    {
        var entity = _lookUpRepository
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
