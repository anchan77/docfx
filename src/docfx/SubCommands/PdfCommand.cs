// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.SubCommands
{
    using System;

    using Microsoft.DocAsCode;
    using Microsoft.DocAsCode.Common;
    using Microsoft.DocAsCode.Plugins;

    /// <summary>
    /// PdfCommand - Stubbed implementation for .NET 9 migration.
    /// Full implementation requires HtmlToPdf and related projects to be migrated.
    /// </summary>
    internal sealed class PdfCommand : ISubCommand
    {
        public string Name { get; } = nameof(PdfCommand);
        public bool AllowReplay => true;

        public PdfCommand(PdfCommandOptions options)
        {
            // Stubbed constructor
        }

        public void Exec(SubCommandRunningContext context)
        {
            Logger.LogWarning("PDF command is not yet fully implemented in this version.");
            Logger.LogInfo("The PDF command requires the following projects to be migrated:");
            Logger.LogInfo("  - Microsoft.DocAsCode.HtmlToPdf");
            Logger.LogInfo("  - Microsoft.DocAsCode.Build.Engine");
            Logger.LogInfo("  - And other build-related projects");
            throw new NotImplementedException("PDF command is stubbed and not yet functional. Full implementation pending migration of HtmlToPdf and build-related projects.");
        }
    }
}
