// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.Common
{
    using System;

    /// <summary>
    /// A logger listener that delegates to the static Logger.
    /// Note: In .NET Core and later, cross-AppDomain remoting is not supported the same way as in .NET Framework.
    /// This class is preserved for API compatibility but the MarshalByRefObject inheritance has been removed.
    /// </summary>
    public class CrossAppDomainListener : ILoggerListener
    {
        public LogLevel LogLevelThreshold
        {
            get
            {
                return Logger.LogLevelThreshold;
            }

            set
            {
                Logger.LogLevelThreshold = value;
            }
        }

        public void Dispose()
        {
        }

        public void WriteLine(ILogItem item)
        {
            Logger.Log(item);
        }

        public void Flush()
        {
            Logger.Flush();
        }
    }
}
