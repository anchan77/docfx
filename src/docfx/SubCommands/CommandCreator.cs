// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.SubCommands
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.IO;

    using CommandLine;

    using Microsoft.DocAsCode.Common;
    using Microsoft.DocAsCode.Plugins;

    internal abstract class CommandCreator<TOptions, TCommand> : ISubCommandCreator where TOptions : class, new() where TCommand : ISubCommand
    {
        private static readonly TOptions DefaultOption = new TOptions();

        private static readonly string HelpText = GetDefaultHelpText(DefaultOption);

        public virtual ISubCommand Create(string[] args, ISubCommandController controller, SubCommandParseOption option)
        {
            var parser = CommandUtility.GetParser(option);
            TOptions options = null;
            bool parsed = false;
            bool helpRequested = false;

            var result = parser.ParseArguments<TOptions>(args);
            result.WithParsed(o =>
            {
                options = o;
                parsed = true;
            });
            result.WithNotParsed(errors =>
            {
                // Check if help was requested
                helpRequested = errors.Any(e => e.Tag == ErrorType.HelpRequestedError || e.Tag == ErrorType.HelpVerbRequestedError);
            });

            // If help was requested, return help command
            if (helpRequested)
            {
                return new HelpCommand(GetHelpText());
            }

            if (!parsed)
            {
                if (option == SubCommandParseOption.Strict)
                {
                    throw new OptionParserException();
                }
                options = new TOptions();
            }

            var helpOption = options as ICanPrintHelpMessage;
            if (helpOption != null && helpOption.PrintHelpMessage)
            {
                return new HelpCommand(GetHelpText());
            }

            var buildOption = options as BuildCommandOptions;
            string root = Path.GetDirectoryName(buildOption?.ConfigFile ?? Directory.GetCurrentDirectory());

            var logOption = options as LogOptions;
            if (logOption != null)
            {
                if (!string.IsNullOrWhiteSpace(logOption.LogFilePath) && Logger.FindAsyncListener(l => l is ReportLogListener) == null)
                {
                    Logger.RegisterAsyncListener(new ReportLogListener(logOption.LogFilePath, logOption.RepoRoot ?? string.Empty, root));
                }

                if (logOption.LogLevel.HasValue)
                {
                    Logger.LogLevelThreshold = logOption.LogLevel.Value;
                }

                if (!string.IsNullOrEmpty(logOption.CorrelationId))
                {
                    if (AmbientContext.CurrentContext == null)
                    {
                        AmbientContext.InitializeAmbientContext(logOption.CorrelationId);
                    }
                }
            }

            return CreateCommand(options, controller);
        }

        public abstract TCommand CreateCommand(TOptions options, ISubCommandController controller);

        public virtual string GetHelpText()
        {
            return HelpText;
        }

        private static string GetDefaultHelpText(TOptions option)
        {
            var usages = GetOptionUsages();
            return HelpTextGenerator.GetSubCommandHelpMessage(option, usages.ToArray());
        }

        private static IEnumerable<string> GetOptionUsages()
        {
            var attributes = typeof(TOptions).GetCustomAttributes(typeof(OptionUsageAttribute), false);
            if (attributes == null) yield break;
            foreach (var item in attributes)
                yield return ((OptionUsageAttribute)item).Name;
        }
    }
}
