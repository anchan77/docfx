// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.YamlSerialization.ObjectFactories
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Reflection.Emit;

    using YamlDotNet.Serialization;

    public class DefaultEmitObjectFactory : IObjectFactory
    {
        private readonly Dictionary<Type, Func<object>> _cache =
            new Dictionary<Type, Func<object>>();
        private static Type[] EmptyTypes => Type.EmptyTypes;

        public object Create(Type type)
        {
            if (!_cache.TryGetValue(type, out Func<object> func))
            {
                if (type.IsVisible)
                {
                    var ctor = type.GetConstructor(Type.EmptyTypes);
                    if (ctor != null)
                    {
                        func = CreateReferenceTypeFactory(ctor);
                    }
                    else if (type.IsValueType)
                    {
                        func = CreateValueTypeFactory(type);
                    }
                }
                if (func == null)
                {
                    var typeName = type.FullName;
                    func = () =>
                    {
                        throw new NotSupportedException(typeName);
                    };
                }
                _cache[type] = func;
            }
            return func();
        }

        // YamlDotNet 16.x new interface members
        public object CreatePrimitive(Type type)
        {
            return Create(type);
        }

        public bool GetDictionary(IObjectDescriptor descriptor, out IDictionary dictionary, out Type[] genericArguments)
        {
            var dictionaryType = descriptor.Type;
            var value = descriptor.Value;

            if (typeof(IDictionary).IsAssignableFrom(dictionaryType))
            {
                dictionary = value as IDictionary;
                if (dictionaryType.IsGenericType)
                {
                    genericArguments = dictionaryType.GetGenericArguments();
                }
                else
                {
                    genericArguments = null;
                }
                return true;
            }

            dictionary = null;
            genericArguments = null;
            return false;
        }

        public Type GetValueType(Type type)
        {
            return type;
        }

        public void ExecuteOnDeserializing(object value)
        {
            // No-op: This is a hook for types that need deserialization callbacks
        }

        public void ExecuteOnDeserialized(object value)
        {
            // No-op: This is a hook for types that need deserialization callbacks
        }

        public void ExecuteOnSerializing(object value)
        {
            // No-op: This is a hook for types that need serialization callbacks
        }

        public void ExecuteOnSerialized(object value)
        {
            // No-op: This is a hook for types that need serialization callbacks
        }

        private static Func<object> CreateReferenceTypeFactory(ConstructorInfo ctor)
        {
            var dm = new DynamicMethod(string.Empty, typeof(object), EmptyTypes);
            var il = dm.GetILGenerator();
            il.Emit(OpCodes.Newobj, ctor);
            if (ctor.DeclaringType.IsValueType)
            {
                il.Emit(OpCodes.Box, ctor.DeclaringType);
            }
            il.Emit(OpCodes.Ret);
            return (Func<object>)dm.CreateDelegate(typeof(Func<object>));
        }

        private static Func<object> CreateValueTypeFactory(Type type)
        {
            var dm = new DynamicMethod(string.Empty, typeof(object), EmptyTypes);
            var il = dm.GetILGenerator();
            il.DeclareLocal(type);
            il.Emit(OpCodes.Ldloca_S, (byte)0);
            il.Emit(OpCodes.Initobj, type);
            il.Emit(OpCodes.Ldloc_0);
            il.Emit(OpCodes.Box, type);
            il.Emit(OpCodes.Ret);
            return (Func<object>)dm.CreateDelegate(typeof(Func<object>));
        }
    }
}
