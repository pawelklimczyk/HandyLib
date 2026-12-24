// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLSerializerTests.cs" project="Gmtl.HandyLib.Tests" date="2017-10-21 19:13">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace Gmtl.HandyLib.Tests.HLSerializerTests
{
    public class HLSerializerTests
    {
        [Fact]
        public void ShouldSerializeAndDeserializeClass()
        {
            var sample = new SampleXmlTestClass
            {
                A = HLRandomizer.RandomDouble.Next(0, 100),
                B = HLRandomizer.RandomString.Next(5, 10),
                C = DateTime.Now
            };

            string xmlText = HLSerializer.SerializeToXml(sample);
            var deserized = HLSerializer.DeserializeFromXml<SampleXmlTestClass>(xmlText);

            Assert.Equal(sample.A, deserized.A);
            Assert.Equal(sample.B, deserized.B);
            Assert.Equal(sample.C, deserized.C);
        }

        [Fact]
        public void ShouldSerializeAndDeserializeClassToFile()
        {
            var sample = new SampleXmlTestClass { A = 42, B = "test", C = DateTime.UtcNow };
            string file = System.IO.Path.GetTempFileName();
            try
            {
                sample.SerializeToXmlFile(file);
                var loaded = HLSerializer.DeserializeFromXmlFile<SampleXmlTestClass>(file);
                Assert.Equal(sample.A, loaded.A);
                Assert.Equal(sample.B, loaded.B);
                Assert.Equal(sample.C, loaded.C);
            }
            finally
            {
                if (System.IO.File.Exists(file)) System.IO.File.Delete(file);
            }
        }

        [Fact]
        public void ShouldThrowOnDeserializeFromMissingFile()
        {
            string file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid() + ".xml");
            var ex = Assert.Throws<System.IO.FileNotFoundException>(() => HLSerializer.DeserializeFromXmlFile<SampleXmlTestClass>(file));
            Assert.Equal(file, ex.FileName);
        }

        [Fact]
        public void ShouldReturnEmptyStringOnNullSerializeToXml()
        {
            SampleXmlTestClass sample = null;
            string xml = HLSerializer.SerializeToXml(sample);
            Assert.Equal(string.Empty, xml);
        }

        // useNamespaces=true suppresses the default xsi/xsd declarations; false keeps them.
        [Fact]
        public void ShouldKeepDefaultNamespacesWhenUseNamespacesIsFalse()
        {
            var sample = new SampleXmlTestClass { A = 7, B = "text" };

            string withDefaults = HLSerializer.SerializeToXml(sample, false);
            string suppressed = HLSerializer.SerializeToXml(sample, true);

            Assert.Contains("xmlns:xsi", withDefaults);
            Assert.DoesNotContain("xmlns:xsi", suppressed);
            Assert.Equal(7, HLSerializer.DeserializeFromXml<SampleXmlTestClass>(withDefaults).A);
        }

        [Fact]
        public void ShouldWrapErrorWhenTypeIsNotXmlSerializable()
        {
            var notSerializable = new Dictionary<string, string> { { "key", "value" } };

            var ex = Assert.Throws<Exception>(() => HLSerializer.SerializeToXml(notSerializable));

            Assert.Equal("Serialization error occured", ex.Message);
            Assert.NotNull(ex.InnerException);
        }

        [Fact]
        public void ShouldWrapErrorWhenFileCannotBeWritten()
        {
            string file = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing-dir", "out.xml");
            var sample = new SampleXmlTestClass { A = 1 };

            var ex = Assert.Throws<Exception>(() => sample.SerializeToXmlFile(file));

            Assert.Equal("Serialization error occured", ex.Message);
            Assert.IsAssignableFrom<DirectoryNotFoundException>(ex.InnerException);
        }

        [Fact]
        public void ShouldThrowOnInvalidXmlDeserialize()
        {
            string invalidXml = "<not-a-valid-xml>";
            Assert.Throws<System.InvalidOperationException>(() => HLSerializer.DeserializeFromXml<SampleXmlTestClass>(invalidXml));
        }

#if NET5_0_OR_GREATER
        [Fact]
        public void ShouldSerializeAndDeserializeJson()
        {
            var sample = new SampleXmlTestClass { A = 123, B = "json", C = DateTime.UtcNow };
            string json = HLSerializer.SerializeToJson(sample);
            var loaded = HLSerializer.DeserializeFromJson<SampleXmlTestClass>(json);
            Assert.Equal(sample.A, loaded.A);
            Assert.Equal(sample.B, loaded.B);
            Assert.Equal(sample.C, loaded.C);
        }

        [Fact]
        public void ShouldThrowOnInvalidJsonDeserialize()
        {
            string invalidJson = "{ not: valid json }";
            Assert.Throws<System.Text.Json.JsonException>(() => HLSerializer.DeserializeFromJson<SampleXmlTestClass>(invalidJson));
        }

        [Fact]
        public void ShouldSerializeExceptionToJson()
        {
            var ex = new InvalidOperationException("fail", new ArgumentNullException("param"));
            string json = HLSerializer.SerializeException(ex);
            Assert.Contains("fail", json);
            Assert.Contains("param", json);
        }
#endif

        [Fact]
        public void ShouldHandleEmptyStringDeserializeXml()
        {
            Assert.Throws<System.InvalidOperationException>(() => HLSerializer.DeserializeFromXml<SampleXmlTestClass>(""));
        }
    }

    public class SampleXmlTestClass
    {
        public int A { get; set; }
        public string B { get; set; }
        public DateTime C { get; set; }
    }
}