// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.SubCommands
{
    using System;
    using System.Linq;

    using Microsoft.DocAsCode;
    using Microsoft.DocAsCode.Common;
    using Microsoft.DocAsCode.Plugins;
    using Microsoft.DocAsCode.Exceptions;

    /// <summary>
    /// TemplateCommand - Stubbed implementation for .NET 9 migration.
    /// Full implementation requires Build.Engine and related projects to be migrated.
    /// </summary>
    internal sealed class TemplateCommand : ISubCommand
    {
        private readonly TemplateCommandOptions _options;

        public string Name { get; } = nameof(TemplateCommand);

        public bool AllowReplay => false;

        public TemplateCommand(TemplateCommandOptions options)
        {
            _options = options;
            var commands = options.Commands?.ToList();
            if (commands == null || commands.Count == 0)
            {
                throw new InvalidOptionException("Neither 'list' nor 'export' is found. You must specify a command type.");
            }
        }

        public void Exec(SubCommandRunningContext context)
        {
            Logger.LogWarning("Template command is not yet fully implemented in this version.");
            Logger.LogInfo("The template command requires the following projects to be migrated:");
            Logger.LogInfo("  - Microsoft.DocAsCode.Build.Engine");
            Logger.LogInfo("  - And other build-related projects");
            throw new NotImplementedException("Template command is stubbed and not yet functional. Full implementation pending migration of build-related projects.");
        }
    }
}
