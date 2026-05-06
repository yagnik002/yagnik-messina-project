using Rishvi.Modules.StudioDevices.Models;
using Rishvi.Modules.StudioDevices.Models.DTOs;

namespace Rishvi.Modules.StudioDevices.Validators;

public class StudioDevicesEditValidator : RishviAbstractValidator<StudioDevicesEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public StudioDevicesEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.DeviceId)
            .NotEmpty()
            .WithMessage("DeviceId is required");
        
        RuleFor(v => v.StudioId)
            .NotEmpty()
            .WithMessage("StudioId is required");

        RuleFor(v => v)
            .MustAsync(StudioDevice)
            .WithMessage("Given StudioId or DeviceId already exist");
    }

    private async Task<bool> StudioDevice(
        StudioDevicesEditDto dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<StudioDevice>()
            .AnyAsync(
                s => s.Id != dto.Id 
                           && (s.DeviceId == dto.DeviceId 
                               || s.StudioId == dto.StudioId), 
                cancellationToken: cancellation);

        return !result;
    }
}
