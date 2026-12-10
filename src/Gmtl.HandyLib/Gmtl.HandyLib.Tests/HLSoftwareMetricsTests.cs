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
        }
    }
}