using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLStringToHtmlTests
    {
        [Theory]
        [InlineData("Line1\r\nLine2", "Line1<br />Line2")]
        [InlineData("Line1\nLine2", "Line1<br />Line2")]
        [InlineData("Line1\rLine2", "Line1<br />Line2")]
        [InlineData("Line1\r\nLine2\nLine3\rLine4", "Line1<br />Line2<br />Line3<br />Line4")]
        [InlineData("Single line", "Single line")]
        [InlineData("A < B\nC > D", "A < B<br />C > D")]
        [InlineData("", "")]
        [InlineData(null, null)]
        public void StringToHtml_ReplacesLineBreaksInPlainText(string input, string expected)
        {
            Assert.Equal(expected, input.StringToHtml());
        }

        [Theory]
        [InlineData("<ul>\n<li>a</li>\n<li>b</li>\n</ul>")]
        [InlineData("<ul>\r\n<li>a</li>\r\n<li>b</li>\r\n</ul>")]
        [InlineData("<p>a\rb</p>")]
        public void StringToHtml_KeepsLineBreaksInsideElements(string input)
        {
            Assert.Equal(input, input.StringToHtml());
        }

        [Theory]
        [InlineData("ASDF\n<ul>\n<li>a</li>\n</ul>\nQWER", "ASDF<br /><ul>\n<li>a</li>\n</ul><br />QWER")]
        [InlineData("a<br>\nb", "a<br><br />b")]
        [InlineData("a<br/>\nb", "a<br/><br />b")]
        [InlineData("<!-- c -->\nb", "<!-- c --><br />b")]
        [InlineData("</p>\nb", "</p><br />b")]
        [InlineData("<b>x</b>\n1 < 2", "<b>x</b><br />1 < 2")]
        public void StringToHtml_AddsBreaksOutsideElements(string input, string expected)
        {
            Assert.Equal(expected, input.StringToHtml());
        }

        [Theory]
        [InlineData("<p>Fish &amp; chips</p>", "Fish & chips")]
        [InlineData("a &lt;b&gt;", "a <b>")]
        [InlineData("", "")]
        [InlineData(null, null)]
        public void ToPlainText_RemovesTagsAndDecodesEntities(string input, string expected)
        {
            Assert.Equal(expected, input.ToPlainText());
        }
    }
}
