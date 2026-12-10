using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests
{
    [TestFixture]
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

        [Test]
        public void ToXmlString_NestedExceptionType_ShouldProduceValidXml()
        {
            var xml = XElement.Parse(new OuterType.NestedException().ToXmlString(false));

            Assert.AreEqual(typeof(OuterType.NestedException).ToString(), XmlConvert.DecodeName(xml.Name.LocalName));
            Assert.AreEqual("nested", xml.Element("Message")?.Value);
        }

        [Test]
        public void ToXmlString_GenericExceptionType_ShouldProduceValidXml()
        {
            var xml = XElement.Parse(new GenericException<int>().ToXmlString(false));

            Assert.AreEqual(typeof(GenericException<int>).ToString(), XmlConvert.DecodeName(xml.Name.LocalName));
        }

        [Test]
        public void ToXmlString_AggregateException_ShouldIncludeAllInnerExceptions()
        {
            var aggregate = new AggregateException(new InvalidOperationException("a"), new ArgumentException("b"));

            var xml = XElement.Parse(aggregate.ToXmlString(false));
            var innerMessages = xml.Elements().Where(e => e.Name.LocalName != "Message").Select(e => e.Element("Message")?.Value).ToList();

            CollectionAssert.AreEqual(new[] { "a", "b" }, innerMessages);
        }

        #endregion

        #region HLTasks

        [Test]
        public void PrimitiveSleep_ParameterName_ShouldReflectSecondsUnit()
        {
            var parameter = typeof(HLTasks).GetMethod(nameof(HLTasks.PrimitiveSleep)).GetParameters()[0];

            Assert.AreEqual("seconds", parameter.Name);
        }

        #endregion

        #region HLDateTime

        [Test]
        public void NowUnixTimestamp_ShouldBeUtcBased()
        {
            long expected = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            Assert.That(HLDateTime.NowUnixTimestamp, Is.InRange(expected - 2, expected + 2));
        }

        #endregion

        #region HLString

        [TestCase("объект", "obekt")]
        [TestCase("Подъезд", "Podezd")]
        [TestCase("мышь", "mish")]
        public void RemoveAccents_CharactersMappedToEmpty_ShouldBeRemoved(string input, string expected)
        {
            Assert.AreEqual(expected, input.RemoveAccents());
        }

        [TestCase("   ")]
        [TestCase("a  ")]
        [TestCase("\t")]
        public void RemoveAccents_Whitespace_ShouldBePreserved(string input)
        {
            Assert.AreEqual(input, input.RemoveAccents());
        }

        [Test]
        public void RemoveAccents_Null_ShouldReturnEmpty()
        {
            Assert.AreEqual(string.Empty, HLString.RemoveAccents(null));
        }

        [Test]
        public void ReplaceMulti_Null_ShouldReturnEmpty()
        {
            Assert.AreEqual(string.Empty, HLString.ReplaceMulti(null));
            Assert.AreEqual(string.Empty, HLString.ReplaceMulti(null, "--"));
        }

        [Test]
        public void RemoveUnicode_Null_ShouldReturnEmpty()
        {
            Assert.AreEqual(string.Empty, HLString.RemoveUnicode(null));
        }

        [Test]
        public void RemoveUnicode_Tab_IsIntentionallyKept()
        {
            Assert.AreEqual("a\tb", "a\tb\u0001".RemoveUnicode());
        }

        #endregion

        #region HLFileContentHelper

        [TestCase("FILE.PDF", ExpectedResult = "application/pdf")]
        [TestCase("Photo.JpEg", ExpectedResult = "image/jpeg")]
        [TestCase("archive.backup.docx", ExpectedResult = "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
        [TestCase("notapdf", ExpectedResult = "application/octet-stream")]
        [TestCase("pdf", ExpectedResult = "application/octet-stream")]
        [TestCase("file.", ExpectedResult = "application/octet-stream")]
        [TestCase("mypdf.txt", ExpectedResult = "application/octet-stream")]
        public string GetContentTypeFromFilename_ShouldMatchExtensionOnly(string filename)
        {
            return filename.GetContentTypeFromFilename();
        }

        #endregion

        #region HLString.FilterHtml

        [TestCase("<a href=\"javascript:alert(1)\">x</a>")]
        [TestCase("<a href=\" JavaScript:alert(1)\">x</a>")]
        [TestCase("<a href=\"java\tscript:alert(1)\">x</a>")]
        [TestCase("<a href=\"&#106;avascript:alert(1)\">x</a>")]
        [TestCase("<a href=\"vbscript:msgbox(1)\">x</a>")]
        [TestCase("<a href=\"data:text/html;base64,PHNjcmlwdD4=\">x</a>")]
        public void FilterHtml_DangerousUrlInAllowedAttribute_ShouldBeDropped(string input)
        {
            string result = input.FilterHtml(new List<string> { "a" }, new List<string> { "href" });

            Assert.AreEqual("<a>x</a>", result);
        }

        [Test]
        public void FilterHtml_SafeUrlInAllowedAttribute_ShouldBeKept()
        {
            string result = "<a href=\"https://example.com/a?b=c\">x</a>".FilterHtml(new List<string> { "a" }, new List<string> { "href" });

            Assert.AreEqual("<a href=\"https://example.com/a?b=c\">x</a>", result);
        }

        [Test]
        public void FilterHtml_EventHandlerAttribute_ShouldBeDroppedEvenIfAllowed()
        {
            string result = "<b onclick=\"alert(1)\">x</b>".FilterHtml(new List<string> { "b" }, new List<string> { "onclick" });

            Assert.AreEqual("<b>x</b>", result);
        }

        [TestCase("<script>alert(1)</script>ok", ExpectedResult = "ok")]
        [TestCase("<SCRIPT type=\"text/javascript\">alert(1)</SCRIPT>ok", ExpectedResult = "ok")]
        [TestCase("<style>body{display:none}</style><b>ok</b>", ExpectedResult = "<b>ok</b>")]
        public string FilterHtml_DisallowedScriptOrStyle_ShouldDropContent(string input)
        {
            return input.FilterHtml(new List<string> { "b" }, null);
        }

        #endregion

        #region HLHash

        [TestCase("a:b")]
        [TestCase("not-a-hash")]
        [TestCase("")]
        [TestCase(null)]
        [TestCase("YWJj:###")]
        public void ValidateHash_MalformedHash_ShouldReturnFalse(string hash)
        {
            Assert.IsFalse(HLHash.ValidateHash(hash, "password"));
        }

        // Pinned outputs (PBKDF2-HMAC-SHA1, 10000 iterations, 32 bytes), captured before HLHash moved to
        // Rfc2898DeriveBytes.Pbkdf2 on .NET 6+. Hashes already stored by callers must keep validating on every TFM.
        [TestCase("password", "pinned-salt-0001", "r7NRtmwTnOkoOqiZBg8SNNb3npgtKMWOrFX/CLiiqEo=")]
        [TestCase("zażółć gęślą jaźń", "pinned-salt-0002", "Ln0Ao6w+DqG4w+TqaaN3My0awxGuu8w3RWQWfmq5pN4=")]
        public void ComputeHashWithSalt_ShouldMatchPinnedOutput(string input, string salt, string expected)
        {
            Assert.AreEqual(expected, HLHash.ComputeHashWithSalt(input, System.Text.Encoding.UTF8.GetBytes(salt)));
        }

        [Test]
        public void ValidateHash_HashStoredByEarlierVersion_ShouldStillValidate()
        {
            const string storedHash = "WGIE113jm5P56JUQfJ35/gFqADwBcvAlY6ZejfOqbUI=:yYrAlg2I9TLZy76O4VeO+F0jvwfppUauFa6yI8aumFg=";

            Assert.IsTrue(HLHash.ValidateHash(storedHash, "password"));
            Assert.IsFalse(HLHash.ValidateHash(storedHash, "Password"));
        }

        [Test]
        public void ValidateHash_NullInput_ShouldReturnFalse()
        {
            string hash = HLHash.ComputeHash("password");

            Assert.IsFalse(HLHash.ValidateHash(hash, null));
        }

        #endregion

        #region HLListPage

        [Test]
        public void HLListPage_SingleArgNull_ShouldThrowArgumentNullExceptionForItems()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => new HLListPage<int>(null));

            Assert.AreEqual("items", ex.ParamName);
        }

        [Test]
        public void HLListPage_SingleArg_ShouldEnumerateSourceOnce()
        {
            var source = new CountingEnumerable(new[] { 1, 2, 3 });

            var page = new HLListPage<int>(source);

            Assert.AreEqual(1, source.EnumerationCount);
            Assert.AreEqual(3, page.TotalCount);
            Assert.AreEqual(3, page.Count);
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
