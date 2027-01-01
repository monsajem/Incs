using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Monsajem_Incs.Serialization.Runtime
{
    /// <summary>
    /// Runtime-compiled serializer kept separate from the legacy Serialization engine.
    /// Each closed root type is compiled once and its generated delegates are cached.
    /// </summary>
    public static class RuntimeSerializer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static byte[] Serialize<T>(T value) =>
            Cache<T>.Serialize(value);

        /// <summary>
        /// Writes a reference-free value type directly into caller-owned memory.
        /// Returns the number of bytes written.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int Serialize<T>(T value, Span<byte> destination) =>
            Cache<T>.Serialize(value, destination);

        /// <summary>
        /// Serializes into a disposable buffer lease. The returned Memory/Span
        /// directly views the writer's final buffer; no ToArray copy is performed.
        /// Dispose the lease only after the consumer has finished using the memory.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static RuntimeSerializedBuffer SerializeOwned<T>(
            T value,
            Action<Type> TrustToType = null,
            bool ClearBufferOnDispose = false) =>
            Cache<T>.SerializeOwned(value, TrustToType, ClearBufferOnDispose);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static byte[] Serialize<T>(
            T value,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null) =>
            Cache<T>.Serialize(value, TrustToType, TrustToMethod);

        /// <summary>
        /// Writes one value into an existing writer. No byte array is created and
        /// the same writer is passed through every nested and polymorphic codec.
        /// Multiple values may be appended to one writer.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static void Serialize<T>(RuntimeWriter writer, T value) =>
            Cache<T>.Serialize(writer, value);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static void Serialize<T>(
            RuntimeWriter writer,
            T value,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null) =>
            Cache<T>.Serialize(writer, value, TrustToType, TrustToMethod);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(byte[] Data) =>
            Cache<T>.Deserialize(Data);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(
            byte[] Data,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null) =>
            Cache<T>.Deserialize(Data, TrustToType, TrustToMethod);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(byte[] Data, ref int From) =>
            Cache<T>.Deserialize(Data, ref From);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(
            byte[] Data,
            ref int From,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null) =>
            Cache<T>.Deserialize(Data, ref From, TrustToType, TrustToMethod);

        /// <summary>
        /// Returns a fixed serialized size for scalar types; -1 means variable size.
        /// Complex value types are field-encoded and are therefore reported as variable.
        /// </summary>
        public static int SizeOf<T>() => SizeCache<T>.Value;

        /// <summary>
        /// The first hop from every public generic API is into this closed generic
        /// cache. Its methods are JIT-compiled for T, so value-type paths can be
        /// specialized and inlined before any generated-code delegate is involved.
        /// The generated codec is held in a nested cache and is initialized only
        /// when the non-raw fallback is actually needed.
        /// </summary>
        private static class SizeCache<T>
        {
            public static readonly int Value = GetFixedSize(typeof(T));
        }

        private static class Cache<T>
        {
            private static readonly bool IsReferenceFree =
                RuntimeStructMemory.IsReferenceFree<T>();

            // Reference-aware types initialize generated code only when their
            // fallback is reached.
            private static class Generated
            {
                private static readonly RuntimeCompiledCodec Codec =
                    RuntimeSerializationRuntime.GetCodec(typeof(T));

                public static readonly RuntimeSerialize<T> Serialize =
                    (RuntimeSerialize<T>)Codec.TypedSerializeToWriter;

                public static readonly RuntimeDeserialize<T> Deserialize =
                    (RuntimeDeserialize<T>)Codec.TypedDeserialize;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static byte[] Serialize(T value) =>
                SerializeCore(value, null);

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static byte[] Serialize(
                T value,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not serialize delegates or methods. TrustToMethod is not used.");

                return SerializeCore(value, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static int Serialize(T value, Span<byte> destination) =>
                SerializeSpanCore(value, destination);

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            private static int SerializeSpanCore(T value, Span<byte> destination)
            {
                if (!IsReferenceFree)
                    throw new NotSupportedException(
                        "Span serialization supports only fixed-layout value types without managed references. Use RuntimeWriter for other types.");

                var size = Unsafe.SizeOf<T>();
                if (destination.Length < size)
                    throw new ArgumentException(
                        "The destination span is smaller than the serialized value.",
                        nameof(destination));

                Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), value);
                return size;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            private static byte[] SerializeCore(T value, Action<Type> trustToType)
            {
                if (IsReferenceFree)
                {
                    var size = Unsafe.SizeOf<T>();
                    var result = GC.AllocateUninitializedArray<byte>(size);
                    Unsafe.WriteUnaligned(ref MemoryMarshal.GetArrayDataReference(result), value);
                    return result;
                }

                return SerializeGenerated(value, trustToType);
            }

            public static RuntimeSerializedBuffer SerializeOwned(
                T value,
                Action<Type> trustToType,
                bool clearBufferOnDispose)
            {
                if (IsReferenceFree)
                {
                    var size = Unsafe.SizeOf<T>();
                    var result = GC.AllocateUninitializedArray<byte>(size);
                    Unsafe.WriteUnaligned(ref MemoryMarshal.GetArrayDataReference(result), value);
                    return new RuntimeSerializedBuffer(result, clearBufferOnDispose);
                }

                var writer = RuntimeWriter.Rent();
                try
                {
                    SerializeWriterCoreChecked(writer, value, trustToType);
                    return new RuntimeSerializedBuffer(writer, clearBufferOnDispose);
                }
                catch
                {
                    writer.Return(
                        clearWrittenBytes: false,
                        clearEntireBuffer: clearBufferOnDispose);
                    throw;
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private static byte[] SerializeGenerated(T value, Action<Type> trustToType)
            {
                var writer = RuntimeWriter.Rent();
                try
                {
                    Generated.Serialize(writer, value, trustToType);
                    return writer.ToArray();
                }
                finally
                {
                    writer.Return();
                }
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static void Serialize(RuntimeWriter writer, T value) =>
                SerializeWriterCore(writer, value, null);

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static void Serialize(
                RuntimeWriter writer,
                T value,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (writer == null)
                    throw new ArgumentNullException(nameof(writer));

                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not serialize delegates or methods. TrustToMethod is not used.");

                SerializeWriterCoreChecked(writer, value, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            private static void SerializeWriterCore(RuntimeWriter writer, T value, Action<Type> trustToType)
            {
                if (writer == null)
                    throw new ArgumentNullException(nameof(writer));

                SerializeWriterCoreChecked(writer, value, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            private static void SerializeWriterCoreChecked(
                RuntimeWriter writer,
                T value,
                Action<Type> trustToType)
            {
                writer.ResetReferences();
                if (IsReferenceFree)
                {
                    RuntimeStructMemory.WriteReferenceFree(writer, value);
                    return;
                }

                Generated.Serialize(writer, value, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static T Deserialize(byte[] data) =>
                DeserializeWholeCore(data, null);

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static T Deserialize(
                byte[] data,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not deserialize delegates or methods. TrustToMethod is not used.");

                return DeserializeWholeCore(data, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            private static T DeserializeWholeCore(byte[] data, Action<Type> trustToType)
            {
                if (data == null)
                    throw new ArgumentNullException(nameof(data));

                if (IsReferenceFree)
                {
                    var size = Unsafe.SizeOf<T>();
                    if (data.Length < size)
                        throw new System.IO.InvalidDataException("Serialized input ended unexpectedly.");

                    var value = Unsafe.ReadUnaligned<T>(ref data[0]);
                    if (size != data.Length)
                        throw new System.IO.InvalidDataException("Serialized payload contains trailing bytes.");
                    return value;
                }

                var result = Generated.Deserialize(data, 0, trustToType, out var position);
                if (position != data.Length)
                    throw new System.IO.InvalidDataException("Serialized payload contains trailing bytes.");
                return result;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static T Deserialize(byte[] data, ref int from) =>
                DeserializeOffsetCore(data, ref from, null);

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static T Deserialize(
                byte[] data,
                ref int from,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not deserialize delegates or methods. TrustToMethod is not used.");

                return DeserializeOffsetCore(data, ref from, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            private static T DeserializeOffsetCore(
                byte[] data,
                ref int from,
                Action<Type> trustToType)
            {
                if (data == null)
                    throw new ArgumentNullException(nameof(data));

                if (IsReferenceFree)
                {
                    var size = Unsafe.SizeOf<T>();
                    if ((uint)from > (uint)data.Length || data.Length - from < size)
                        throw new System.IO.InvalidDataException("Serialized input ended unexpectedly.");

                    var value = Unsafe.ReadUnaligned<T>(ref data[from]);
                    from += size;
                    return value;
                }

                var result = Generated.Deserialize(data, from, trustToType, out var position);
                from = position;
                return result;
            }
        }
        private static int GetFixedSize(Type type)
        {
            if (type.IsEnum)
                return GetFixedSize(Enum.GetUnderlyingType(type));

            if (type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte))
                return 1;
            if (type == typeof(short) || type == typeof(ushort) || type == typeof(char))
                return 2;
            if (type == typeof(int) || type == typeof(uint) || type == typeof(float))
                return 4;
            if (type == typeof(long) || type == typeof(ulong) || type == typeof(double) ||
                type == typeof(DateTime) || type == typeof(TimeSpan))
                return 8;
            if (type == typeof(Guid) || type == typeof(decimal) || type == typeof(DateTimeOffset))
                return 16;
            if (type.IsValueType)
                return RuntimeStructMemory.SizeOf(type);
            return -1;
        }
    }

    public static class RuntimeSerializationExtensions
    {
        public static void SerializeRuntime<T>(this RuntimeWriter writer, T value) =>
            RuntimeSerializer.Serialize(writer, value);

        public static void SerializeRuntime<T>(
            this RuntimeWriter writer,
            T value,
            Action<Type> TrustToType = null)
        {
            RuntimeSerializer.Serialize(writer, value, TrustToType);
        }

        public static byte[] SerializeRuntime<T>(this T value) =>
            RuntimeSerializer.Serialize(value);

        public static byte[] SerializeRuntime<T>(
            this T value,
            Action<Type> TrustToType = null)
        {
            return RuntimeSerializer.Serialize(value, TrustToType);
        }

        public static T DeserializeRuntime<T>(this byte[] data) =>
            RuntimeSerializer.Deserialize<T>(data);

        public static T DeserializeRuntime<T>(
            this byte[] data,
            Action<Type> TrustToType = null)
        {
            return RuntimeSerializer.Deserialize<T>(data, TrustToType);
        }
        public static T DeserializeRuntime<T>(
    this byte[] data, T SampleData ,
    Action<Type> TrustToType = null)
        {
            return RuntimeSerializer.Deserialize<T>(data, TrustToType);
        }

        public static T DeserializeRuntime<T>(this byte[] data, ref int From) =>
            RuntimeSerializer.Deserialize<T>(data, ref From);

        public static T DeserializeRuntime<T>(
            this byte[] data,
            ref int From,
            Action<Type> TrustToType = null)
        {
            return RuntimeSerializer.Deserialize<T>(data, ref From, TrustToType);
        }
    }
}
