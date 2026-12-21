using System.Reflection;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLSoftwareMetricsTests
    {
        [Fact]
        public void HLSoftwareMetrics_shouldReturnMetrics()
        {
            // The metrics describe the entry assembly; the .NET Framework test host has none.
            Assert.SkipWhen(Assembly.GetEntryAssembly() is null, "precondition: Assembly.GetEntryAssembly() is not null");

            Assert.NotEmpty(HLSoftwareMetrics.Title);
            Assert.NotNull(HLSoftwareMetrics.Title);
            
            Assert.NotEmpty(HLSoftwareMetrics.Version);
            Assert.NotNull(HLSoftwareMetrics.Version);
        }

        [Fact]
        public void HLSoftwareMetrics_withoutEntryAssembly_shouldReturnEmptyInsteadOfThrowing()
        {
            Assert.SkipUnless(Assembly.GetEntryAssembly() is null, "precondition: Assembly.GetEntryAssembly() is null");

            Assert.Equal(string.Empty, HLSoftwareMetrics.Version);
            Assert.Equal(string.Empty, HLSoftwareMetrics.Title);
            Assert.Equal(string.Empty, HLSoftwareMetrics.Copyright);
            Assert.Equal(string.Empty, HLSoftwareMetrics.Description);
        }

        [Fact]
        public void HLSoftwareMetrics_CopyrightAndDescription_shouldMatchEntryAssemblyAttributes()
        {
            var entryAssembly = Assembly.GetEntryAssembly();
            Assert.SkipWhen(entryAssembly is null, "precondition: entryAssembly is not null");

            // Missing attributes come back as empty, not null and not an exception.
            var copyright = entryAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;
            var description = entryAssembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description ?? string.Empty;

            Assert.Equal(copyright, HLSoftwareMetrics.Copyright);
            Assert.Equal(description, HLSoftwareMetrics.Description);
        }
    }
}