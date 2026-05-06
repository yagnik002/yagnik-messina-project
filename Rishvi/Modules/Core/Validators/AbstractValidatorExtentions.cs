namespace Rishvi.Modules.Core.Validators;

/// <summary>
/// Provides extension methods for validating instances using FluentValidation's AbstractValidator.
/// </summary>
public static class AbstractValidatorExtension
{
    /// <summary>
    /// Validates the specified instance using the provided validator and returns a Result object.
    /// </summary>
    /// <typeparam name="TInstance">The type of the instance to validate.</typeparam>
    /// <param name="validator">The validator to use for validation.</param>
    /// <param name="instance">The instance to validate.</param>
    /// <returns>A Result object indicating the success or failure of the validation.</returns>
    public static Result ValidateResult<TInstance>(this AbstractValidator<TInstance> validator, TInstance instance)
    {
        var results = validator.Validate(instance);

        if (results.IsValid)
        {
            return new Result().SetSuccess();
        }

        if (results.Errors.Count == 1 && results.Errors.First().PropertyName == "")
        {
            return new Result().SetError(results.Errors.First().ErrorMessage);
        }

        var result = new Result().SetError("Marked red fields are mandatory.");

        foreach (var validationFailure in results.Errors)
        {
            if (!result.Errors.ContainsKey(validationFailure.PropertyName))
            {
                result.Errors.Add(validationFailure.PropertyName, validationFailure.ErrorMessage);
            }
        }

        return result;
    }

    /// <summary>
    /// Asynchronously validates the specified instance using the provided validator and returns a Result object.
    /// </summary>
    /// <typeparam name="TInstance">The type of the instance to validate.</typeparam>
    /// <param name="validator">The validator to use for validation.</param>
    /// <param name="instance">The instance to validate.</param>
    /// <returns>A Task representing the asynchronous operation, with a Result object indicating the success or failure of the validation.</returns>
    public static async Task<Result> ValidateResultAsync<TInstance>(this AbstractValidator<TInstance> validator, TInstance instance)
    {
        var results = await validator.ValidateAsync(instance);

        if (results.IsValid)
        {
            return new Result().SetSuccess();
        }

        if (results.Errors.Count == 1 && results.Errors.First().PropertyName == "")
        {
            return new Result().SetError(results.Errors.First().ErrorMessage);
        }

        var result = new Result().SetError("Marked red fields are mandatory.");

        foreach (var validationFailure in results.Errors)
        {
            if (!result.Errors.ContainsKey(validationFailure.PropertyName))
            {
                result.Errors.Add(validationFailure.PropertyName, validationFailure.ErrorMessage);
            }
        }

        return result;
    }
}
