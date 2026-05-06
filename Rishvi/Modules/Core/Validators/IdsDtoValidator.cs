namespace Rishvi.Modules.Core.Validators;

public class IdsDtoValidator : AbstractValidator<IdsDto>
{
    
    public IdsDtoValidator()
    {
        RuleFor(x => x.Ids)
            .NotNull()
            .WithMessage(Messages.Common_Delete_Ids_Null) 
            .Must(ids => ids.Any())
            .WithMessage(Messages.Common_Delete_Ids_Empty); 
    }
}
