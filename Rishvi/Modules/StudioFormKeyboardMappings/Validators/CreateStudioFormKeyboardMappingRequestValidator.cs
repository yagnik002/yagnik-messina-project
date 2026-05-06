using Rishvi.Modules.StudioFormKeyboardMappings.Models;
using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Validators;

public class CreateStudioFormKeyboardMappingRequestValidator 
    : RishviAbstractValidator<CreateStudioFormKeyboardMappingRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudioFormKeyboardMappingRequestValidator(IUnitOfWork unitOfWork)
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
        CreateStudioFormKeyboardMappingRequest dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<StudioFormKeyboardMapping>()
            .AnyAsync(
                s => s.StudioFormComponentId == dto.StudioFormComponentId ||
                s.KeyCombination.ToLower() == dto.KeyCombination.ToLower(), 
                cancellationToken: cancellation);
        
        return !result;
    }
}
