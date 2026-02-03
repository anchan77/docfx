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

    using Microsoft.DocAsCode.YamlSerialization.NodeTypeResolvers;
    using Microsoft.DocAsCode.YamlSerialization.ObjectFactories;

    /// <summary>
    /// A facade for the YAML library with the standard configuration.
    /// </summary>
    public sealed class YamlDeserializer
    {
        // Note: YamlDotNet 16.x already registers built-in tag mappings for common YAML types
        // (map, bool, float, int, str, timestamp) so we don't need to re-register them.
        // We only keep custom tag mappings here.
        private readonly Dictionary<string, Type> _tagMappings;
        private readonly List<IYamlTypeConverter> _converters;
        private readonly IDeserializer _innerDeserializer;

        public YamlDeserializer(
            IObjectFactory objectFactory = null,
            INamingConvention namingConvention = null,
            bool ignoreUnmatched = false,
            bool ignoreNotFoundAnchor = true)
        {
            objectFactory = objectFactory ?? new DefaultEmitObjectFactory();
            namingConvention = namingConvention ?? NullNamingConvention.Instance;

            // Custom tag mappings (YamlDotNet 16.x already includes standard YAML tag mappings)
            _tagMappings = new Dictionary<string, Type>();
            // YamlDotNet 16.x already includes built-in converters like GuidConverter
            _converters = new List<IYamlTypeConverter>();

            // Build the inner deserializer using YamlDotNet 16.x builder pattern
            var builder = new DeserializerBuilder()
                .WithNamingConvention(namingConvention)
                .WithObjectFactory(objectFactory);

            if (ignoreUnmatched)
            {
                builder = builder.IgnoreUnmatchedProperties();
            }

            // Add custom type inspectors for extensible members
            builder = builder.WithTypeInspector(inner => new ExtensibleDeserializerTypeInspector(inner));

            // Add node type resolver for scalar type inference
            builder = builder.WithNodeTypeResolver(new ScalarYamlNodeTypeResolver());

            // Custom tag mappings would be added here if needed
            foreach (var mapping in _tagMappings)
            {
                builder = builder.WithTagMapping(new TagName(mapping.Key), mapping.Value);
            }

            _innerDeserializer = builder.Build();
        }

        public void RegisterTagMapping(string tag, Type type)
        {
            _tagMappings.Add(tag, type);
        }

        public void RegisterTypeConverter(IYamlTypeConverter typeConverter)
        {
            _converters.Add(typeConverter);
        }

        public T Deserialize<T>(TextReader input)
        {
            return _innerDeserializer.Deserialize<T>(input);
        }

        public object Deserialize(TextReader input)
        {
            return _innerDeserializer.Deserialize(input);
        }

        public object Deserialize(TextReader input, Type type)
        {
            return _innerDeserializer.Deserialize(input, type);
        }

        public T Deserialize<T>(IParser reader)
        {
            return _innerDeserializer.Deserialize<T>(reader);
        }

        public object Deserialize(IParser reader)
        {
            return _innerDeserializer.Deserialize(reader);
        }

        /// <summary>
        /// Deserializes an object of the specified type.
        /// </summary>
        /// <param name="parser">The <see cref="IParser" /> where to deserialize the object.</param>
        /// <param name="type">The static type of the object to deserialize.</param>
        /// <returns>Returns the deserialized object.</returns>
        public object Deserialize(IParser parser, Type type)
        {
            if (parser == null)
            {
                throw new ArgumentNullException("reader");
            }

            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            return _innerDeserializer.Deserialize(parser, type);
        }

        /// <summary>
        /// Type inspector that handles extensible members deserialization.
        /// </summary>
        private sealed class ExtensibleDeserializerTypeInspector : ITypeInspector
        {
            private readonly ITypeInspector _inner;

            public ExtensibleDeserializerTypeInspector(ITypeInspector inner)
            {
                _inner = inner;
            }

            public IEnumerable<IPropertyDescriptor> GetProperties(Type type, object container)
            {
                return _inner.GetProperties(type, container);
            }

            public IPropertyDescriptor GetProperty(Type type, object container, string name, bool ignoreUnmatched, bool caseInsensitivePropertyMatching)
            {
                // First try the inner type inspector
                var prop = _inner.GetProperty(type, container, name, true, caseInsensitivePropertyMatching);
                if (prop != null)
                {
                    return prop;
                }

                // Check for extensible member properties that might match this key
                foreach (var propInfo in type.GetProperties())
                {
                    var attrs = propInfo.GetCustomAttributes(typeof(ExtensibleMemberAttribute), false);
                    if (attrs.Length > 0)
                    {
                        var extAttr = (ExtensibleMemberAttribute)attrs[0];
                        if (name.StartsWith(extAttr.Prefix))
                        {
                            var keyName = name.Substring(extAttr.Prefix.Length);
                            return new ExtensibleMemberPropertyDescriptor(
                                propInfo,
                                name,
                                keyName,
                                extAttr.Prefix);
                        }
                    }
                }

                // Return null if not found and ignoreUnmatched is true
                if (ignoreUnmatched)
                {
                    return null;
                }

                // Otherwise, delegate to the inner inspector which will throw
                return _inner.GetProperty(type, container, name, false, caseInsensitivePropertyMatching);
            }

            public string GetEnumName(Type enumType, string name) => _inner.GetEnumName(enumType, name);

            public string GetEnumValue(object enumValue) => _inner.GetEnumValue(enumValue);
        }

        /// <summary>
        /// Property descriptor for extensible member dictionary entries during deserialization.
        /// </summary>
        private sealed class ExtensibleMemberPropertyDescriptor : IPropertyDescriptor
        {
            private readonly System.Reflection.PropertyInfo _dictionaryProperty;
            private readonly string _fullName;
            private readonly string _keyName;
            private readonly string _prefix;

            public ExtensibleMemberPropertyDescriptor(
                System.Reflection.PropertyInfo dictionaryProperty,
                string fullName,
                string keyName,
                string prefix)
            {
                _dictionaryProperty = dictionaryProperty;
                _fullName = fullName;
                _keyName = keyName;
                _prefix = prefix;

                // Determine value type from the dictionary property
                var dictType = dictionaryProperty.PropertyType;
                var genericArgs = dictType.GetGenericArguments();
                Type = genericArgs.Length >= 2 ? genericArgs[1] : typeof(object);
            }

            public string Name => _fullName;
            public Type Type { get; }
            public Type TypeOverride { get; set; }
            public int Order { get; set; }
            public ScalarStyle ScalarStyle { get; set; }
            public bool CanWrite => true;
            public bool AllowNulls => true;
            public bool Required => false;
            public Type ConverterType => null;

            public T GetCustomAttribute<T>() where T : Attribute => null;

            public IObjectDescriptor Read(object target)
            {
                var dict = _dictionaryProperty.GetValue(target) as System.Collections.IDictionary;
                var value = dict?[_keyName];
                return new ObjectDescriptor(value, Type, Type, ScalarStyle);
            }

            public void Write(object target, object value)
            {
                var dict = _dictionaryProperty.GetValue(target) as System.Collections.IDictionary;
                if (dict != null)
                {
                    dict[_keyName] = value;
                }
            }
        }
    }
}
