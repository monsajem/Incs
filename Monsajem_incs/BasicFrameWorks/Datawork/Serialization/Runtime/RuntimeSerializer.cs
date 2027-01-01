using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Monsajem_Incs.Serialization.Runtime
{
    /// <summary>
    /// Runtime-compiled serializer kept separate from the legacy Serialization engine.
    /// Each closed root type is compiled once and its generated delegates are cached.
    /// </summary>
    public static class RuntimeSerializer
    {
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
        public static void Serialize<T>(
            RuntimeWriter writer,
            T value,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null) =>
            Cache<T>.Serialize(writer, value, TrustToType, TrustToMethod);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(
            byte[] Data,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null) =>
            Cache<T>.Deserialize(Data, TrustToType, TrustToMethod);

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
        public static int SizeOf<T>() => GetFixedSize(typeof(T));

        /// <summary>
        /// The first hop from every public generic API is into this closed generic
        /// cache. Its methods are JIT-compiled for T, so value-type paths can be
        /// specialized and inlined before any generated-code delegate is involved.
        /// The generated codec is held in a nested cache and is initialized only
        /// when the non-raw fallback is actually needed.
        /// </summary>
        private static class Cache<T>
        {
            private static readonly bool IsReferenceFree =
                RuntimeStructMemory.IsReferenceFree<T>();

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
            public static byte[] Serialize(
                T value,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not serialize delegates or methods. TrustToMethod is not used.");

                if (IsReferenceFree)
                {
                    // This closed generic method is specialized by the JIT for T.
                    var size = Unsafe.SizeOf<T>();
                    var result = new byte[size];
                    Unsafe.As<byte, T>(ref result[0]) = value;
                    return result;
                }

                return SerializeGenerated(value, trustToType);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private static byte[] SerializeGenerated(T value, Action<Type> trustToType)
            {
                var writer = new RuntimeWriter();
                writer.ResetReferences();
                Generated.Serialize(writer, value, trustToType);
                return writer.ToArray();
            }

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

                writer.ResetReferences();
                if (IsReferenceFree)
                {
                    RuntimeStructMemory.WriteReferenceFree(writer, value);
                    return;
                }

                Generated.Serialize(writer, value, trustToType);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
            public static T Deserialize(
                byte[] data,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not deserialize delegates or methods. TrustToMethod is not used.");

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
            public static T Deserialize(
                byte[] data,
                ref int from,
                Action<Type> trustToType,
                Action<MethodInfo> trustToMethod)
            {
                if (trustToMethod != null)
                    throw new NotSupportedException(
                        "The runtime serializer does not deserialize delegates or methods. TrustToMethod is not used.");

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
        public static void SerializeRuntime<T>(
            this RuntimeWriter writer,
            T value,
            Action<Type> TrustToType = null)
        {
            RuntimeSerializer.Serialize(writer, value, TrustToType);
        }

        public static byte[] SerializeRuntime<T>(
            this T value,
            Action<Type> TrustToType = null)
        {
            return RuntimeSerializer.Serialize(value, TrustToType);
        }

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

        public static T DeserializeRuntime<T>(
            this byte[] data,
            ref int From,
            Action<Type> TrustToType = null)
        {
            return RuntimeSerializer.Deserialize<T>(data, ref From, TrustToType);
        }
    }
}
