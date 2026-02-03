// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.YamlSerialization
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using YamlDotNet.Core;
    using YamlDotNet.Core.Events;
    using YamlDotNet.Serialization;
    using YamlDotNet.Serialization.NamingConventions;


    public class YamlSerializer
    {
        internal IList<IYamlTypeConverter> Converters { get; set; }
        private readonly SerializationOptions _options;
        private readonly INamingConvention _namingConvention;
        private readonly ISerializer _innerSerializer;

        public YamlSerializer(SerializationOptions options = SerializationOptions.None, INamingConvention namingConvention = null)
        {
            _options = options;
            _namingConvention = namingConvention ?? NullNamingConvention.Instance;

            // YamlDotNet 16.x already includes built-in converters like GuidConverter
            Converters = new List<IYamlTypeConverter>();

            // Build the inner serializer using YamlDotNet 16.x builder pattern
            // Note: WithQuotingNecessaryStrings must be called first before other "With" methods
            var builder = new SerializerBuilder()
                .WithQuotingNecessaryStrings(quoteYaml1_1Strings: true) // Preserve strings like "null", "true", "false", etc.
                .WithNamingConvention(_namingConvention)
                .ConfigureDefaultValuesHandling(
                    IsOptionSet(SerializationOptions.EmitDefaults)
                        ? DefaultValuesHandling.Preserve
                        : DefaultValuesHandling.OmitNull);

            if (IsOptionSet(SerializationOptions.DisableAliases))
            {
                builder = builder.DisableAliases();
            }

            if (IsOptionSet(SerializationOptions.JsonCompatible))
            {
                builder = builder.JsonCompatible();
            }

            // Add custom type inspectors for extensible members
            builder = builder.WithTypeInspector(inner => new ExtensibleSerializerTypeInspector(inner));

            _innerSerializer = builder.Build();
        }

        private bool IsOptionSet(SerializationOptions option)
        {
            return (_options & option) != 0;
        }

        public void Serialize(TextWriter writer, object graph)
        {
            _innerSerializer.Serialize(writer, graph);
        }

        public void Serialize(IEmitter emitter, object graph)
        {
            if (emitter == null)
            {
                throw new ArgumentNullException("emitter");
            }

            _innerSerializer.Serialize(emitter, graph);
        }

        public void SerializeValue(IEmitter emitter, object value, Type type)
        {
            _innerSerializer.Serialize(emitter, value, type);
        }

        /// <summary>
        /// Type inspector that handles extensible members serialization.
        /// </summary>
        private sealed class ExtensibleSerializerTypeInspector : ITypeInspector
        {
            private readonly ITypeInspector _inner;

            public ExtensibleSerializerTypeInspector(ITypeInspector inner)
            {
                _inner = inner;
            }

            public IEnumerable<IPropertyDescriptor> GetProperties(Type type, object container)
            {
                // Get regular properties first (excluding those with ExtensibleMember attribute)
                foreach (var prop in _inner.GetProperties(type, container))
                {
                    // Check if this is an extensible member property
                    var propInfo = type.GetProperty(prop.Name);
                    if (propInfo != null)
                    {
                        var attrs = propInfo.GetCustomAttributes(typeof(ExtensibleMemberAttribute), false);
                        if (attrs.Length > 0)
                        {
                            // Skip extensible member dictionary properties - we'll emit them as individual keys
                            continue;
                        }
                    }
                    yield return prop;
                }

                // Add extensible member properties
                if (container != null)
                {
                    foreach (var prop in GetExtensibleProperties(type, container))
                    {
                        yield return prop;
                    }
                }
            }

            private IEnumerable<IPropertyDescriptor> GetExtensibleProperties(Type type, object container)
            {
                foreach (var prop in type.GetProperties())
                {
                    var attrs = prop.GetCustomAttributes(typeof(ExtensibleMemberAttribute), false);
                    if (attrs.Length > 0)
                    {
                        var extAttr = (ExtensibleMemberAttribute)attrs[0];
                        var value = prop.GetValue(container);
                        if (value is System.Collections.IDictionary dict)
                        {
                            foreach (System.Collections.DictionaryEntry entry in dict)
                            {
                                var keyName = extAttr.Prefix + entry.Key.ToString();
                                yield return new ExtensibleMemberPropertyDescriptor(
                                    keyName,
                                    entry.Value,
                                    entry.Value?.GetType() ?? typeof(object));
                            }
                        }
                    }
                }
            }

            public IPropertyDescriptor GetProperty(Type type, object container, string name, bool ignoreUnmatched, bool caseInsensitivePropertyMatching)
            {
                return _inner.GetProperty(type, container, name, ignoreUnmatched, caseInsensitivePropertyMatching);
            }

            public string GetEnumName(Type enumType, string name) => _inner.GetEnumName(enumType, name);

            public string GetEnumValue(object enumValue) => _inner.GetEnumValue(enumValue);
        }

        /// <summary>
        /// Property descriptor for extensible member dictionary entries.
        /// </summary>
        private sealed class ExtensibleMemberPropertyDescriptor : IPropertyDescriptor
        {
            private readonly object _value;

            public ExtensibleMemberPropertyDescriptor(string name, object value, Type type)
            {
                Name = name;
                _value = value;
                Type = type;
            }

            public string Name { get; }
            public Type Type { get; }
            public Type TypeOverride { get; set; }
            public int Order { get; set; }
            public ScalarStyle ScalarStyle { get; set; }
            public bool CanWrite => false;
            public bool AllowNulls => true;
            public bool Required => false;
            public Type ConverterType => null;

            public T GetCustomAttribute<T>() where T : Attribute => null;

            public IObjectDescriptor Read(object target)
            {
                return new ObjectDescriptor(_value, Type, Type, ScalarStyle);
            }

            public void Write(object target, object value)
            {
                throw new NotSupportedException("Extensible member properties are read-only during serialization.");
            }
        }
    }
}
