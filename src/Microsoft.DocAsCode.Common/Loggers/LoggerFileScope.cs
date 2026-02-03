// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.Common
{
    using System;
    using System.Threading;

    public sealed class LoggerFileScope : IDisposable
    {
        private static readonly AsyncLocal<string> _asyncLocalFileName = new AsyncLocal<string>();

        private readonly string _originFileName;

        public LoggerFileScope(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("Phase name cannot be null or white space.", nameof(fileName));
            }
            _originFileName = GetFileName();
            SetFileName(fileName);
        }

        public void Dispose()
        {
            SetFileName(_originFileName);
        }

        internal static string GetFileName()
        {
            return _asyncLocalFileName.Value;
        }

        private static void SetFileName(string fileName)
        {
            _asyncLocalFileName.Value = fileName;
        }

        public static object Capture()
        {
            return new CapturedLoggerFileScope();
        }

        public static LoggerFileScope Restore(object captured)
        {
            var capturedScope = captured as CapturedLoggerFileScope;
            if (capturedScope == null)
            {
                return null;
            }
            return new LoggerFileScope(capturedScope.FileName);
        }

        private sealed class CapturedLoggerFileScope
        {
            public string FileName { get; } = GetFileName();
        }
    }
}
