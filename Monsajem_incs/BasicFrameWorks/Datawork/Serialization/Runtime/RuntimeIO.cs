using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Monsajem_Incs.Serialization.Runtime
{
    public sealed class RuntimeWriter
    {
        private const int InitialCapacity = 64;

        [ThreadStatic]
        private static RuntimeWriter _threadWriter;

        private byte[] _buffer;
        private int _written;
        private Dictionary<object, int> _references;
        private int _nextReferenceId;
        private bool _isPooled;
        private bool _isLeased;

        public RuntimeWriter() : this(InitialCapacity)
        {
        }

        /// <summary>
        /// Creates a writer with a preallocated buffer.
        /// </summary>
        public RuntimeWriter(int initialCapacity)
        {
            if (initialCapacity < 1)
                throw new ArgumentOutOfRangeException(nameof(initialCapacity));

            _buffer = new byte[initialCapacity];
        }

        public int WrittenCount => _written;

        public int Capacity => _buffer.Length;

        /// <summary>
        /// Read-only view of the written bytes. It remains valid only until the
        /// writer is reset, written to, or its buffer grows.
        /// </summary>
        public ReadOnlySpan<byte> WrittenSpan => _buffer.AsSpan(0, _written);

        /// <summary>
        /// Read-only memory view of the written bytes. It remains valid only
        /// until the writer is reset, written to, or its buffer grows.
        /// </summary>
        public ReadOnlyMemory<byte> WrittenMemory => _buffer.AsMemory(0, _written);

        /// <summary>
        /// Resets the written payload and reference scope while retaining the
        /// current buffer and reference-table capacities. Written bytes are not cleared.
        /// </summary>
        /// <summary>
        /// Resets only the output position. A subsequent call to
        /// RuntimeSerializer.Serialize(writer, value) starts a fresh reference
        /// scope itself. Use Reset() when reusing the low-level writer APIs.
        /// </summary>
        public void ResetBuffer()
        {
            _written = 0;
        }

        public void Reset()
        {
            ResetBuffer();
            ResetReferences();
        }

        /// <summary>
        /// Acquires one writer per thread for one-shot Serialize calls.
        /// A reentrant call receives a temporary writer rather than corrupting
        /// the writer currently used by the outer serialization operation.
        /// </summary>
        internal static RuntimeWriter Rent()
        {
            var writer = _threadWriter;
            if (writer == null)
            {
                writer = new RuntimeWriter
                {
                    _isPooled = true,
                    _isLeased = true
                };
                _threadWriter = writer;
                return writer;
            }

            if (writer._isLeased)
                return new RuntimeWriter();

            writer._isLeased = true;
            return writer;
        }

        /// <summary>
        /// Returns a one-shot writer to its thread-local cache. Written bytes
        /// can be cleared before reuse; buffer and reference-table capacities are retained.
        /// </summary>
        internal void Return(
            bool clearWrittenBytes = true,
            bool clearEntireBuffer = false)
        {
            if (_isPooled && !_isLeased)
                return;

            ResetReferences();
            if (clearEntireBuffer)
                Array.Clear(_buffer, 0, _buffer.Length);
            else if (clearWrittenBytes && _written > 0)
                Array.Clear(_buffer, 0, _written);
            _written = 0;

            if (_isPooled)
                _isLeased = false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Span<byte> GetSpan(int sizeHint)
        {
            if (sizeHint < 0)
                throw new ArgumentOutOfRangeException(nameof(sizeHint));

            if (sizeHint == 0)
                sizeHint = 1;

            if (_buffer.Length - _written < sizeHint)
                EnsureCapacity(sizeHint);

            return _buffer.AsSpan(_written);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Advance(int count)
        {
            if ((uint)count > (uint)(_buffer.Length - _written))
                throw new ArgumentOutOfRangeException(nameof(count));

            _written += count;
        }

        private void EnsureCapacity(int sizeHint)
        {
            var required = (long)_written + sizeHint;
            if (required > int.MaxValue)
                throw new InvalidOperationException("Serialized payload is too large.");

            var doubled = _buffer.Length <= int.MaxValue / 2
                ? _buffer.Length * 2
                : int.MaxValue;
            var newSize = (int)Math.Max(required, doubled);
            Array.Resize(ref _buffer, newSize);
        }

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
            var span = GetSpan(1);
            span[0] = value;
            Advance(1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteBoolean(bool value) => WriteByte(value ? (byte)1 : (byte)0);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteInt16(short value)
        {
            var span = GetSpan(2);
            BinaryPrimitives.WriteInt16LittleEndian(span, value);
            Advance(2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUInt16(ushort value)
        {
            var span = GetSpan(2);
            BinaryPrimitives.WriteUInt16LittleEndian(span, value);
            Advance(2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteInt32(int value)
        {
            var span = GetSpan(4);
            BinaryPrimitives.WriteInt32LittleEndian(span, value);
            Advance(4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUInt32(uint value)
        {
            var span = GetSpan(4);
            BinaryPrimitives.WriteUInt32LittleEndian(span, value);
            Advance(4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteInt64(long value)
        {
            var span = GetSpan(8);
            BinaryPrimitives.WriteInt64LittleEndian(span, value);
            Advance(8);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUInt64(ulong value)
        {
            var span = GetSpan(8);
            BinaryPrimitives.WriteUInt64LittleEndian(span, value);
            Advance(8);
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
            var span = GetSpan(16);
            BinaryPrimitives.WriteInt32LittleEndian(span, bits[0]);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(4), bits[1]);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(8), bits[2]);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(12), bits[3]);
            Advance(16);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteGuid(Guid value)
        {
            var span = GetSpan(16);
            value.TryWriteBytes(span);
            Advance(16);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDateTime(DateTime value) => WriteInt64(value.ToBinary());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteTimeSpan(TimeSpan value) => WriteInt64(value.Ticks);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDateTimeOffset(DateTimeOffset value)
        {
            var span = GetSpan(16);
            BinaryPrimitives.WriteInt64LittleEndian(span, value.Ticks);
            BinaryPrimitives.WriteInt64LittleEndian(span.Slice(8), value.Offset.Ticks);
            Advance(16);
        }

        public void WriteString(string value)
        {
            if (value == null)
            {
                WriteInt32(-1);
                return;
            }

            var byteCount = Encoding.UTF8.GetByteCount(value);
            WriteInt32(byteCount);
            if (byteCount == 0)
                return;

            var destination = GetSpan(byteCount);
            var written = Encoding.UTF8.GetBytes(value.AsSpan(), destination);
            Advance(written);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteLength(int length) => WriteInt32(length);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteRawBytes(ReadOnlySpan<byte> bytes)
        {
            if (bytes.Length == 0)
                return;

            bytes.CopyTo(GetSpan(bytes.Length));
            Advance(bytes.Length);
        }

        // Called only after the runtime serializer has verified that T contains
        // no managed references. This writes the value directly into the
        // destination buffer without creating a temporary Span or copying it.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void WriteRawStructMemory<T>(T value)
        {
            var size = Unsafe.SizeOf<T>();
            if (_buffer.Length - _written < size)
                EnsureCapacity(size);

            Unsafe.WriteUnaligned(ref _buffer[_written], value);
            _written += size;
        }

        /// <summary>
        /// Copies unmanaged arrays directly from their source span into the
        /// writer. Little-endian systems need no intermediate byte array.
        /// </summary>
        public void WriteUnmanagedArray<T>(T[] values) where T : unmanaged
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            WriteUnmanagedSpan(values.AsSpan());
        }

        /// <summary>
        /// Writes a List of unmanaged elements as one contiguous payload.
        /// The list must not be modified while this method is executing.
        /// </summary>
        public void WriteUnmanagedList<T>(List<T> values) where T : unmanaged
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            WriteUnmanagedSpan(CollectionsMarshal.AsSpan(values));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void WriteUnmanagedSpan<T>(ReadOnlySpan<T> values) where T : unmanaged
        {
            if (values.IsEmpty)
                return;

            var elementSize = Unsafe.SizeOf<T>();
            var bytes = MemoryMarshal.AsBytes(values);

            if (BitConverter.IsLittleEndian || elementSize == 1)
            {
                WriteRawBytes(bytes);
                return;
            }

            var destination = GetSpan(bytes.Length);
            for (var offset = 0; offset < bytes.Length; offset += elementSize)
            {
                var elementEnd = offset + elementSize - 1;
                for (var index = 0; index < elementSize; index++)
                    destination[offset + index] = bytes[elementEnd - index];
            }

            Advance(bytes.Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteNullReference() => WriteByte(0);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void WriteReferenceToken(byte marker, int id)
        {
            var span = GetSpan(5);
            span[0] = marker;
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(1), id);
            Advance(5);
        }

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

            var references = _references ??=
                new Dictionary<object, int>(ObjectReferenceComparer.Instance);
            ref var referenceId = ref CollectionsMarshal.GetValueRefOrAddDefault(
                references, value, out var exists);

            if (exists)
            {
                WriteReferenceToken(2, referenceId);
                return false;
            }

            var id = _nextReferenceId++;
            referenceId = id;
            WriteReferenceToken(1, id);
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

            var references = _references ??=
                new Dictionary<object, int>(ObjectReferenceComparer.Instance);
            ref var referenceId = ref CollectionsMarshal.GetValueRefOrAddDefault(
                references, value, out var exists);

            if (exists)
            {
                WriteReferenceToken(2, referenceId);
                return false;
            }

            var id = _nextReferenceId++;
            referenceId = id;
            WriteReferenceToken(3, id);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteDynamicValueHeader() => WriteByte(4);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte[] ToArray()
        {
            var result = new byte[_written];
            if (_written > 0)
                Buffer.BlockCopy(_buffer, 0, result, 0, _written);
            return result;
        }

        private sealed class ObjectReferenceComparer : IEqualityComparer<object>
        {
            public static readonly ObjectReferenceComparer Instance = new ObjectReferenceComparer();

            public new bool Equals(object left, object right) => ReferenceEquals(left, right);

            public int GetHashCode(object value) => RuntimeHelpers.GetHashCode(value);
        }
    }

    /// <summary>
    /// A disposable lease over the exact memory written by RuntimeSerializer.
    /// The payload is not copied when the lease is created.
    /// </summary>
    /// <remarks>
    /// Memory and Span are valid only until Dispose. After disposal a pooled
    /// writer may be reused and overwrite the same storage.
    /// </remarks>
    public sealed class RuntimeSerializedBuffer : IDisposable
    {
        private RuntimeWriter _writer;
        private byte[] _ownedArray;
        private readonly int _length;
        private readonly bool _clearOnDispose;

        internal RuntimeSerializedBuffer(RuntimeWriter writer, bool clearOnDispose)
        {
            _writer = writer ?? throw new ArgumentNullException(nameof(writer));
            _length = writer.WrittenCount;
            _clearOnDispose = clearOnDispose;
        }

        internal RuntimeSerializedBuffer(byte[] ownedArray, bool clearOnDispose)
        {
            _ownedArray = ownedArray ?? throw new ArgumentNullException(nameof(ownedArray));
            _length = ownedArray.Length;
            _clearOnDispose = clearOnDispose;
        }

        public int Length
        {
            get
            {
                ThrowIfDisposed();
                return _length;
            }
        }

        public ReadOnlyMemory<byte> Memory
        {
            get
            {
                var writer = _writer;
                if (writer != null)
                    return writer.WrittenMemory;

                var buffer = _ownedArray;
                if (buffer != null)
                    return buffer.AsMemory(0, _length);

                throw new ObjectDisposedException(nameof(RuntimeSerializedBuffer));
            }
        }

        public ReadOnlySpan<byte> Span
        {
            get
            {
                var writer = _writer;
                if (writer != null)
                    return writer.WrittenSpan;

                var buffer = _ownedArray;
                if (buffer != null)
                    return buffer.AsSpan(0, _length);

                throw new ObjectDisposedException(nameof(RuntimeSerializedBuffer));
            }
        }

        public void Dispose()
        {
            var writer = Interlocked.Exchange(ref _writer, null);
            if (writer != null)
            {
                writer.Return(clearWrittenBytes: false, clearEntireBuffer: _clearOnDispose);
                return;
            }

            var buffer = Interlocked.Exchange(ref _ownedArray, null);
            if (_clearOnDispose && buffer != null)
                Array.Clear(buffer, 0, buffer.Length);
        }

        private void ThrowIfDisposed()
        {
            if (_writer == null && _ownedArray == null)
                throw new ObjectDisposedException(nameof(RuntimeSerializedBuffer));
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
        [ThreadStatic]
        private static RuntimeReader _threadReader;

        private byte[] _data;
        // Value-only payloads do not need an object-reference table.
        private Dictionary<int, object> _references;
        private bool _isPooled;
        private bool _isLeased;

        public RuntimeReader(byte[] data, int offset = 0)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            if ((uint)offset > (uint)data.Length)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Position = offset;
        }

        /// <summary>
        /// Reuses one reader per thread for generated root deserialization.
        /// Reentrant deserialization receives a temporary reader.
        /// </summary>
        public static RuntimeReader Rent(byte[] data, int offset = 0)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if ((uint)offset > (uint)data.Length)
                throw new ArgumentOutOfRangeException(nameof(offset));

            var reader = _threadReader;
            if (reader == null)
            {
                reader = new RuntimeReader(data, offset)
                {
                    _isPooled = true,
                    _isLeased = true
                };
                _threadReader = reader;
                return reader;
            }

            if (reader._isLeased)
                return new RuntimeReader(data, offset);

            reader._data = data;
            reader.Position = offset;
            reader._isLeased = true;
            return reader;
        }

        /// <summary>
        /// Releases the thread-local reader and drops the reference to the input
        /// buffer so a completed operation cannot keep a large payload alive.
        /// </summary>
        public void Return()
        {
            if (!_isPooled || !_isLeased)
                return;

            if (_references != null)
            {
                if (_references.EnsureCapacity(0) > 256)
                    _references = null;
                else
                    _references.Clear();
            }

            _data = Array.Empty<byte>();
            Position = 0;
            _isLeased = false;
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
            var bytes = Take(16);
            var lo = BinaryPrimitives.ReadInt32LittleEndian(bytes);
            var mid = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(4));
            var hi = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(8));
            var flags = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(12));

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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DateTimeOffset ReadDateTimeOffset()
        {
            var bytes = Take(16);
            var ticks = BinaryPrimitives.ReadInt64LittleEndian(bytes);
            var offsetTicks = BinaryPrimitives.ReadInt64LittleEndian(bytes.Slice(8));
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

        /// <summary>
        /// Fills a pre-sized unmanaged list directly from the input buffer.
        /// The list's Count is set before exposing its backing storage as a span,
        /// avoiding one scalar read and List.Add call per element.
        /// </summary>
        public void ReadUnmanagedList<T>(List<T> destination, int count) where T : unmanaged
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));
            if ((uint)count > (uint)MaxCollectionLength)
                throw new InvalidDataException("Invalid collection length.");

            CollectionsMarshal.SetCount(destination, count);
            var elementSize = Unsafe.SizeOf<T>();
            var bytes = MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(destination));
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
            if (!references.TryAdd(id, value))
                throw new InvalidDataException("Duplicate object-reference identifier.");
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
