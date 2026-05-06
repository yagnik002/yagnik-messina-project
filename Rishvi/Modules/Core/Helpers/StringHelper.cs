using System.Text.RegularExpressions;

using Rishvi.Modules.Core.Regexs;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for string.
/// </summary>
public static class StringHelper
{
    private static readonly Random _random = new();
    /// <summary>
    /// Generates a random string.
    /// </summary>
    /// <param name="length"></param>
    /// <returns></returns>
    public static string RandomString(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[_random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// Prepares the address line 3.
    /// </summary>
    /// <param name="city"></param>
    /// <param name="state"></param>
    /// <param name="zip"></param>
    /// <returns></returns>
    public static string PrepareAddressLine3(string city, string state, string zip)
    {
        var addressLine3 = !string.IsNullOrWhiteSpace(city) ? $"{city}, " : string.Empty;

        addressLine3 += !string.IsNullOrWhiteSpace(state) ? $"{state}, " : string.Empty;

        if (!string.IsNullOrWhiteSpace(zip))
        {
            addressLine3 += $"{zip}, ";
        }

        if (!string.IsNullOrWhiteSpace(addressLine3) && addressLine3.Length > 1)
        {
            addressLine3 = addressLine3[0..^2];
        }

        return addressLine3;
    }

    /// <summary>
    /// Prepares the address line 1.
    /// </summary>
    /// <param name="addressLine1"></param>
    /// <param name="addressLine2"></param>
    /// <returns></returns>
    public static string PrepareAddressLine1(string addressLine1, string addressLine2)
    {
        var addressLine = !string.IsNullOrWhiteSpace(addressLine1) ? $"{addressLine1}, " : string.Empty;

        addressLine += !string.IsNullOrWhiteSpace(addressLine2) ? $"{addressLine2}, " : string.Empty;

        if (!string.IsNullOrWhiteSpace(addressLine) && addressLine.Length > 1)
        {
            addressLine = addressLine[0..^2];
        }

        return addressLine;
    }

    /// <summary>
    /// Converts the string to integer.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static int[] ToIntArray(this string value)
    {
        return value.ToIntArray(",");
    }

    /// <summary>
    /// Converts the string to integer array.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="separator"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static int[] ToIntArray(this string value, string separator)
    {
        try
        {
            string[] strArray = value.Split(separator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            int[] numArray = new int[strArray.Length];
            for (int index = 0; index < strArray.Length; ++index)
            {
                numArray[index] = Convert.ToInt32(strArray[index]);
            }

            return numArray;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Determines whether the specified value is integer array.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="separator"></param>
    /// <returns></returns>
    public static bool IsIntArray(this string value, string separator)
    {
        try
        {
            string[] strArray = value.Split(separator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            int[] numArray = new int[strArray.Length];
            for (int index = 0; index < strArray.Length; ++index)
            {
                numArray[index] = Convert.ToInt32(strArray[index]);
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Camel case to string.
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static string CamelCaseToString(this string str)
    {
        return Regex.Replace(str, "[a-z][A-Z]", m => ((int)m.Value[0]).ToString() + " " + char.ToLower(m.Value[1]));
    }

    /// <summary>
    /// Camel case split by underscore.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string CamelCaseSplitByUnderscore(this string input)
    {
        return Regex.Replace(input, "([A-Z])", "_$1", RegexOptions.Compiled).Trim().Trim('_');
    }

    /// <summary>
    /// Determines whether the specified value is null or white space.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsNullOrWhiteSpace(this string value)
    {
        return string.IsNullOrEmpty(value) || value.Trim().Length == 0;
    }

    /// <summary>
    /// Determines whether the specified value is email.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsEmail(this string value)
    {
        string regExPattern = "^[A-Z0-9._%+-]+@[A-Z0-9.-]+\\.[A-Z]{2,6}$";
        return value.IsEmail(regExPattern);
    }

    /// <summary>
    /// Determines whether the specified value is email.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="regExPattern"></param>
    /// <returns></returns>
    public static bool IsEmail(this string value, string regExPattern)
    {
        return Regex.Match(value.Trim(), regExPattern, RegexOptions.IgnoreCase).Success;
    }

    /// <summary>
    /// Determines whether the specified value is URL.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsUrl(this string value)
    {
        string regExPattern = "^(?:http:[/][/]|https:[/][/])?([a-zA-Z0-9\\.\\-]+(\\:[a-zA-Z0-9\\.&amp;%\\$\\-]+)*@)?((25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])|([a-zA-Z0-9\\-]+\\.)*[a-zA-Z0-9\\-]+\\.[a-zA-Z]{2,4})(\\:[0-9]+)?(/[^/][a-zA-Z0-9\\.\\,\\?\\'\\\\/\\+&amp;%\\$#\\=~_\\-@]*)*$";
        return value.IsUrl(regExPattern);
    }

    /// <summary>
    /// Determines whether the specified value is URL.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="regExPattern"></param>
    /// <returns></returns>
    public static bool IsUrl(this string value, string regExPattern)
    {
        return Regex.Match(value.Trim(), regExPattern).Success;
    }

    /// <summary>
    /// Determines whether the specified value is in.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="inValue"></param>
    /// <returns></returns>
    public static bool IsIn(this string[] values, string inValue)
    {
        bool flag = false;
        foreach (string str in values)
        {
            if (str.Equals(inValue))
            {
                return true;
            }
        }

        return flag;
    }

    /// <summary>
    /// Determines whether the specified value is in.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="inValues"></param>
    /// <returns></returns>
    public static bool IsIn(this string value, params string[] inValues)
    {
        bool flag = false;
        foreach (string inValue in inValues)
        {
            if (inValue.Equals(value))
            {
                return true;
            }
        }

        return flag;
    }

    /// <summary>
    /// Determines whether the specified value is in.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="inValues"></param>
    /// <returns></returns>
    public static bool Contains(this string value, params string[] inValues)
    {
        bool flag = false;
        foreach (string inValue in inValues)
        {
            if (value.Contains(inValue))
            {
                return true;
            }
        }

        return flag;
    }

    /// <summary>
    /// Determines whether the specified value is boolean.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsBoolean(this string value)
    {
        bool result = false;
        return bool.TryParse(value, out result);
    }

    /// <summary>
    /// Determines whether the specified value is numeric.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="strData"></param>
    /// <returns></returns>
    public static string TrimStart(this string value, string strData)
    {
        if (value.IsNullOrWhiteSpace())
        {
            return string.Empty;
        }

        try
        {
            return value.StartsWith(strData)
                ? value[strData.Length..]
                : value;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }

        return value;
    }

    /// <summary>
    /// Trims the end
    /// </summary>
    /// <param name="value"></param>
    /// <param name="strDatas"></param>
    /// <returns></returns>
    public static string TrimEnd(this string value, params string[] strDatas)
    {
        string str = value;
        if (value.IsNullOrWhiteSpace())
        {
            return string.Empty;
        }

        try
        {
            foreach (string strData in strDatas)
            {
                if (value.EndsWith(strData) && value.IndexOf(strData, value.Length - strData.Length) > 0)
                {
                    str = str.Substring(0, str.Length - strData.Length);
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }

        return str;
    }

    /// <summary>
    /// Determines whether the specified value is numeric.
    /// </summary>
    /// <param name="inputValue"></param>
    /// <param name="letters"></param>
    /// <param name="numbers"></param>
    /// <param name="symbol"></param>
    /// <returns></returns>
    public static bool IsValidChars(
      this string inputValue,
      bool letters,
      bool numbers,
      string symbol)
    {
        bool flag = false;
        StringBuilder stringBuilder = new("");
        stringBuilder.Append("^[");
        if (!letters && !numbers && symbol == "")
        {
            return false;
        }

        if (letters)
        {
            stringBuilder.Append("a-zA-Z");
        }

        if (numbers)
        {
            stringBuilder.Append("0-9");
        }

        if (symbol != "")
        {
            symbol = symbol.Replace("\\", "\\\\");
            symbol = symbol.Replace(" ", "\\ ");
            symbol = symbol.Replace(".", "\\.");
            symbol = symbol.Replace("(", "\\(");
            symbol = symbol.Replace(")", "\\)");
            symbol = symbol.Replace("[", "\\[");
            symbol = symbol.Replace("]", "\\]");
            stringBuilder.Append(symbol);
        }

        if (new Regex(stringBuilder.ToString() + "]+$").IsMatch(inputValue))
        {
            flag = true;
        }

        return flag;
    }

    /// <summary>
    /// Removes the specified value.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="strValue"></param>
    /// <returns></returns>
    public static string Remove(this string value, string strValue)
    {
        return value.Replace(strValue, string.Empty);
    }

    /// <summary>
    /// Removes the HTML.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string RemoveHtml(this string value)
    {
        return Regex.Replace(value, "<[^>]*>", string.Empty);
    }

    /// <summary>
    /// Removes the HTML.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="onlyAllowTags"></param>
    /// <returns></returns>
    public static string RemoveHtml(this string value, string onlyAllowTags)
    {
        string pattern = "</?(?(?=" + onlyAllowTags + ")notag|[a-zA-Z0-9]+)(?:\\s[a-zA-Z0-9\\-]+=?(?:([\"']?).*?\\1?)?)*\\s*/?>";
        return Regex.Replace(value, pattern, "");
    }

    /// <summary>
    /// Takes the chars.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="length"></param>
    /// <returns></returns>
    public static string TakeChars(this string value, int length)
    {
        return value.Length <= length
            ? value
            : value.Substring(0, length);
    }

    /// <summary>
    /// Takes the chars.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="length"></param>
    /// <param name="ifExtraThenAddChars"></param>
    /// <returns></returns>
    public static string TakeChars(this string value, int length, string ifExtraThenAddChars)
    {
        return value.Length <= length
            ? value
            : value.Substring(0, length) + ifExtraThenAddChars;
    }
    
    /// <summary>
    /// Cleans the input from AIStetic with the following regex
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string CleanAiSteticString(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Remove literal escape sequences (\n, \r, \t, \b etc.)
        string cleaned = RegexList.EscapeSequencesRegex().Replace(input, string.Empty);

        // Remove real newlines, carriage returns, tabs
        cleaned = cleaned.Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("\b", "");

        // Run main whitelist regex
        return RegexList.AiSteticCleanStringRegex().Replace(cleaned, string.Empty);
    }
}
