using Rishvi.Modules.Devices.Models;
using Rishvi.Modules.Devices.Models.DTOs;

namespace Rishvi.Modules.Devices.Validators;

public class DevicesCreateValidator : RishviAbstractValidator<DevicesCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public DevicesCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.DeviceId)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(Device)
            .WithMessage("Device already exist");
    }

    private async Task<bool> Device(
        DevicesCreateDto dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<Device>()
            .AnyAsync(s => s.DeviceId == dto.DeviceId, cancellationToken: cancellation);

        return !result;
    }
}
