// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.SubCommands
{
    using System;

    using Microsoft.DocAsCode;
    using Microsoft.DocAsCode.Common;
    using Microsoft.DocAsCode.Plugins;

    /// <summary>
    /// BuildCommand - Stubbed implementation for .NET 9 migration.
    /// Full implementation requires Build.Engine and related projects to be migrated.
    /// </summary>
    internal sealed class BuildCommand : ISubCommand
    {
        public string Name { get; } = nameof(BuildCommand);

        public BuildJsonConfig Config { get; }

        public bool AllowReplay => true;

        public BuildCommand(BuildCommandOptions options)
        {
            Config = new BuildJsonConfig
            {
                BaseDirectory = options.ConfigFile != null
                    ? System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(options.ConfigFile))
                    : System.IO.Directory.GetCurrentDirectory(),
                Force = options.ForceRebuild,
                ForcePostProcess = options.ForcePostProcess
            };
        }

        public void Exec(SubCommandRunningContext context)
        {
            Logger.LogWarning("Build command is not yet fully implemented in this version.");
            Logger.LogInfo("The build command requires the following projects to be migrated:");
            Logger.LogInfo("  - Microsoft.DocAsCode.Build.Engine");
            Logger.LogInfo("  - Microsoft.DocAsCode.Build.Common");
            Logger.LogInfo("  - Microsoft.DocAsCode.Dfm");
            Logger.LogInfo("  - And other build-related projects");
            throw new NotImplementedException("Build command is stubbed and not yet functional. Full implementation pending migration of build-related projects.");
        }
    }
}
