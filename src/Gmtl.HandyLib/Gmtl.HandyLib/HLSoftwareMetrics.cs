using System;
using System.Reflection;

namespace Gmtl.HandyLib
{
    public class HLSoftwareMetrics
    {
        public static string Title => GetAssemblyAttribute<AssemblyTitleAttribute>(a => a.Title);
        public static string Copyright => GetAssemblyAttribute<AssemblyCopyrightAttribute>(a => a.Copyright);
        // GetEntryAssembly() is null when called from unmanaged code or some hosts (e.g. .NET Framework test runners).
        public static string Version => Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? string.Empty;
        public static string Description => GetAssemblyAttribute<AssemblyDescriptionAttribute>(a => a.Description);

        private static string GetAssemblyAttribute<T>(Func<T, string> value)
            where T : Attribute
        {
            try
            {
                T attribute = (T) Attribute.GetCustomAttribute(Assembly.GetEntryAssembly(), typeof(T));
                return value.Invoke(attribute);
            }
            catch
            {
                return String.Empty;
            }
        }
    }
}