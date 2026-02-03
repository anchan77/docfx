// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.YamlSerialization
{
    using System;

    /// <summary>
    /// Options that control the serialization process.
    /// Note: This was originally in YamlDotNet but was removed in version 16.x.
    /// We maintain it here for backward compatibility with DocFX serialization code.
    /// </summary>
    [Flags]
    public enum SerializationOptions
    {
        /// <summary>
        /// Serializes using the default options.
        /// </summary>
        None = 0,

        /// <summary>
        /// Ensures that it will be possible to deserialize the serialized objects.
        /// </summary>
        Roundtrip = 1,

        /// <summary>
        /// If this flag is specified, if the same object appears more than once in the
        /// serialization graph, it will be serialized each time instead of just once.
        /// </summary>
        DisableAliases = 2,

        /// <summary>
        /// Forces every value to be serialized, even if it is the default value for that type.
        /// </summary>
        EmitDefaults = 4,

        /// <summary>
        /// Ensures that the result of the serialization is valid JSON.
        /// </summary>
        JsonCompatible = 8,

        /// <summary>
        /// Use the static type of values instead of their actual type.
        /// </summary>
        DefaultToStaticType = 16,
    }
}
