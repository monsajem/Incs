using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Monsajem_Incs.Serialization.Runtime
{
    public sealed class RuntimeWriter
    {
        private readonly ArrayBufferWriter<byte> _buffer = new ArrayBufferWriter<byte>();
        // Most scalar payloads contain no references. Allocate this table lazily
        // so primitive and flat value-type operations do not pay for it.
        private Dictionary<object, int> _references;
        private int _nextReferenceId;

        // A writer may contain multiple independent root values. Keep the byte
        // buffer, but start a fresh reference-ID scope for each root value.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ResetReferences()
        {
            _references?.Clear();
            _nextReferenceId = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteByte(byte value)
        {
            var span = _buffer.GetSpan(1);
            span[0] = value;
            _buffer.Advance(1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteBoolean(bool value) => WriteByte(value ? (byte)1 : (byte)0);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteInt16(short value)
        {
            var span = _buffer.GetSpan(2);
            BinaryPrimitives.WriteInt16LittleEndian(span, value);
            _buffer.Advance(2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUInt16(ushort value)
        {
            var span = _buffer.GetSpan(2);
            BinaryPrimitives.WriteUInt16LittleEndian(span, value);
            _buffer.Advance(2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteInt32(int value)
        {
            var span = _buffer.GetSpan(4);
            BinaryPrimitives.WriteInt32LittleEndian(span, value);
            _buffer.Advance(4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUInt32(uint value)
        {
            var span = _buffer.GetSpan(4);
            BinaryPrimitives.WriteUInt32LittleEndian(span, value);
            _buffer.Advance(4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteInt64(long value)
        {
            var span = _buffer.GetSpan(8);
            BinaryPrimitives.WriteInt64LittleEndian(span, value);
            _buffer.Advance(8);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUInt64(ulong value)
        {
            var span = _buffer.GetSpan(8);
            BinaryPrimitives.WriteUInt64LittleEndian(span, value);
            _buffer.Advance(8);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteSingle(float value) => WriteInt32(BitConverter.SingleToInt32Bits(value));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDouble(double value) => WriteInt64(BitConverter.DoubleToInt64Bits(value));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDecimal(decimal value)
        {
            Span<int> bits = stackalloc int[4];
            decimal.GetBits(value, bits);
            WriteInt32(bits[0]);
            WriteInt32(bits[1]);
            WriteInt32(bits[2]);
            WriteInt32(bits[3]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteGuid(Guid value)
        {
            Span<byte> bytes = stackalloc byte[16];
            value.TryWriteBytes(bytes);
            WriteRawBytes(bytes);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDateTime(DateTime value) => WriteInt64(value.ToBinary());
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteTimeSpan(TimeSpan value) => WriteInt64(value.Ticks);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDateTimeOffset(DateTimeOffset value)
        {
            WriteInt64(value.Ticks);
            WriteInt64(value.Offset.Ticks);
        }

        public void WriteString(string value)
        {
            if (value == null)
            {
                WriteInt32(-1);
                return;
            }

            // Write directly into the writer's span. This avoids allocating a
            // temporary byte[] for every string field.
            var byteCount = Encoding.UTF8.GetByteCount(value);
            WriteInt32(byteCount);
            if (byteCount == 0)
                return;

            var destination = _buffer.GetSpan(byteCount);
            var written = Encoding.UTF8.GetBytes(value.AsSpan(), destination);
            _buffer.Advance(written);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteLength(int length) => WriteInt32(length);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteRawBytes(ReadOnlySpan<byte> bytes)
        {
            if (bytes.Length == 0)
                return;

            bytes.CopyTo(_buffer.GetSpan(bytes.Length));
            _buffer.Advance(bytes.Length);
        }

        /// <summary>
        /// Writes a blittable primitive array in one contiguous copy.
        /// The legacy serializer's array reader is reused for the memory copy;
        /// the wire representation remains little-endian on every platform.
        /// </summary>
        public void WriteUnmanagedArray<T>(T[] values) where T : unmanaged
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            if (values.Length == 0)
                return;

            var elementSize = Unsafe.SizeOf<T>();
            var bytes = global::Monsajem_Incs.Serialization.Serialization
                .ReadBytesOfArray_T<T>((values, elementSize));

            if (!BitConverter.IsLittleEndian && elementSize > 1)
            {
                for (var offset = 0; offset < bytes.Length; offset += elementSize)
                    Array.Reverse(bytes, offset, elementSize);
            }

            WriteRawBytes(bytes);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteNullReference() => WriteByte(0);

        /// <summary>
        /// Writes a known-type reference token. Returns true only for the first
        /// occurrence, in which case the caller must write the object's body.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool BeginReference(object value)
        {
            if (value == null)
            {
                WriteByte(0);
                return false;
            }

            var references = _references;
            if (references != null && references.TryGetValue(value, out var existingId))
            {
                WriteByte(2);
                WriteInt32(existingId);
                return false;
            }

            references ??= _references = new Dictionary<object, int>(ObjectReferenceComparer.Instance);
            var id = _nextReferenceId++;
            references.Add(value, id);
            WriteByte(1);
            WriteInt32(id);
            return true;
        }

        /// <summary>
        /// Writes a runtime-polymorphic reference token.
        /// Marker 3 identifies a new object whose runtime type name follows.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool BeginDynamicReference(object value)
        {
            if (value == null)
            {
                WriteByte(0);
                return false;
            }

            var references = _references;
            if (references != null && references.TryGetValue(value, out var existingId))
            {
                WriteByte(2);
                WriteInt32(existingId);
                return false;
            }

            references ??= _references = new Dictionary<object, int>(ObjectReferenceComparer.Instance);
            var id = _nextReferenceId++;
            references.Add(value, id);
            WriteByte(3);
            WriteInt32(id);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDynamicValueHeader() => WriteByte(4);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte[] ToArray() => _buffer.WrittenSpan.ToArray();

        private sealed class ObjectReferenceComparer : IEqualityComparer<object>
        {
            public static readonly ObjectReferenceComparer Instance = new ObjectReferenceComparer();

            public new bool Equals(object left, object right) => ReferenceEquals(left, right);

            public int GetHashCode(object value) => RuntimeHelpers.GetHashCode(value);
        }
    }

    public readonly struct RuntimeReferenceToken
    {
        public RuntimeReferenceToken(byte kind, int id)
        {
            Kind = kind;
            Id = id;
        }

        public byte Kind { get; }
        public int Id { get; }
    }

    public sealed class RuntimeReader
    {
        private const int MaxCollectionLength = 100_000_000;
        private readonly byte[] _data;
        // Value-only payloads do not need an object-reference table.
        private Dictionary<int, object> _references;

        public RuntimeReader(byte[] data, int offset = 0)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            if ((uint)offset > (uint)data.Length)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Position = offset;
        }

        public int Position { get; private set; }
        public int Remaining => _data.Length - Position;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ReadOnlySpan<byte> Take(int length)
        {
            if (length < 0 || length > Remaining)
                throw new InvalidDataException("Serialized input ended unexpectedly.");

            var result = new ReadOnlySpan<byte>(_data, Position, length);
            Position += length;
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal T ReadRawStruct<T>() where T : struct
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                throw new InvalidOperationException(
                    "Raw struct deserialization cannot contain managed references.");

            var bytes = Take(Unsafe.SizeOf<T>());
            return Unsafe.ReadUnaligned<T>(ref Unsafe.AsRef(in bytes[0]));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte ReadByte() => Take(1)[0];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ReadBoolean()
        {
            var value = ReadByte();
            if (value > 1)
                throw new InvalidDataException("Invalid Boolean value.");
            return value != 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public short ReadInt16() => BinaryPrimitives.ReadInt16LittleEndian(Take(2));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ReadUInt16() => BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReadInt32() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint ReadUInt32() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public long ReadInt64() => BinaryPrimitives.ReadInt64LittleEndian(Take(8));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong ReadUInt64() => BinaryPrimitives.ReadUInt64LittleEndian(Take(8));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float ReadSingle() => BitConverter.Int32BitsToSingle(ReadInt32());
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double ReadDouble() => BitConverter.Int64BitsToDouble(ReadInt64());

        public decimal ReadDecimal()
        {
            var lo = ReadInt32();
            var mid = ReadInt32();
            var hi = ReadInt32();
            var flags = ReadInt32();

            // Decimal reserves all flag bits except the sign bit and the
            // scale byte. Reject malformed values instead of silently masking
            // invalid serialized flags.
            if ((flags & 0x7F00FFFF) != 0)
                throw new InvalidDataException("Invalid Decimal flags.");

            var negative = (flags & int.MinValue) != 0;
            var scale = (byte)((flags >> 16) & 0xFF);
            if (scale > 28)
                throw new InvalidDataException("Invalid Decimal scale.");

            return new decimal(lo, mid, hi, negative, scale);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Guid ReadGuid() => new Guid(Take(16));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DateTime ReadDateTime() => DateTime.FromBinary(ReadInt64());
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TimeSpan ReadTimeSpan() => TimeSpan.FromTicks(ReadInt64());

        public DateTimeOffset ReadDateTimeOffset()
        {
            var ticks = ReadInt64();
            var offsetTicks = ReadInt64();
            return new DateTimeOffset(ticks, TimeSpan.FromTicks(offsetTicks));
        }

        public string ReadString()
        {
            var length = ReadInt32();
            if (length == -1)
                return null;
            if (length < 0 || length > MaxCollectionLength || length > Remaining)
                throw new InvalidDataException("Invalid UTF-8 string length.");

            return Encoding.UTF8.GetString(Take(length));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReadLength()
        {
            var length = ReadInt32();
            if (length < 0 || length > MaxCollectionLength)
                throw new InvalidDataException("Invalid collection length.");
            return length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte[] ReadRawBytes(int length) => Take(length).ToArray();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReadRawBytes(Span<byte> destination) => Take(destination.Length).CopyTo(destination);

        /// <summary>
        /// Reads a blittable primitive array with one bounds-checked bulk copy.
        /// Values are restored from the serializer's little-endian wire format.
        /// </summary>
        public void ReadUnmanagedArray<T>(T[] destination) where T : unmanaged
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));

            var elementSize = Unsafe.SizeOf<T>();
            var bytes = MemoryMarshal.AsBytes(destination.AsSpan());
            ReadRawBytes(bytes);

            if (!BitConverter.IsLittleEndian && elementSize > 1)
                ReverseElements(bytes, elementSize);
        }

        private static void ReverseElements(Span<byte> bytes, int elementSize)
        {
            for (var offset = 0; offset < bytes.Length; offset += elementSize)
            {
                var left = offset;
                var right = offset + elementSize - 1;
                while (left < right)
                {
                    var temporary = bytes[left];
                    bytes[left++] = bytes[right];
                    bytes[right--] = temporary;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public RuntimeReferenceToken ReadReferenceToken()
        {
            var kind = ReadByte();
            switch (kind)
            {
                case 0:
                case 4:
                    return new RuntimeReferenceToken(kind, -1);
                case 1:
                case 2:
                case 3:
                    return new RuntimeReferenceToken(kind, ReadInt32());
                default:
                    throw new InvalidDataException("Unknown object-reference marker.");
            }
        }

        public void RegisterReference(int id, object value)
        {
            if (id < 0 || value == null)
                throw new InvalidDataException("Invalid object-reference registration.");

            var references = _references ??= new Dictionary<int, object>();
            if (references.ContainsKey(id))
                throw new InvalidDataException("Duplicate object-reference identifier.");

            references.Add(id, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T GetReference<T>(int id) where T : class
        {
            var references = _references;
            if (references == null || !references.TryGetValue(id, out var value))
                throw new InvalidDataException("Reference points to an unknown object.");

            if (value is T typedValue)
                return typedValue;

            throw new InvalidDataException("Referenced object is not assignable to the declared field type.");
        }

        public object GetReference(int id) => GetReference<object>(id);

        public void EnsureFullyConsumed()
        {
            if (Remaining != 0)
                throw new InvalidDataException("Serialized payload contains trailing bytes.");
        }
    }
}
