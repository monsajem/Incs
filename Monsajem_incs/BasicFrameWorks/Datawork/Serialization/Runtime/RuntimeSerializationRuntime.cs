using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Monsajem_Incs.Serialization.Runtime
{
    public readonly struct RuntimeDeserializeResult
    {
        public RuntimeDeserializeResult(object value, int position)
        {
            Value = value;
            Position = position;
        }

        public object Value { get; }
        public int Position { get; }
    }

    public delegate void RuntimeSerialize<T>(RuntimeWriter writer, T value, Action<Type> trustToType);
    public delegate byte[] RuntimeSerializeToArray<T>(T value, Action<Type> trustToType);
    public delegate void RuntimeWriteBody(RuntimeWriter writer, object instance, Action<Type> trustToType);
    public delegate object RuntimeReadNew(RuntimeReader reader, int referenceId, Action<Type> trustToType);
    public delegate object RuntimeReadValue(RuntimeReader reader, Action<Type> trustToType);

    /// <summary>
    /// Strongly typed root deserializer. The generated method writes the final
    /// reader position through the out parameter and does not box value types.
    /// </summary>
    public delegate T RuntimeDeserialize<T>(
        byte[] data,
        int offset,
        Action<Type> trustToType,
        out int position);

    public sealed class RuntimeCompiledCodec
    {
        internal RuntimeCompiledCodec(
            Func<object, Action<Type>, byte[]> serialize,
            Func<byte[], int, Action<Type>, RuntimeDeserializeResult> deserialize,
            Delegate typedSerialize,
            Delegate typedSerializeToWriter,
            Delegate typedDeserialize,
            RuntimeWriteBody writeBody,
            RuntimeReadNew readNew,
            RuntimeReadValue readValue,
            Delegate typedSerializeToArray,
            Delegate typedDeserializeFromArray)
        {
            Serialize = serialize;
            Deserialize = deserialize;
            TypedSerialize = typedSerialize;
            TypedSerializeToWriter = typedSerializeToWriter;
            TypedDeserialize = typedDeserialize;
            WriteBody = writeBody;
            ReadNew = readNew;
            ReadValue = readValue;
            TypedSerializeToArray = typedSerializeToArray;
            TypedDeserializeFromArray = typedDeserializeFromArray;
        }

        /// <summary>
        /// Compatibility convenience entry point. It creates one writer at this
        /// outer boundary and returns its bytes. The generated codec itself writes
        /// into a caller-provided writer.
        /// </summary>
        public Func<object, Action<Type>, byte[]> Serialize { get; }

        /// <summary>
        /// Compatibility entry point for callers that need the resulting offset.
        /// </summary>
        public Func<byte[], int, Action<Type>, RuntimeDeserializeResult> Deserialize { get; }

        /// <summary>
        /// Compatibility typed serializer Func<T, Action<Type>, byte[]>.
        /// Use TypedSerializeToWriter on hot paths to reuse a caller-owned writer.
        /// </summary>
        public Delegate TypedSerialize { get; }

        /// <summary>
        /// Typed RuntimeSerialize<T> that writes into the caller-provided writer.
        /// It does not allocate a writer or produce a byte[].
        /// </summary>
        public Delegate TypedSerializeToWriter { get; }

        /// <summary>
        /// Typed RuntimeDeserialize<T> for the exact codec root type.
        /// </summary>
        public Delegate TypedDeserialize { get; }

        public RuntimeWriteBody WriteBody { get; }
        public RuntimeReadNew ReadNew { get; }
        public RuntimeReadValue ReadValue { get; }

        /// <summary>
        /// Direct exact-size byte-array path for flat scalar structs. Null when
        /// the root shape requires the general reference-aware writer.
        /// </summary>
        public Delegate TypedSerializeToArray { get; }

        /// <summary>
        /// Direct offset-aware byte-array reader for flat scalar structs.
        /// Null when the root shape requires the general reader.
        /// </summary>
        public Delegate TypedDeserializeFromArray { get; }
    }

    /// <summary>
    /// Shared runtime services used by generated serializers for polymorphic
    /// fields and values whose concrete type is known only at runtime.
    /// </summary>
    public static class RuntimeSerializationRuntime
    {
        /// <summary>
        /// Calls an interface member on a struct through a constrained generic
        /// call. This avoids boxing the struct on the serializer's hot path.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool CanSerialize<T>(ref T value) where T : IWhenCanSerialize =>
            value.CanSerialize;

        /// <summary>
        /// Runs the post-deserialization callback on a struct without boxing it.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AfterDeserialize<T>(ref T value) where T : IAfterDeserialize =>
            value.AfterDeserialize();

        /// <summary>
        /// Reads custom-serialized data from a struct through a constrained generic
        /// call, without boxing the source value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TData GetData<T, TData>(ref T value)
            where T : ISerializable<TData> =>
            value.GetData();

        /// <summary>
        /// Restores custom-serialized struct data without boxing the target.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetData<T, TData>(ref T value, TData data)
            where T : ISerializable<TData> =>
            value.SetData(data);
        /// <summary>
        /// Reinterprets a closed generated root type without boxing or a runtime cast.
        /// The generated codec closes T with exactly TConcrete before any delegate is
        /// exposed, so these aliases are type-safe at the codec boundary.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref TConcrete Reinterpret<TSource, TConcrete>(ref TSource value) =>
            ref Unsafe.As<TSource, TConcrete>(ref value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TConcrete ReinterpretValue<TSource, TConcrete>(TSource value) =>
            Unsafe.As<TSource, TConcrete>(ref value);

        private static readonly ConcurrentDictionary<Type, Lazy<RuntimeCompiledCodec>> Codecs =
            new ConcurrentDictionary<Type, Lazy<RuntimeCompiledCodec>>();

        public static RuntimeCompiledCodec GetCodec(Type type)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            return Codecs.GetOrAdd(
                type,
                t => new Lazy<RuntimeCompiledCodec>(
                    () => RuntimeSerializerCodeGenerator.Compile(t),
                    LazyThreadSafetyMode.ExecutionAndPublication)).Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteDynamic<T>(
            RuntimeWriter writer,
            T value,
            Type expectedType,
            Action<Type> trustToType)
            where T : class =>
            WriteDynamic(writer, (object)value, expectedType, trustToType);

        public static void WriteDynamic(
            RuntimeWriter writer,
            object value,
            Type expectedType,
            Action<Type> trustToType)
        {
            if (value == null)
            {
                writer.WriteNullReference();
                return;
            }

            if (value is IWhenCanSerialize conditional && !conditional.CanSerialize)
            {
                writer.WriteNullReference();
                return;
            }

            var runtimeType = value.GetType();
            if (!expectedType.IsAssignableFrom(runtimeType))
                throw new InvalidOperationException(
                    "Runtime value type is not assignable to the declared field type.");

            var typeName = runtimeType.AssemblyQualifiedName;
            if (string.IsNullOrEmpty(typeName))
                throw new InvalidOperationException("Runtime type does not have an assembly-qualified name.");

            if (runtimeType.IsValueType)
            {
                writer.WriteDynamicValueHeader();
                writer.WriteString(typeName);
                trustToType?.Invoke(runtimeType);
                GetCodec(runtimeType).WriteBody(writer, value, trustToType);
                return;
            }

            if (writer.BeginDynamicReference(value))
            {
                writer.WriteString(typeName);
                trustToType?.Invoke(runtimeType);
                GetCodec(runtimeType).WriteBody(writer, value, trustToType);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadDynamic<T>(
            RuntimeReader reader,
            Type expectedType,
            Action<Type> trustToType)
            where T : class =>
            (T)ReadDynamic(reader, expectedType, trustToType);

        public static object ReadDynamic(
            RuntimeReader reader,
            Type expectedType,
            Action<Type> trustToType)
        {
            return ReadDynamicAfterToken(
                reader,
                reader.ReadReferenceToken(),
                expectedType,
                trustToType);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadDynamicAfterToken<T>(
            RuntimeReader reader,
            RuntimeReferenceToken token,
            Type expectedType,
            Action<Type> trustToType)
            where T : class =>
            (T)ReadDynamicAfterToken(reader, token, expectedType, trustToType);

        public static object ReadDynamicAfterToken(
            RuntimeReader reader,
            RuntimeReferenceToken token,
            Type expectedType,
            Action<Type> trustToType)
        {
            if (token.Kind == 0)
                return null;

            if (token.Kind == 2)
            {
                var existing = reader.GetReference(token.Id);
                if (!expectedType.IsInstanceOfType(existing))
                    throw new InvalidDataException("Referenced object is not assignable to the declared field type.");
                return existing;
            }

            if (token.Kind != 3 && token.Kind != 4)
                throw new InvalidDataException("Expected a runtime-polymorphic object marker.");

            var typeName = reader.ReadString();
            if (string.IsNullOrWhiteSpace(typeName))
                throw new InvalidDataException("Runtime type name is missing.");

            var runtimeType = Type.GetType(typeName, throwOnError: false);
            if (runtimeType == null)
                throw new TypeLoadException("Runtime type could not be resolved: " + typeName);

            if (!expectedType.IsAssignableFrom(runtimeType))
                throw new InvalidDataException("Serialized runtime type is not assignable to the declared field type.");

            if (token.Kind == 3 && runtimeType.IsValueType)
                throw new InvalidDataException("A value type cannot use a reference-definition marker.");

            if (token.Kind == 4 && !runtimeType.IsValueType)
                throw new InvalidDataException("A reference type cannot use a value-definition marker.");

            trustToType?.Invoke(runtimeType);

            var codec = GetCodec(runtimeType);
            return token.Kind == 3
                ? codec.ReadNew(reader, token.Id, trustToType)
                : codec.ReadValue(reader, trustToType);
        }
    }

    /// <summary>
    /// Legacy-compatible raw CLR-memory operations for value types that contain
    /// no managed references. The bytes include the complete CLR layout/padding.
    /// </summary>
    public static class RuntimeStructMemory
    {
        // Resolve this once per closed T without constructing a RuntimeCompiledCodec.
        // RuntimeHelpers.IsReferenceOrContainsReferences<T>() is a runtime intrinsic,
        // so no reflection or generated-code compilation is needed on this path.
        private static class ReferenceFreeCache<T>
        {
            public static readonly bool Value =
                typeof(T).IsValueType &&
                !typeof(T).IsByRefLike &&
                Nullable.GetUnderlyingType(typeof(T)) == null &&
                !RuntimeHelpers.IsReferenceOrContainsReferences<T>();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsReferenceFree<T>() => ReferenceFreeCache<T>.Value;

        // Keep reflection metadata lazy: fixed-layout generic paths must not
        // initialize reflection state merely to test their eligibility.
        private static class ReflectionCache
        {
            public static readonly MethodInfo IsReferenceFreeMethod =
                typeof(RuntimeHelpers).GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .Single(method =>
                        method.Name == nameof(RuntimeHelpers.IsReferenceOrContainsReferences) &&
                        method.IsGenericMethodDefinition &&
                        method.GetParameters().Length == 0);

            public static readonly MethodInfo SizeOfMethod =
                typeof(RuntimeStructMemory).GetMethod(
                    nameof(SizeOfGeneric),
                    BindingFlags.NonPublic | BindingFlags.Static);
        }

        public static bool IsReferenceFree(Type type)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            if (!type.IsValueType ||
                type.IsByRefLike ||
                Nullable.GetUnderlyingType(type) != null)
                return false;

            return !(bool)ReflectionCache.IsReferenceFreeMethod.MakeGenericMethod(type).Invoke(null, null);
        }

        public static int SizeOf(Type type)
        {
            if (!IsReferenceFree(type))
                return -1;

            return (int)ReflectionCache.SizeOfMethod.MakeGenericMethod(type).Invoke(null, null);
        }

        private static int SizeOfGeneric<T>() where T : struct =>
            Unsafe.SizeOf<T>();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] ToArray<T>(T value) where T : struct
        {
            EnsureReferenceFree<T>();
            var size = Unsafe.SizeOf<T>();
            var result = new byte[size];

            Unsafe.As<byte, T>(ref result[0]) = value;

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Read<T>(byte[] data, int offset, out int position) where T : struct
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            EnsureReferenceFree<T>();
            var size = Unsafe.SizeOf<T>();
            if ((uint)offset > (uint)data.Length || data.Length - offset < size)
                throw new InvalidDataException("Serialized input ended unexpectedly.");

            var value = Unsafe.ReadUnaligned<T>(ref data[offset]);
            position = offset + size;
            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write<T>(RuntimeWriter writer, T value) where T : struct
        {
            if (writer == null)
                throw new ArgumentNullException(nameof(writer));

            EnsureReferenceFree<T>();
            var bytes = MemoryMarshal.AsBytes(
                MemoryMarshal.CreateReadOnlySpan(ref value, 1));
            writer.WriteRawBytes(bytes);
        }

        // Generic root serializers cannot express a struct constraint on T.
        // This internal entry point is guarded by the cached eligibility test.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void WriteReferenceFree<T>(RuntimeWriter writer, T value)
        {
            if (writer == null)
                throw new ArgumentNullException(nameof(writer));

            if (!IsReferenceFree<T>())
                throw new InvalidOperationException(
                    "Raw struct serialization requires a reference-free value type.");

            ref var firstByte = ref Unsafe.As<T, byte>(ref value);
            writer.WriteRawBytes(
                MemoryMarshal.CreateReadOnlySpan(ref firstByte, Unsafe.SizeOf<T>()));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Read<T>(RuntimeReader reader) where T : struct
        {
            if (reader == null)
                throw new ArgumentNullException(nameof(reader));

            EnsureReferenceFree<T>();
            return reader.ReadRawStruct<T>();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void EnsureReferenceFree<T>() where T : struct
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                throw new InvalidOperationException(
                    "Raw struct serialization cannot contain managed references.");
        }
    }


}
