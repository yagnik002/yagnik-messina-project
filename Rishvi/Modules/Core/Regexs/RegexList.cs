using System.Text.RegularExpressions;

namespace Rishvi.Modules.Core.Regexs;

public static partial class RegexList
{
    [GeneratedRegex(@"[^a-zA-Z0-9 .,'""\-–—%&:/|()°!@#$^*+?{}\[\];<>_~=`’]")]
    public static partial Regex AiSteticCleanStringRegex();
    
    [GeneratedRegex(@"\\[nrtb]")]
    public static partial Regex EscapeSequencesRegex();
}
