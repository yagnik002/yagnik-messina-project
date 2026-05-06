using System.Linq;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to generate random strings.
/// </summary>
public static class RandomString
{
    /// <summary>
    /// Generates a random string.
    /// </summary>
    /// <param name="intLength"></param>
    /// <returns></returns>
    public static string Generate(int intLength)
    {
        var empty = new StringBuilder(intLength);
        var strArray = new[]
        {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "A",
            "B",
            "C",
            "D",
            "E",
            "F",
            "G",
            "H",
            "I",
            "J",
            "K",
            "L",
            "M",
            "N",
            "O",
            "P",
            "Q",
            "R",
            "S",
            "T",
            "U",
            "V",
            "W",
            "X",
            "Y",
            "Z",
            "a",
            "b",
            "c",
            "d",
            "e",
            "f",
            "g",
            "h",
            "i",
            "j",
            "k",
            "l",
            "m",
            "n",
            "o",
            "p",
            "q",
            "r",
            "s",
            "t",
            "u",
            "v",
            "w",
            "x",
            "y",
            "z"
        };

        var random = new Random((int)DateTime.Now.Ticks);

        if (intLength < 4)
        {
            intLength = 4;
        }

        for (int i = 0; i < intLength; i++)
        {
            empty.Append(strArray[random.Next(1, strArray.Length)]);
        }

        return empty.ToString();
    }

    /// <summary>
    /// Generates a random number.
    /// </summary>
    /// <param name="intLength"></param>
    /// <returns></returns>
    public static string NumberGenerate(int intLength)
    {
        var empty = new StringBuilder(intLength);
        var strArray = new[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        
        var random = new Random((int)DateTime.Now.Ticks);

        if (intLength < 4)
        {
            intLength = 4;
        }

        for (int i = 0; i < intLength; i++)
        {
            empty.Append(strArray[random.Next(1, strArray.Length)]);
        }

        return empty.ToString();
    }
}
