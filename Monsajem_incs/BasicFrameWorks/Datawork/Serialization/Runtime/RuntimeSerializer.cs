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
            Action<MethodInfo> TrustToMethod = null)
        {
            if (TrustToMethod != null)
                throw new NotSupportedException(
                    "The runtime serializer does not serialize delegates or methods. TrustToMethod is not used.");

            // Flat reference-free value types need no generated codec. Keep this
            // path independent from Cache<T>, whose initialization compiles the
            // full generated codec with Roslyn.
            if (RuntimeStructMemory.IsReferenceFree<T>())
            {
                // Keep the copy in this generic method so the JIT sees the exact
                // operation at the call site. This matches the legacy fixed-size path.
                var size = Unsafe.SizeOf<T>();
                var result = new byte[size];
                Unsafe.As<byte, T>(ref result[0]) = value;
                return result;
            }

            return SerializeToWriterFallback(value, TrustToType);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static byte[] SerializeToWriterFallback<T>(T value, Action<Type> trustToType)
        {
            var writer = new RuntimeWriter();
            Serialize(writer, value, trustToType);
            return writer.ToArray();
        }

        /// <summary>
        /// Writes one value into an existing writer. No byte array is created and
        /// the same writer is passed through every nested and polymorphic codec.
        /// Multiple values may be appended to one writer.
        /// </summary>
        public static void Serialize<T>(
            RuntimeWriter writer,
            T value,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null)
        {
            if (writer == null)
                throw new ArgumentNullException(nameof(writer));

            if (TrustToMethod != null)
                throw new NotSupportedException(
                    "The runtime serializer does not serialize delegates or methods. TrustToMethod is not used.");

            writer.ResetReferences();
            if (RuntimeStructMemory.IsReferenceFree<T>())
            {
                RuntimeStructMemory.WriteReferenceFree(writer, value);
                return;
            }

            Cache<T>.Serialize(writer, value, TrustToType);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(
            byte[] Data,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null)
        {
            if (TrustToMethod != null)
                throw new NotSupportedException(
                    "The runtime serializer does not deserialize delegates or methods. TrustToMethod is not used.");

            if (Data == null)
                throw new ArgumentNullException(nameof(Data));

            if (RuntimeStructMemory.IsReferenceFree<T>())
            {
                var size = Unsafe.SizeOf<T>();
                if (Data.Length < size)
                    throw new System.IO.InvalidDataException("Serialized input ended unexpectedly.");

                var fixedResult = Unsafe.ReadUnaligned<T>(ref Data[0]);
                if (size != Data.Length)
                    throw new System.IO.InvalidDataException("Serialized payload contains trailing bytes.");
                return fixedResult;
            }

            var result = Cache<T>.Deserialize(Data, 0, TrustToType, out var position);
            if (position != Data.Length)
                throw new System.IO.InvalidDataException("Serialized payload contains trailing bytes.");
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static T Deserialize<T>(
            byte[] Data,
            ref int From,
            Action<Type> TrustToType = null,
            Action<MethodInfo> TrustToMethod = null)
        {
            if (TrustToMethod != null)
                throw new NotSupportedException(
                    "The runtime serializer does not deserialize delegates or methods. TrustToMethod is not used.");

            if (Data == null)
                throw new ArgumentNullException(nameof(Data));

            if (RuntimeStructMemory.IsReferenceFree<T>())
            {
                var size = Unsafe.SizeOf<T>();
                if ((uint)From > (uint)Data.Length || Data.Length - From < size)
                    throw new System.IO.InvalidDataException("Serialized input ended unexpectedly.");

                var fixedResult = Unsafe.ReadUnaligned<T>(ref Data[From]);
                From += size;
                return fixedResult;
            }

            var result = Cache<T>.Deserialize(Data, From, TrustToType, out var position);
            From = position;
            return result;
        }

        /// <summary>
        /// Returns a fixed serialized size for scalar types; -1 means variable size.
        /// Complex value types are field-encoded and are therefore reported as variable.
        /// </summary>
        public static int SizeOf<T>() => GetFixedSize(typeof(T));

        private static class Cache<T>
        {
            private static readonly RuntimeCompiledCodec Codec =
                RuntimeSerializationRuntime.GetCodec(typeof(T));

            public static readonly RuntimeSerialize<T> Serialize =
                (RuntimeSerialize<T>)Codec.TypedSerializeToWriter;

            public static readonly RuntimeDeserialize<T> Deserialize =
                (RuntimeDeserialize<T>)Codec.TypedDeserialize;

            public static readonly RuntimeSerializeToArray<T> SerializeToArray =
                Codec.TypedSerializeToArray as RuntimeSerializeToArray<T>;

            public static readonly RuntimeDeserialize<T> DeserializeFromArray =
                Codec.TypedDeserializeFromArray as RuntimeDeserialize<T>;

            public static readonly bool HasRawStructMemoryFastPath =
                SerializeToArray != null && DeserializeFromArray != null;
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
