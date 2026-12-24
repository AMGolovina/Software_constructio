using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace Analysis.Services;

/// <summary>Строит SVG-облако слов из частот слов текстовой работы.</summary>
public static class WordCloud
{
    public static string Generate(byte[] content)
    {
        string text;
        try
        {
            text = new UTF8Encoding(false, true).GetString(content);
        }
        catch (DecoderFallbackException)
        {
            text = "";
        }

        var words = Regex.Matches(text.ToLowerInvariant(), @"\p{L}[\p{L}\p{M}]{1,39}")
            .Select(match => match.Value).GroupBy(word => word)
            .Select(group => (Word: group.Key, Count: group.Count()))
            .OrderByDescending(entry => entry.Count).ThenBy(entry => entry.Word).Take(28).ToArray();

        StringBuilder output = new();
        using XmlWriter writer = XmlWriter.Create(output, new XmlWriterSettings { OmitXmlDeclaration = true });
        writer.WriteStartElement("svg", "http://www.w3.org/2000/svg");
        writer.WriteAttributeString("viewBox", "0 0 760 420");
        writer.WriteStartElement("rect", "http://www.w3.org/2000/svg");
        writer.WriteAttributeString("width", "760"); writer.WriteAttributeString("height", "420");
        writer.WriteAttributeString("fill", "#f7fafc"); writer.WriteEndElement();

        if (words.Length == 0)
        {
            Draw(writer, "Нет слов в тексте UTF-8", 30, 210, 26, "#526574");
        }
        else
        {
            string[] colors = { "#1d4ed8", "#0f766e", "#4338ca", "#334155", "#0369a1" };
            int x = 25, y = 55, rowHeight = 0;
            for (int i = 0; i < words.Length; i++)
            {
                int size = 17 + (int)(28.0 * words[i].Count / words[0].Count);
                // Длинные слова уменьшаем, чтобы они целиком помещались на холсте.
                size = Math.Min(size, Math.Max(12, 700 / Math.Max(1, words[i].Word.Length)));
                int width = (int)Math.Ceiling(words[i].Word.Length * size * 0.9) + 22;
                if (x + width > 735)
                {
                    x = 25;
                    y += rowHeight + 20;
                    rowHeight = 0;
                }
                if (y + size > 405) break;
                Draw(writer, words[i].Word, x, y, size, colors[i % colors.Length]);
                x += width;
                rowHeight = Math.Max(rowHeight, size);
            }
        }

        writer.WriteEndElement();
        writer.Flush();
        return output.ToString();
    }

    private static void Draw(XmlWriter writer, string word, int x, int y, int size, string color)
    {
        writer.WriteStartElement("text", "http://www.w3.org/2000/svg");
        writer.WriteAttributeString("x", x.ToString()); writer.WriteAttributeString("y", y.ToString());
        writer.WriteAttributeString("font-size", size.ToString()); writer.WriteAttributeString("font-family", "sans-serif");
        writer.WriteAttributeString("fill", color);
        writer.WriteString(word);
        writer.WriteEndElement();
    }
}
