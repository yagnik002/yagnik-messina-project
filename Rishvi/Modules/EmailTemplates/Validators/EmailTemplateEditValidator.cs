using System.Text.RegularExpressions;

using Rishvi.Modules.EmailTemplates.Admin.Models.DTOs;
using Rishvi.Modules.EmailTemplates.Models;

namespace Rishvi.Modules.EmailTemplates.Validators;

public class EmailTemplateEditValidator : AbstractValidator<EmailTemplateEditDto>
{
    private static readonly Regex EmailRegex = new Regex(
    @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z",
    RegexOptions.IgnoreCase);
    public EmailTemplateEditValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.Subject)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.Content)
            .NotEmpty();

        RuleFor(v => v.FromName)
            .MaximumLength(100);

        RuleFor(v => v.TemplateType)
            .NotEmpty();

        RuleFor(v => v.FromEmail)
            .MaximumLength(256)
            .EmailAddress()
            .When(w => w.FromEmail != "");

        RuleFor(v => v.ToEmail)
            .NotEmpty()
            .WhenAsync(CheckTemplateAsync)
            .MustAsync(ValidateEmailsAsync)
            .WithMessage("'To Email' is invalid");

        RuleFor(v => v.CcEmail)
            .MustAsync(ValidateEmailsAsync)
            .WhenAsync(CheckCcEmailAsync)
            .WithMessage("'Cc Email' is invalid");

        RuleFor(v => v.BccEmail)
            .MustAsync(ValidateEmailsAsync)
            .WhenAsync(CheckBccEmailAsync)
            .WithMessage("'Bcc Email' is invalid");
    }

    private static async Task<bool> CheckBccEmailAsync(EmailTemplateEditDto dto, CancellationToken cancellation)
    {
        return await Task.FromResult(dto.BccEmail != string.Empty);
    }

    private static async Task<bool> CheckCcEmailAsync(EmailTemplateEditDto dto, CancellationToken cancellation)
    {
        return await Task.FromResult(dto.CcEmail != string.Empty);
    }

    private static async Task<bool> CheckTemplateAsync(EmailTemplateEditDto dto, CancellationToken cancellation)
    {
        return await Task.FromResult(dto.TemplateType == TemplateType.Admin);
    }

    private static async Task<bool> ValidateEmailsAsync(string email, CancellationToken cancellation)
    {
        if (string.IsNullOrEmpty(email))
        {
            return true;
        }

        var emails = email.Trim().TrimEnd(',').Split(',');

        return await Task.FromResult(emails.All(item => EmailRegex.IsMatch(item.Trim())));
    }
}
