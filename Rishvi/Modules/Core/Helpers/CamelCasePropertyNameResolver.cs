using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

using FluentValidation.Internal;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to resolve property names to camel case.
/// </summary>
public static class CamelCasePropertyNameResolver
{
    /// <summary>
    /// Resolves the property name to camel case.
    /// </summary>
    /// <param name="type"></param>
    /// <param name="memberInfo"></param>
    /// <param name="expression"></param>
    /// <returns></returns>
    public static string ResolvePropertyName(
        Type type,
        MemberInfo memberInfo,
        LambdaExpression expression)
    {
        return ToCamelCase(DefaultPropertyNameResolver( memberInfo, expression));
    }

    /// <summary>
    /// Default property name resolver.
    /// </summary>
    /// <param name="type"></param>
    /// <param name="memberInfo"></param>
    /// <param name="expression"></param>
    /// <returns></returns>
    private static string DefaultPropertyNameResolver(
        
        MemberInfo memberInfo,
        LambdaExpression expression)
    {
        if (expression != null)
        {
            var chain = PropertyChain.FromExpression(expression);
            if (chain.Count > 0)
            {
                return chain.ToString();
            }
        }

        return memberInfo != null ? memberInfo.Name : null;
    }

    /// <summary>
    /// Converts the string to camel case.
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    private static string ToCamelCase(string s)
    {
        if (string.IsNullOrEmpty(s) || !char.IsUpper(s[0]))
        {
            return s;
        }

        var chars = s.ToCharArray();

        for (var i = 0; i < chars.Length; i++)
        {
            if (i == 1 && !char.IsUpper(chars[i]))
            {
                break;
            }

            var hasNext = i + 1 < chars.Length;

            if (i > 0 && hasNext && !char.IsUpper(chars[i + 1]))
            {
                break;
            }

            chars[i] = char.ToLower(chars[i], CultureInfo.InvariantCulture);
        }

        return new string(chars);
    }
}
