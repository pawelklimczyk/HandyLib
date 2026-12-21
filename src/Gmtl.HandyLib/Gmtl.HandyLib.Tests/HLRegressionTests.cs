using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLRegressionTests
    {
        public class OuterType
        {
            public class NestedException : Exception
            {
                public NestedException() : base("nested") { }
            }
        }

        public class GenericException<T> : Exception
        {
            public GenericException() : base("generic") { }
        }

        #region HLExceptionHelper

        [Fact]
        public void ToXmlString_NestedExceptionType_ShouldProduceValidXml()
        {
            var xml = XElement.Parse(new OuterType.NestedException().ToXmlString(false));

            Assert.Equal(typeof(OuterType.NestedException).ToString(), XmlConvert.DecodeName(xml.Name.LocalName));
            Assert.Equal("nested", xml.Element("Message")?.Value);
        }

        [Fact]
        public void ToXmlString_GenericExceptionType_ShouldProduceValidXml()
        {
            var xml = XElement.Parse(new GenericException<int>().ToXmlString(false));

            Assert.Equal(typeof(GenericException<int>).ToString(), XmlConvert.DecodeName(xml.Name.LocalName));
        }

        [Fact]
        public void ToXmlString_AggregateException_ShouldIncludeAllInnerExceptions()
        {
            var aggregate = new AggregateException(new InvalidOperationException("a"), new ArgumentException("b"));

            var xml = XElement.Parse(aggregate.ToXmlString(false));
            var innerMessages = xml.Elements().Where(e => e.Name.LocalName != "Message").Select(e => e.Element("Message")?.Value).ToList();

            Assert.Equal(new[] { "a", "b" }, innerMessages);
        }

        #endregion

        #region HLTasks

        [Fact]
        public void PrimitiveSleep_ParameterName_ShouldReflectSecondsUnit()
        {
            var parameter = typeof(HLTasks).GetMethod(nameof(HLTasks.PrimitiveSleep)).GetParameters()[0];

            Assert.Equal("seconds", parameter.Name);
        }

        #endregion

        #region HLDateTime

        [Fact]
        public void NowUnixTimestamp_ShouldBeUtcBased()
        {
            long expected = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            Assert.InRange(HLDateTime.NowUnixTimestamp, expected - 2, expected + 2);
        }

        #endregion

        #region HLString

        [Theory]
        [InlineData("объект", "obekt")]
        [InlineData("Подъезд", "Podezd")]
        [InlineData("мышь", "mish")]
        public void RemoveAccents_CharactersMappedToEmpty_ShouldBeRemoved(string input, string expected)
        {
            Assert.Equal(expected, input.RemoveAccents());
        }

        [Theory]
        [InlineData("   ")]
        [InlineData("a  ")]
        [InlineData("\t")]
        public void RemoveAccents_Whitespace_ShouldBePreserved(string input)
        {
            Assert.Equal(input, input.RemoveAccents());
        }

        [Fact]
        public void RemoveAccents_Null_ShouldReturnEmpty()
        {
            Assert.Equal(string.Empty, HLString.RemoveAccents(null));
        }

        [Fact]
        public void ReplaceMulti_Null_ShouldReturnEmpty()
        {
            Assert.Equal(string.Empty, HLString.ReplaceMulti(null));
            Assert.Equal(string.Empty, HLString.ReplaceMulti(null, "--"));
        }

        [Fact]
        public void RemoveUnicode_Null_ShouldReturnEmpty()
        {
            Assert.Equal(string.Empty, HLString.RemoveUnicode(null));
        }

        [Fact]
        public void RemoveUnicode_Tab_IsIntentionallyKept()
        {
            Assert.Equal("a\tb", "a\tb\u0001".RemoveUnicode());
        }

        #endregion

        #region HLFileContentHelper

        [Theory]
        [InlineData("FILE.PDF", "application/pdf")]
        [InlineData("Photo.JpEg", "image/jpeg")]
        [InlineData("archive.backup.docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
        [InlineData("notapdf", "application/octet-stream")]
        [InlineData("pdf", "application/octet-stream")]
        [InlineData("file.", "application/octet-stream")]
        [InlineData("mypdf.txt", "application/octet-stream")]
        public void GetContentTypeFromFilename_ShouldMatchExtensionOnly(string filename, string expected)
        {
            Assert.Equal(expected, filename.GetContentTypeFromFilename());
        }

        #endregion

        #region HLString.FilterHtml

        [Theory]
        [InlineData("<a href=\"javascript:alert(1)\">x</a>")]
        [InlineData("<a href=\" JavaScript:alert(1)\">x</a>")]
        [InlineData("<a href=\"java\tscript:alert(1)\">x</a>")]
        [InlineData("<a href=\"&#106;avascript:alert(1)\">x</a>")]
        [InlineData("<a href=\"vbscript:msgbox(1)\">x</a>")]
        [InlineData("<a href=\"data:text/html;base64,PHNjcmlwdD4=\">x</a>")]
        public void FilterHtml_DangerousUrlInAllowedAttribute_ShouldBeDropped(string input)
        {
            string result = input.FilterHtml(new List<string> { "a" }, new List<string> { "href" });

            Assert.Equal("<a>x</a>", result);
        }

        [Fact]
        public void FilterHtml_SafeUrlInAllowedAttribute_ShouldBeKept()
        {
            string result = "<a href=\"https://example.com/a?b=c\">x</a>".FilterHtml(new List<string> { "a" }, new List<string> { "href" });

            Assert.Equal("<a href=\"https://example.com/a?b=c\">x</a>", result);
        }

        [Fact]
        public void FilterHtml_EventHandlerAttribute_ShouldBeDroppedEvenIfAllowed()
        {
            string result = "<b onclick=\"alert(1)\">x</b>".FilterHtml(new List<string> { "b" }, new List<string> { "onclick" });

            Assert.Equal("<b>x</b>", result);
        }

        [Theory]
        [InlineData("<script>alert(1)</script>ok", "ok")]
        [InlineData("<SCRIPT type=\"text/javascript\">alert(1)</SCRIPT>ok", "ok")]
        [InlineData("<style>body{display:none}</style><b>ok</b>", "<b>ok</b>")]
        public void FilterHtml_DisallowedScriptOrStyle_ShouldDropContent(string input, string expected)
        {
            Assert.Equal(expected, input.FilterHtml(new List<string> { "b" }, null));
        }

        #endregion

        #region HLHash

        [Theory]
        [InlineData("a:b")]
        [InlineData("not-a-hash")]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("YWJj:###")]
        public void ValidateHash_MalformedHash_ShouldReturnFalse(string hash)
        {
            Assert.False(HLHash.ValidateHash(hash, "password"));
        }

        // Pinned outputs (PBKDF2-HMAC-SHA1, 10000 iterations, 32 bytes), captured before HLHash moved to
        // Rfc2898DeriveBytes.Pbkdf2 on .NET 6+. Hashes already stored by callers must keep validating on every TFM.
        [Theory]
        [InlineData("password", "pinned-salt-0001", "r7NRtmwTnOkoOqiZBg8SNNb3npgtKMWOrFX/CLiiqEo=")]
        [InlineData("zażółć gęślą jaźń", "pinned-salt-0002", "Ln0Ao6w+DqG4w+TqaaN3My0awxGuu8w3RWQWfmq5pN4=")]
        public void ComputeHashWithSalt_ShouldMatchPinnedOutput(string input, string salt, string expected)
        {
            Assert.Equal(expected, HLHash.ComputeHashWithSalt(input, System.Text.Encoding.UTF8.GetBytes(salt)));
        }

        [Fact]
        public void ValidateHash_HashStoredByEarlierVersion_ShouldStillValidate()
        {
            const string storedHash = "WGIE113jm5P56JUQfJ35/gFqADwBcvAlY6ZejfOqbUI=:yYrAlg2I9TLZy76O4VeO+F0jvwfppUauFa6yI8aumFg=";

            Assert.True(HLHash.ValidateHash(storedHash, "password"));
            Assert.False(HLHash.ValidateHash(storedHash, "Password"));
        }

        [Fact]
        public void ValidateHash_NullInput_ShouldReturnFalse()
        {
            string hash = HLHash.ComputeHash("password");

            Assert.False(HLHash.ValidateHash(hash, null));
        }

        #endregion

        #region HLListPage

        [Fact]
        public void HLListPage_SingleArgNull_ShouldThrowArgumentNullExceptionForItems()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => new HLListPage<int>(null));

            Assert.Equal("items", ex.ParamName);
        }

        [Fact]
        public void HLListPage_SingleArg_ShouldEnumerateSourceOnce()
        {
            var source = new CountingEnumerable(new[] { 1, 2, 3 });

            var page = new HLListPage<int>(source);

            Assert.Equal(1, source.EnumerationCount);
            Assert.Equal(3, page.TotalCount);
            Assert.Equal(3, page.Count);
        }

        private class CountingEnumerable : IEnumerable<int>
        {
            private readonly IEnumerable<int> _inner;
            public int EnumerationCount { get; private set; }

            public CountingEnumerable(IEnumerable<int> inner) { _inner = inner; }

            public IEnumerator<int> GetEnumerator()
            {
                EnumerationCount++;
                return _inner.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        #endregion
    }
}
