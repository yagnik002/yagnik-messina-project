using System.Xml.Linq;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for tags.
/// </summary>
public static class TagHelper
{
    /// <summary>
    /// Converts the json to string tag.
    /// </summary>
    /// <param name="stringTag"></param>
    /// <returns></returns>
    public static string StringTagToJson(string stringTag)
    {
        try
        {
            if (string.IsNullOrEmpty(stringTag))
            {
                return "";
            }

            List<TagList> tagList = new List<TagList>();
            XDocument xDocument = XDocument.Parse("<div>" + stringTag + "</div>");
            XElement root = xDocument.Root;
            List<KeyValueDto> tag;

            foreach (var element in root.Elements())
            {
                tag = new List<KeyValueDto>();
                foreach (XAttribute xAttribute in element.Attributes())
                {
                    tag.Add(new KeyValueDto
                    {
                        Key = Convert.ToString(xAttribute.Name),
                        Value = xAttribute.Value,
                    });
                }

                tagList.Add(new TagList
                {
                    Tag = tag
                });
            }

            return JsonConvert.SerializeObject(tagList);
        }
        catch (Exception)
        {
            return "";
        }
    }
}

/// <summary>
/// Tag list.
/// </summary>
public class TagList
{
    public List<KeyValueDto> Tag { get; set; }
}
