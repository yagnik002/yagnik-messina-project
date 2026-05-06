using Rishvi.Modules.StudioDevices.Models;
using Rishvi.Modules.StudioDevices.Models.DTOs;

namespace Rishvi.Modules.StudioDevices.Validators;

public class StudioDevicesCreateValidator : RishviAbstractValidator<StudioDevicesCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public StudioDevicesCreateValidator(IUnitOfWork unitOfWork)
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
        StudioDevicesCreateDto dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<StudioDevice>()
            .AnyAsync(s => s.StudioId == dto.StudioId || s.DeviceId == dto.DeviceId, cancellationToken: cancellation);

        return !result;
    }
}
