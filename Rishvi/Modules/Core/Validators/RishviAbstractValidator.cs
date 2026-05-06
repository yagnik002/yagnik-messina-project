using System.Collections;

using FluentValidation.Results;

namespace Rishvi.Modules.Core.Validators;

/// <summary>
/// Abstract base class for validators in the Rishvi application.
/// </summary>
/// <typeparam name="T">The type of object to validate.</typeparam>
public abstract class RishviAbstractValidator<T> : AbstractValidator<T>, IValidator<T>, IValidator, IEnumerable<IValidationRule>, IEnumerable
{

    /// <summary>
    /// Validates if the instance to validate is not null and if it is a list of integers, ensures it is not empty.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="result">The validation result to add errors to.</param>
    /// <returns>True if the instance is valid, otherwise false.</returns>

    /// <summary>
    private static bool BlankInstancePreValidate(ValidationContext<T> context, ValidationResult result)
    {
        if (context.InstanceToValidate == null)
        {
            result.Errors.Add(new ValidationFailure("", "Please ensure a model was supplied."));
            return false;
        }

        if (context.InstanceToValidate.GetType() == typeof(List<int>))
        {
            var intList = (IList<int>)context.InstanceToValidate;
            if (!intList.Any())
            {
                result.Errors.Add(new ValidationFailure("", Messages.SelectAtLeastOneItemFromList));
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Validates the specified context.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <returns>The validation result.</returns>
    public override ValidationResult Validate(ValidationContext<T> context)
    {
        var result = new ValidationResult();
        if (!BlankInstancePreValidate(context, result))
        {
            return result;
        }

        result = base.Validate(context);
        if (!result.IsValid)
        {
            return result;
        }

        PostValidate(context, result);

        return result;
    }

    /// <summary>
    /// Performs additional validation after the main validation has been completed.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="result">The validation result.</param>
    protected virtual void PostValidate(ValidationContext<T> context, ValidationResult result) { }
}
