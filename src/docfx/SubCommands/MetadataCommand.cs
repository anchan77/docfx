// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.SubCommands
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Microsoft.DocAsCode;
    using Microsoft.DocAsCode.Common;
    using Microsoft.DocAsCode.Plugins;

    using Newtonsoft.Json;

    /// <summary>
    /// MetadataCommand - Stubbed implementation for .NET 9 migration.
    /// Full implementation requires Metadata.ManagedReference and related projects to be migrated.
    /// </summary>
    internal sealed class MetadataCommand : ISubCommand
    {
        internal readonly string BaseDirectory;
        internal readonly string OutputFolder;

        public string Name { get; } = nameof(MetadataCommand);
        public bool AllowReplay => true;

        public MetadataJsonConfig Config { get; }

        public MetadataCommand(MetadataCommandOptions options)
        {
            Config = ParseOptions(options, out BaseDirectory, out OutputFolder);
        }

        public void Exec(SubCommandRunningContext context)
        {
            Logger.LogWarning("Metadata command is not yet fully implemented in this version.");
            Logger.LogInfo("The metadata command requires the following projects to be migrated:");
            Logger.LogInfo("  - Microsoft.DocAsCode.Metadata.ManagedReference");
            Logger.LogInfo("  - And other metadata-related projects");
            throw new NotImplementedException("Metadata command is stubbed and not yet functional. Full implementation pending migration of metadata-related projects.");
        }

        private MetadataJsonConfig ParseOptions(MetadataCommandOptions options, out string baseDirectory, out string outputFolder)
        {
            MetadataJsonConfig config;
            baseDirectory = null;
            outputFolder = options.OutputFolder;

            var projects = options.Projects?.ToList() ?? new List<string>();

            if (TryGetJsonConfig(projects, out string configFile))
            {
                config = CommandUtility.GetConfig<MetadataConfig>(configFile).Item;
                if (config == null)
                {
                    throw new DocumentException($"Unable to find metadata subcommand config in file '{configFile}'.");
                }

                baseDirectory = Path.GetDirectoryName(configFile);
            }
            else
            {
                config = new MetadataJsonConfig
                {
                    new MetadataJsonItemConfig
                    {
                        Destination = options.OutputFolder,
                        Source = new FileMapping(new FileMappingItem(projects.ToArray())) { Expanded = true }
                    }
                };
            }

            foreach (var item in config)
            {
                item.Force |= options.ForceRebuild;
                item.Raw |= options.PreserveRawInlineComments;
                item.ShouldSkipMarkup |= options.ShouldSkipMarkup;
                if (!string.IsNullOrEmpty(options.FilterConfigFile))
                {
                    item.FilterConfigFile = Path.GetFullPath(options.FilterConfigFile);
                }

                if (!string.IsNullOrEmpty(options.GlobalNamespaceId))
                {
                    item.GlobalNamespaceId = options.GlobalNamespaceId;
                }
            }

            return config;
        }

        private static bool TryGetJsonConfig(List<string> projects, out string jsonConfig)
        {
            if (!projects.Any())
            {
                if (!File.Exists(Constants.ConfigFileName))
                {
                    throw new OptionParserException("Either provide config file or specify project files to generate metadata.");
                }
                else
                {
                    Logger.Log(LogLevel.Info, $"Config file {Constants.ConfigFileName} found, start generating metadata...");
                    jsonConfig = Constants.ConfigFileName;
                    return true;
                }
            }

            // Get the first docfx.json config file
            var configFiles = projects.FindAll(s => Path.GetExtension(s).Equals(Constants.ConfigFileExtension, StringComparison.OrdinalIgnoreCase) && !Path.GetFileName(s).Equals(Constants.SupportedProjectName));
            var otherFiles = projects.Except(configFiles).ToList();

            // Load and ONLY load docfx.json when it exists
            if (configFiles.Count > 0)
            {
                jsonConfig = configFiles[0];
                if (configFiles.Count > 1)
                {
                    Logger.Log(LogLevel.Warning, $"Multiple {Constants.ConfigFileName} files are found! The first one \"{jsonConfig}\" is selected, and others \"{string.Join(", ", configFiles.Skip(1))}\" are ignored.");
                }
                else
                {
                    if (otherFiles.Count > 0)
                    {
                        Logger.Log(LogLevel.Warning, $"Config file \"{jsonConfig}\" is found in command line! This file and ONLY this file will be used in generating metadata, other command line parameters \"{string.Join(", ", otherFiles)}\" will be ignored.");
                    }
                    else Logger.Log(LogLevel.Verbose, $"Config file \"{jsonConfig}\" is used.");
                }

                return true;
            }
            else
            {
                jsonConfig = null;
                return false;
            }
        }

        private sealed class MetadataConfig
        {
            [JsonProperty("metadata")]
            public MetadataJsonConfig Item { get; set; }
        }
    }
}
