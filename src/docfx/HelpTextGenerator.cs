// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using CommandLine;
    using CommandLine.Text;

    static class HelpTextGenerator
    {
        private static readonly string License;
        private static readonly string GeneralUsage;
        private static readonly string ProductName;
        private static readonly string Version;
        private static readonly string Copyright;

        static HelpTextGenerator()
        {
            var assembly = Assembly.GetAssembly(typeof(HelpTextGenerator));
            Version = assembly.GetName()?.Version?.ToString();
            ProductName = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? "docfx";
            var copyrightAttr = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;
            Copyright = copyrightAttr;
            License = assembly.GetCustomAttribute<AssemblyLicenseAttribute>()?.Value;
            GeneralUsage = assembly.GetCustomAttribute<AssemblyUsageAttribute>()?.Value;
        }

        public static string GetHeader()
        {
            var lines = new List<string>();
            lines.Add(GetVersionLine());
            if (!string.IsNullOrEmpty(Copyright))
            {
                lines.Add(Copyright);
            }
            if (!string.IsNullOrEmpty(License))
            {
                lines.Add(License);
            }
            if (!string.IsNullOrEmpty(GeneralUsage))
            {
                lines.AddRange(GeneralUsage.Split('\n'));
            }
            return string.Join(Environment.NewLine, lines);
        }

        public static string GetVersion()
        {
            var lines = new List<string>();
            lines.Add(GetVersionLine());
            if (!string.IsNullOrEmpty(Copyright))
            {
                lines.Add(Copyright);
            }
            if (!string.IsNullOrEmpty(License))
            {
                lines.Add(License);
            }
            return string.Join(Environment.NewLine, lines);
        }

        public static string GetSubCommandHelpMessage<T>(T option, string[] usages) where T : class
        {
            var lines = new List<string>();
            lines.Add(GetVersionLine());
            if (!string.IsNullOrEmpty(Copyright))
            {
                lines.Add(Copyright);
            }
            if (!string.IsNullOrEmpty(License))
            {
                lines.Add(License);
            }

            bool multiple = usages.Length > 1;
            for (int i = 0; i < usages.Length; i++)
            {
                string title = multiple ? $"Usage{i + 1}" : "Usage";
                lines.Add($"{Environment.NewLine}{title}: {ProductName} {usages[i]}");
            }

            // Generate options help using CommandLineParser 2.9.x API
            lines.Add("");
            lines.Add("Options:");

            var optionProperties = typeof(T).GetProperties()
                .Where(p => p.GetCustomAttribute<OptionAttribute>() != null)
                .ToList();

            foreach (var prop in optionProperties)
            {
                var attr = prop.GetCustomAttribute<OptionAttribute>();
                var shortName = attr.ShortName != null && attr.ShortName.Length > 0 ? $"-{attr.ShortName}, " : "    ";
                var longName = !string.IsNullOrEmpty(attr.LongName) ? $"--{attr.LongName}" : "";
                var helpText = attr.HelpText ?? "";
                lines.Add($"  {shortName}{longName,-30} {helpText}");
            }

            var valueProperties = typeof(T).GetProperties()
                .Where(p => p.GetCustomAttribute<ValueAttribute>() != null)
                .OrderBy(p => p.GetCustomAttribute<ValueAttribute>().Index)
                .ToList();

            if (valueProperties.Any())
            {
                lines.Add("");
                lines.Add("Values:");
                foreach (var prop in valueProperties)
                {
                    var attr = prop.GetCustomAttribute<ValueAttribute>();
                    var metaName = attr.MetaName ?? prop.Name;
                    var helpText = attr.HelpText ?? "";
                    lines.Add($"  {metaName,-34} {helpText}");
                }
            }

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetVersionLine()
        {
            return !string.IsNullOrEmpty(Version) ? $"{ProductName} {Version}" : ProductName;
        }
    }
}
