using Rishvi.Modules.BrandTagsManagement.Models.DTOs;

namespace Rishvi.Modules.BrandTagsManagement.Validators;

public class BrandTagsCreateValidator : RishviAbstractValidator<BrandTagsCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public BrandTagsCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.BrandId)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v)
            .MustAsync(BrandId)
            .WithMessage("BrandName is already exist");

    }
    private async Task<bool> BrandId(BrandTagsCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Models.BrandTags>()
            .AnyAsync(s => s.Brand.LookUpMasterId == 1 && s.Brand.Id.ToString().ToUpper() == dto.BrandId.ToString().ToUpper(), cancellation);

        return !result;
    }
}
