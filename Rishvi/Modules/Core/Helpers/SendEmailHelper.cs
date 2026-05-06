using Rishvi.Modules.Configurations.Models.Configs;

using System.Net.Mail;
using System.Net.Mime;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for sending email.
/// </summary>
public class SendEmailHelper : LinnworksMacroHelpers.LinnworksMacroBase
{
    /// <summary>
    /// Sends the email.
    /// </summary>
    /// <param name="toName"></param>
    /// <param name="toEmail"></param>
    /// <param name="title"></param>
    /// <param name="body"></param>
    /// <param name="mailSetting"></param>
    /// <param name="fileText"></param>
    /// <param name="fileName"></param>
    /// <param name="isCSVAttachment"></param>
    /// <returns></returns>
    public static bool SendEmail(
        string toName,
        string toEmail,
        string title,
        string body,
        MailSetting mailSetting,
        string fileText,
        string fileName,
        bool isCSVAttachment)
    {
        MailMessage message = new(mailSetting.FromEmail, toEmail)
        {
            Subject = title,
            Body = body,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };

        MailAddress copy1 = new("info@rishvi.co.uk");
        MailAddress copy2 = new("manoj@rishvi.co.uk");

        message.CC.Add(copy1);
        message.CC.Add(copy2);

        if (!string.IsNullOrEmpty(fileText))
        {
            byte[] filebytes = Encoding.UTF8.GetBytes(fileText);
            MemoryStream stream = new(filebytes);

            //Add a new attachment to the E-mail message, using the correct MIME type
            if (isCSVAttachment)
            {
                Attachment attachment = new(stream, new ContentType("text/csv"));
                attachment.Name = fileName;
                message.Attachments.Add(attachment);
            }
            else
            {
                Attachment attachment = new(stream, new ContentType("text/plain"));
                attachment.Name = fileName;
                message.Attachments.Add(attachment);
            }
        }

        SmtpClient client = new(mailSetting.Host, mailSetting.Port);
        NetworkCredential basicCredential1 = new(mailSetting.Username, mailSetting.Password);
        client.EnableSsl = mailSetting.EnableSsl;
        client.UseDefaultCredentials = false;
        client.Credentials = basicCredential1;

        client.Send(message);

        return true;
    }
}
