// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.SubCommands
{
    using System;

    using Microsoft.DocAsCode;
    using Microsoft.DocAsCode.Common;
    using Microsoft.DocAsCode.Plugins;

    /// <summary>
    /// DownloadCommand - Stubbed implementation for .NET 9 migration.
    /// Full implementation requires Build.Engine and related projects to be migrated.
    /// </summary>
    internal sealed class DownloadCommand : ISubCommand
    {
        private readonly DownloadCommandOptions _options;

        public string Name { get; } = nameof(DownloadCommand);

        public bool AllowReplay => true;

        public DownloadCommand(DownloadCommandOptions options)
        {
            _options = options;
        }

        public void Exec(SubCommandRunningContext context)
        {
            Logger.LogWarning("Download command is not yet fully implemented in this version.");
            Logger.LogInfo("The download command requires the following projects to be migrated:");
            Logger.LogInfo("  - Microsoft.DocAsCode.Build.Engine");
            Logger.LogInfo("  - And other build-related projects");
            throw new NotImplementedException("Download command is stubbed and not yet functional. Full implementation pending migration of build-related projects.");
        }
    }
}
