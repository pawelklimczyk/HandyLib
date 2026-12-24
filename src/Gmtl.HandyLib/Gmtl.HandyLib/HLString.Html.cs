using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Gmtl.HandyLib
{
    public static partial class HLString
    {
        private static readonly HashSet<string> _htmlVoidTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr"
        };

        /// <summary>
        /// Converts line breaks to &lt;br /&gt;. Line breaks inside HTML elements are left as they are.
        /// Returns input unchanged when it is null or empty.
        /// </summary>
        /// <remarks>
        /// This method does not encode or sanitize anything: do not render its result for untrusted input.
        /// </remarks>
        public static string StringToHtml(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // No tag-like pattern (no space between '<' or '</' and the tag name): plain text.
            if (!Regex.IsMatch(input, @"</?[a-zA-Z][^>]*>"))
                return input.Replace("\r\n", "<br />").Replace("\n", "<br />").Replace("\r", "<br />");

            var result = new StringBuilder(input.Length);
            int depth = 0;

            for (int i = 0; i < input.Length; i++)
            {
                char current = input[i];

                if (current == '<')
                {
                    int closeIndex = input.IndexOf('>', i);
                    if (closeIndex >= 0)
                    {
                        string tag = input.Substring(i, closeIndex - i + 1);
                        depth = NextHtmlDepth(tag, depth);
                        result.Append(tag);
                        i = closeIndex;
                        continue;
                    }
                }

                if (depth == 0 && (current == '\r' || current == '\n'))
                {
                    if (current == '\r' && i + 1 < input.Length && input[i + 1] == '\n')
                        i++;

                    result.Append("<br />");
                    continue;
                }

                result.Append(current);
            }

            return result.ToString();
        }

        /// <summary>
        /// Plain text of an HTML value: tags are removed and entities (such as &amp;amp;) are decoded.
        /// Returns input unchanged when it is null or empty.
        /// </summary>
        /// <remarks>The result is not safe as HTML; encode it on output.</remarks>
        public static string ToPlainText(this string input)
        {
            return string.IsNullOrEmpty(input) ? input : System.Net.WebUtility.HtmlDecode(input.StripHtml());
        }

        private static int NextHtmlDepth(string tag, int depth)
        {
            string inner = tag.Substring(1, tag.Length - 2).Trim();

            if (inner.Length == 0 || inner[0] == '!' || inner[0] == '?')
                return depth;

            if (inner[0] == '/')
                return Math.Max(depth - 1, 0);

            int nameEnd = inner.IndexOfAny(new[] { ' ', '/', '\t', '\r', '\n' });
            string name = nameEnd >= 0 ? inner.Substring(0, nameEnd) : inner;

            if (name.Length == 0 || inner[inner.Length - 1] == '/' || _htmlVoidTags.Contains(name))
                return depth;

            return depth + 1;
        }
    }
}
