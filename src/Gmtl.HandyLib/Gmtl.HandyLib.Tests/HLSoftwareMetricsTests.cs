using System.Reflection;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests
{
    [TestFixture]
    public class HLSoftwareMetricsTests
    {
        [Test]
        public void HLSoftwareMetrics_shouldReturnMetrics()
        {
            // The metrics describe the entry assembly; the .NET Framework test host has none.
            Assume.That(Assembly.GetEntryAssembly(), Is.Not.Null);

            Assert.IsNotEmpty(HLSoftwareMetrics.Title);
            Assert.IsNotNull(HLSoftwareMetrics.Title);
            
            Assert.IsNotEmpty(HLSoftwareMetrics.Version);
            Assert.IsNotNull(HLSoftwareMetrics.Version);
        }

        [Test]
        public void HLSoftwareMetrics_withoutEntryAssembly_shouldReturnEmptyInsteadOfThrowing()
        {
            Assume.That(Assembly.GetEntryAssembly(), Is.Null);

            Assert.AreEqual(string.Empty, HLSoftwareMetrics.Version);
            Assert.AreEqual(string.Empty, HLSoftwareMetrics.Title);
            Assert.AreEqual(string.Empty, HLSoftwareMetrics.Copyright);
            Assert.AreEqual(string.Empty, HLSoftwareMetrics.Description);
        }

        [Test]
        public void HLSoftwareMetrics_CopyrightAndDescription_shouldMatchEntryAssemblyAttributes()
        {
            var entryAssembly = Assembly.GetEntryAssembly();
            Assume.That(entryAssembly, Is.Not.Null);

            // Missing attributes come back as empty, not null and not an exception.
            var copyright = entryAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;
            var description = entryAssembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description ?? string.Empty;

            Assert.AreEqual(copyright, HLSoftwareMetrics.Copyright);
            Assert.AreEqual(description, HLSoftwareMetrics.Description);
        }
    }
}