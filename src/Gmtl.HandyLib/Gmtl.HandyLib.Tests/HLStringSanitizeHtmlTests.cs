#if NET8_0_OR_GREATER
using System;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLStringSanitizeHtmlTests
    {
        [Theory]
        [InlineData("<p>Paragraph</p>")]
        [InlineData("<ul><li>Item</li></ul>")]
        [InlineData("<ol><li>jeden</li></ol>")]
        [InlineData("<h1>Header</h1>")]
        [InlineData("<strong>Bold</strong> and <u>underline</u>")]
        [InlineData("<p><strong>Dzień dobry!</strong></p>")]
        [InlineData("<p class=\"x\">Para</p>")]
        [InlineData("Ala <b>ma</b> <em>kota</em>")]
        [InlineData("")]
        [InlineData(null)]
        public void SanitizeMemoHtml_KeepsAllowedFormatting(string input)
        {
            Assert.Equal(input, input.SanitizeMemoHtml());
        }

        [Fact]
        public void SanitizeMemoHtml_KeepsAllowedStyleAttribute()
        {
            var result = "<span style=\"color: red\">Red</span>".SanitizeMemoHtml();

            Assert.Contains("<span", result);
            Assert.Contains("color", result);
            Assert.Contains("Red", result);
        }

        [Theory]
        [InlineData("<scr<script>ipt>alert(1)</scr</script>ipt>")]
        [InlineData("<img src=x onerror=alert(1)>")]
        [InlineData("<svg onload=alert(1)></svg>")]
        [InlineData("<a href=\"jav&#x61;script:alert(1)\">x</a>")]
        [InlineData("<p onclick=\"alert(1)\">x</p>")]
        [InlineData("<p ONERROR=alert(1)>x</p>")]
        [InlineData("<iframe src=\"https://example.com\"></iframe>")]
        [InlineData("<script>alert(1)</script>")]
        [InlineData("<<script>script>alert(1)<</script>/script>")]
        [InlineData("<div onmouseover=alert(1)>x</div>")]
        [InlineData("<font><img src=x onerror=alert(1)></font>")]
        [InlineData("<form><div onclick=alert(1)>x</div></form>")]
        [InlineData("<center><a href=\"javascript:alert(1)\">x</a></center>")]
        [InlineData("<math><mtext><img src=x onerror=alert(1)></mtext></math>")]
        public void SanitizeMemoHtml_RemovesExecutableMarkup(string input)
        {
            var result = input.SanitizeMemoHtml();

            foreach (var forbidden in new[] { "<script", "<iframe", "<svg", "<img", "onerror", "onload", "onclick", "onmouseover", "javascript:" })
            {
                Assert.DoesNotContain(forbidden, result, StringComparison.OrdinalIgnoreCase);
            }
        }

        [Theory]
        [InlineData("<a href=\"https://example.com/\">link</a>", "link")]
        [InlineData("<a href=\"/relative\">link</a>", "link")]
        [InlineData("<p href=\"https://example.com/\">x</p>", "<p>x</p>")]
        [InlineData("<h7>tekst</h7>", "tekst")]
        [InlineData("<font color=\"red\">a <b>b</b></font>", "a <b>b</b>")]
        [InlineData("<blockquote><p>cytat</p></blockquote>", "<p>cytat</p>")]
        public void SanitizeMemoHtml_KeepsTextOfUnsupportedMarkup(string input, string expected)
        {
            Assert.Equal(expected, input.SanitizeMemoHtml());
        }

        [Theory]
        [InlineData("a<script>alert(1)</script>b")]
        [InlineData("a<style>p{color:red}</style>b")]
        [InlineData("a<iframe>alert(1)</iframe>b")]
        [InlineData("a<noscript><p>alert(1)</p></noscript>b")]
        [InlineData("a<template><p>alert(1)</p></template>b")]
        [InlineData("a<textarea>alert(1)</textarea>b")]
        [InlineData("a<svg><style>alert(1)</style></svg>b")]
        public void SanitizeMemoHtml_DropsContentOfDangerousElements(string input)
        {
            Assert.Equal("ab", input.SanitizeMemoHtml());
        }

        [Theory]
        [InlineData("line1\nline2<script>alert(1)</script>", "line1<br />line2")]
        [InlineData("", "")]
        [InlineData(null, null)]
        public void ToSafeHtml_SanitizesAndKeepsLineBreaks(string input, string expected)
        {
            Assert.Equal(expected, input.ToSafeHtml());
        }
    }
}
#endif
