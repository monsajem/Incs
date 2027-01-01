//using System;
//using System.IO;
//using System.Runtime.CompilerServices;
//using Monsajem_Incs.Serialization.Runtime;

//namespace Monsajem_Incs.Serialization.RuntimeGenerated;

//public static class RuntimeSerializer_e065f989a9ed484cbe29a7b626d63e48<T>
//{
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static void Core_SR(RuntimeWriter writer, T value, Action<Type> trustToType)
//    {
//    }

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static void Core_DR(RuntimeReader reader, ref T value, Action<Type> trustToType)
//    {
//    }

//    public static void Serialize(RuntimeWriter writer, T value, Action<Type> trustToType)
//    {
//        Write_0(writer, value, trustToType);
//    }

//    public static T Deserialize(byte[] data, int offset, Action<Type> trustToType, out int position)
//    {
//        RuntimeReader runtimeReader = new RuntimeReader(data, offset);
//        T result = Read_0(runtimeReader, trustToType);
//        position = runtimeReader.Position;
//        return result;
//    }

//    public static void SerializeObject(RuntimeWriter writer, T value, Action<Type> trustToType)
//    {
//        Serialize(writer, value, trustToType);
//    }

//    public static RuntimeDeserializeResult DeserializeObject(byte[] data, int offset, Action<Type> trustToType)
//    {
//        int position;
//        return new RuntimeDeserializeResult(Deserialize(data, offset, trustToType, out position), position);
//    }

//    public static void WriteBody(RuntimeWriter writer, T instance, Action<Type> trustToType)
//    {
//        WriteBody_0(writer, instance, trustToType);
//    }

//    public static T ReadNew(RuntimeReader reader, int referenceId, Action<Type> trustToType)
//    {
//        return ReadNew_0(reader, referenceId, trustToType);
//    }

//    public static T ReadValue(RuntimeReader reader, Action<Type> trustToType)
//    {
//        return ReadValue_0(reader, trustToType);
//    }

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    private static void Write_0(RuntimeWriter writer, T value, Action<Type> trustToType)
//    {
//        if (value == null)
//        {
//            writer.WriteNullReference();
//        }
//        else if (value.GetType() != typeof(object))
//        {
//            RuntimeSerializationRuntime.WriteDynamic(writer, value, typeof(object), trustToType);
//        }
//        else if (writer.BeginReference(value))
//        {
//            Core_SR(writer, value, trustToType);
//        }
//    }

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    private static T Read_0(RuntimeReader reader, Action<Type> trustToType)
//    {
//        RuntimeReferenceToken token = reader.ReadReferenceToken();
//        switch (token.Kind)
//        {
//            case 0:
//                return null;
//            case 1:
//                return ReadNewTyped_0(reader, token.Id, trustToType);
//            case 2:
//                return reader.GetReference<object>(token.Id);
//            case 3:
//            case 4:
//                return RuntimeSerializationRuntime.ReadDynamicAfterToken(reader, token, typeof(object), trustToType);
//            default:
//                throw new InvalidDataException("Invalid object marker.");
//        }
//    }

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    private static void WriteBody_0(RuntimeWriter writer, T value, Action<Type> trustToType)
//    {
//        Core_SR(writer, value, trustToType);
//    }

//    private static T ReadNewTyped_0(RuntimeReader reader, int referenceId, Action<Type> trustToType)
//    {
//        T value = RuntimeObjectFactory.Create<T>();
//        reader.RegisterReference(referenceId, value);
//        Core_DR(reader, ref value, trustToType);
//        return value;
//    }

//    private static T ReadNew_0(RuntimeReader reader, int referenceId, Action<Type> trustToType)
//    {
//        return ReadNewTyped_0(reader, referenceId, trustToType);
//    }

//    private static T ReadValueTyped_0(RuntimeReader reader, Action<Type> trustToType)
//    {
//        return Read_0(reader, trustToType);
//    }

//    private static T ReadValue_0(RuntimeReader reader, Action<Type> trustToType)
//    {
//        return ReadValueTyped_0(reader, trustToType);
//    }
//}
