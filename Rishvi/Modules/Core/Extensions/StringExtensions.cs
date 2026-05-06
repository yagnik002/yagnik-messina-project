using System.Text.RegularExpressions;

namespace Rishvi.Modules.Core.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="string"/> class.
/// </summary>
public static partial class StringExtensions
{


    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex InvalidCharsRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultipleSpacesRegex();

    [GeneratedRegex(@"\s")]
    private static partial Regex SpaceToHyphenRegex();

    [GeneratedRegex("<(.|\\n)*?>")]
    private static partial Regex HtmlTagRegex();

    [GeneratedRegex(@"(?<=[\w]{2})[\w\-._+%\\]*(?=[\w]{2}@)|(?<=@[\w]{1})[\w\-_+%]*(?=\.)")]
    private static partial Regex EmailMaskRegex();
    /// <summary>
    /// Converts the string to lower case if it is not null.
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public static string NullSafeToLower(this string s)
    {
        s ??= string.Empty;

        return s.ToLower();
    }

    /// <summary>
    /// Generates a slug from the specified phrase.
    /// </summary>
    /// <param name="phrase"></param>
    /// <returns></returns>
    public static string GenerateSlug(this string phrase)
    {
        var str = phrase.RemoveAccent().ToLower();

        // invalid chars
        str = InvalidCharsRegex().Replace(str, "");

        // convert multiple spaces into one space
        str = MultipleSpacesRegex().Replace(str, " ").Trim();

        // cut and trim
        str = str.Length <= 45 ? str : str[..45].Trim();

        // hyphens
        return SpaceToHyphenRegex().Replace(str, "-");
    }

    /// <summary>
    /// Removes the accent from the specified text.
    /// </summary>
    /// <param name="txt"></param>
    /// <returns></returns>
    public static string RemoveAccent(this string txt)
    {
        var bytes = System.Text.Encoding.GetEncoding("Cyrillic").GetBytes(txt);

        return System.Text.Encoding.ASCII.GetString(bytes);
    }

    /// <summary>
    /// Trims the specified value from the end of the string.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string TrimEnd(this string source, string value)
    {
        return !source.EndsWith(value)
            ? source
            : source.Remove(source.LastIndexOf(value, StringComparison.Ordinal));
    }

    /// <summary>
    /// Strips the HTML tags from the specified text.
    /// </summary>
    /// <param name="txt"></param>
    /// <returns></returns>
    public static string StripHtml(this string txt)
    {
        return !string.IsNullOrEmpty(txt)
            ? HtmlTagRegex().Replace(txt, string.Empty)
            : string.Empty;
    }

    /// <summary>
    /// Generates an order number from the specified order ID and prefix.
    /// </summary>
    /// <param name="orderId"></param>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public static string GenerateOrderNumber(this int orderId, string prefix)
    {
        return orderId > 0 ? prefix + orderId.ToString("000000000") : string.Empty;
    }

    /// <summary>
    /// Generates an email mask from the specified email.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public static string GenerateEmailMask(this string email)
    {       
        if (!email.Contains('@'))
            return new string('*', email.Length);

        var usernameLength = email.Split('@')[0].Length;

        if (usernameLength < 4)
            return "*@*.*";

        return EmailMaskRegex().Replace(email, m => new string('*', m.Length));
    }
}
