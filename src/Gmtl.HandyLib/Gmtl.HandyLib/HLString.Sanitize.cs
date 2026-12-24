#if NET8_0_OR_GREATER
using System;
using System.Collections.Generic;
using Ganss.Xss;

namespace Gmtl.HandyLib
{
    public static partial class HLString
    {
        // Unsupported elements keep their text, except these: their content is code or was never meant to be shown.
        private static readonly HashSet<string> _tagsRemovedWithContent = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "applet", "embed", "iframe", "math", "noembed", "noframes", "noscript", "object", "plaintext",
            "script", "style", "svg", "template", "textarea", "title", "xmp"
        };

        // Configured once and never mutated afterwards, so Sanitize can be called from many threads.
        private static readonly Lazy<HtmlSanitizer> _memoSanitizer = new Lazy<HtmlSanitizer>(CreateMemoSanitizer);

        /// <summary>
        /// Allow-list sanitizer for rich-text (memo) values. Keeps the tags span, div, p, br, h1-h6, ul, ol, li,
        /// b, strong, i, em, italic and u, with the attributes style and class. Other elements are removed but
        /// their text is kept, except elements such as script, style or iframe, which are removed with their content.
        /// Returns input unchanged when it is null or empty. Available on .NET 8 and later.
        /// </summary>
        public static string SanitizeMemoHtml(this string input)
        {
            return string.IsNullOrEmpty(input) ? input : _memoSanitizer.Value.Sanitize(input);
        }

        /// <summary>
        /// Sanitizes untrusted text with <see cref="SanitizeMemoHtml"/> and converts its line breaks with
        /// <see cref="StringToHtml"/>. The result can be rendered as raw HTML. Available on .NET 8 and later.
        /// </summary>
        public static string ToSafeHtml(this string input)
        {
            return string.IsNullOrEmpty(input) ? input : input.SanitizeMemoHtml().StringToHtml();
        }

        private static HtmlSanitizer CreateMemoSanitizer()
        {
            var sanitizer = new HtmlSanitizer();
            sanitizer.AllowedTags.Clear();
            sanitizer.AllowedAttributes.Clear();
            sanitizer.AllowedSchemes.Clear();
            sanitizer.KeepChildNodes = true;
            sanitizer.RemovingTag += (_, e) =>
            {
                if (_tagsRemovedWithContent.Contains(e.Tag.LocalName))
                    e.Tag.InnerHtml = string.Empty;
            };

            foreach (string tag in new[] { "span", "ul", "li", "p", "u", "i", "b", "em", "ol", "strong", "italic", "div", "br", "h1", "h2", "h3", "h4", "h5", "h6" })
                sanitizer.AllowedTags.Add(tag);

            sanitizer.AllowedAttributes.Add("style");
            sanitizer.AllowedAttributes.Add("class");

            return sanitizer;
        }
    }
}
#endif
