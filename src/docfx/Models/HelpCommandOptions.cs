// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode
{
    using CommandLine;

    [OptionUsage("help <command name>")]
    internal class HelpCommandOptions
    {
        [Value(0, MetaName = "command name")]
        public string Command { get; set; }
    }
}
