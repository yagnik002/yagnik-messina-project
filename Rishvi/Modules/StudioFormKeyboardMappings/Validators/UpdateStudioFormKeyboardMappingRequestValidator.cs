using Rishvi.Modules.StudioFormKeyboardMappings.Models;
using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Validators;

public class UpdateStudioFormKeyboardMappingRequestValidator 
    : RishviAbstractValidator<UpdateStudioFormKeyboardMappingRequest>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateStudioFormKeyboardMappingRequestValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
            
        RuleFor(v => v.KeyCombination)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateKeyCombinationAndStudioFormComponentId)
            .WithMessage("KeyCombination or StudioFormComponent already exist.");
    }

    private async Task<bool> ValidateKeyCombinationAndStudioFormComponentId(
        UpdateStudioFormKeyboardMappingRequest dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<StudioFormKeyboardMapping>()
            .AnyAsync(
                s => s.Id != dto.Id 
                     && (s.KeyCombination.ToLower() == dto.KeyCombination.ToLower() 
                         || s.StudioFormComponentId == dto.StudioFormComponentId), 
                cancellationToken: cancellation);

        return !result;
    }
}
