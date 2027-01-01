using System;
using System.Linq;
using System.Reflection;
using static System.Runtime.Serialization.FormatterServices;

namespace Monsajem_Incs.Serialization
{
    public partial class Serialization
    {
        private partial class SerializeInfo<t> : SerializeInfo
        {
            public override void Make()
            {
                var Type = typeof(t);

                var IsSerializable = Type.GetInterfaces().Where(
                    (c) =>
                    {
                        if (c.IsGenericType)
                            if (c.GetGenericTypeDefinition() == ISerializableType)
                                return true;
                        return false;
                    }).FirstOrDefault();
                if (IsSerializable != null)
                {
                    _ = InsertSerializer(() =>
                    {
                        var sr = MakeSerializer_Serializable();
                        return (sr.Serializer, sr.Deserializer,"","");
                    });
                }
                else if (Type == typeof(Delegate))
                {
                    _ = InsertSerializer(
                    (Data, obj) =>
                    {
                        var DType = obj.GetType();
                        var Serializer = GetSerialize(DType);
                        _ = Serializere.VisitedInfoSerialize<object>(Data, DType, () => (Serializer.NameAsByte, null));
                        Serializer.Serializer(Data, obj);
                    },
                    (Data) =>
                    {
                        var Info = Serializere.VisitedInfoDeserialize(Data, () => Serializere.Read(Data));

                        return GetSerialize(Info).Deserializer(Data);
                    },"","");
                }
                else if (Type.GetInterfaces().Where((c) => c == typeof(Collection.Array.Base.IArray)).FirstOrDefault() != null)
                {

                    _ = InsertSerializer(() =>
                    {
                        var sr = MakeSerializer_Monsajem_Array();
                        return (sr.Serializer, sr.Deserializer,"","");
                    });
                }
                else if (Type.IsInterface)
                {
                    _ = InsertSerializer(() =>
                    {
                        var Sr = SerializeInfo<object>.GetSerialize();
                        return (Sr.Serializer, Sr.Deserializer,"","");
                    });
                }
                else if (Type.IsArray)
                {
                    var size = SerializeInfo.GetSerialize(Type.GetElementType()).ConstantSize;
                    _ = size != -1
                        ? InsertSerializer(() =>
                        {
                            var sr = MakeSerializer_Array_Struct(size);
                            return (sr.Serializer, sr.Deserializer,"","");
                        })
                        : InsertSerializer(() =>
                        {
                            var sr = MakeSerializer_Array_Class();
                            return (sr.Serializer, sr.Deserializer,"","");
                        });
                }
                else if (Type == typeof(System.Array))
                {
                    _ = InsertSerializer(() =>
                    {
                        var Sr = SerializeInfo<object>.GetSerialize();
                        return (Sr.Serializer, Sr.Deserializer,"","");
                    });
                }
                else if (Type == typeof(System.Array))
                {
                    _ = InsertSerializer(() =>
                    {
                        var sr = MakeSerializer_Array_Class();
                        return ((Data, obj) =>
                        {
                            var ar = (System.Array)obj;
                        }, (Data) =>
                        {
                            return null;
                        },"",""
                        );
                    });
                }
                else if (Type.BaseType == typeof(MulticastDelegate))
                {
                    _ = InsertSerializer(() =>
                    {
                        var sr = MakeSerializer_Delegate();
                        return (sr.Serializer, sr.Deserializer,"","");
                    });
                }
                else if (Nullable.GetUnderlyingType(Type) != null)
                {
                    _ = InsertSerializer(() =>
                    {
                        var sr = MakeSerializer_Nullable();
                        return (sr.Serializer, sr.Deserializer,"","");
                    });
                }
                else if(Type.IsEnum)
                {
                   var NumberType = Enum.GetUnderlyingType(Type);
                    _ = InsertSerializer(() =>
                    {
                        var sr = GetSerialize(NumberType);
                        return (sr.Serializer, sr.Deserializer,"","");
                    });
                }
                else if (Type.IsValueType)
                {
                    _ = ConstantSize == -1
                        ? InsertSerializer(() =>
                        {
                            var sr = MakeSerializer_ValueType();
                            return (sr.Serializer, sr.Deserializer,"","");
                        })
                        : InsertSerializer(() => (Default_Serializer, Default_Deserializer,"",""));
                }
                else
                {
                    _ = InsertSerializer(() =>
                    {
                        var sr = MakeSerializer_Else();
                        return (sr.Serializer, sr.Deserializer,"","");
                    });
                }
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Serializable()
            {
                var Type = typeof(t);
                var InterfaceType = Type.GetInterfaces().
                    Where((c) => c.IsGenericType).
                    Where((c) => c.GetGenericTypeDefinition() == ISerializableType).
                    FirstOrDefault();

                var InnerType = InterfaceType.GenericTypeArguments[0];
                var innerSerializer = GetSerialize(InnerType);
                var Getter = InterfaceType.GetMethod("GetData");
                var Setter = InterfaceType.GetMethod("SetData");
                void Serializer(SerializeData Data, object obj)
                {
                    if (obj == null)
                    {
                        Data.Data.WriteByte(0);
                        return;
                    }

                    Data.Data.WriteByte(1);
                    Serializere.VisitedSerialize(Data, Getter.Invoke(obj, null), innerSerializer);
                }

                object Deserializer(DeserializeData Data)
                {
                    var ThisFrom = Data.From;
                    if (Data.Data[Data.From] == 0)
                    {
                        Data.From += 1;
                        return null;
                    }
                    Data.From += 1;

                    object Result = GetUninitializedObject(Type);
                    Serializere.VisitedDeserialize(Data, (c) => Setter.Invoke(Result, new object[] { c }), innerSerializer);
                    return Result;
                }

                return (Serializer, Deserializer);
            }

            private (Func<SerializeData, System.Array, int[]> Write,
                     Func<DeserializeData, (int[] Ends, System.Array ar)> Read)
                ArrayGetCreator()
            {
                var Type = typeof(t);
                Func<SerializeData, System.Array, int[]> Write;
                Func<DeserializeData, (int[] Ends, System.Array ar)> Read;

                var Creator = DynamicAssembly.TypeController.CreateArray(Type);
                var Rank = Type.GetArrayRank();
                Write = (Data, ar) =>
                {
                    var Ends = new int[Rank];
                    for (int i = 0; i < Rank; i++)
                    {
                        Ends[i] = ar.GetUpperBound(i) + 1;
                        Data.Data.Write(BitConverter.GetBytes(Ends[i]), 0, 4);
                    }
                    return Ends;
                };
                Read = (Data) =>
                {
                    var Ends = new int[Rank];
                    for (int i = 0; i < Rank; i++)
                    {
                        Ends[i] = BitConverter.ToInt32(Data.Data, Data.From);
                        Data.From += 4;
                    }
                    var ArrayLen = Ends[0];
                    for (int i = 1; i < Rank; i++)
                        ArrayLen *= Ends[i];
                    return ArrayLen > Data.Data.Length - Data.From
                        ? throw new ArgumentException("Array length is more than bytes length!")
                        : ((int[] Ends, Array ar))(Ends, (System.Array)Creator(Ends));
                };

                return (Write, Read);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Array_Class()
            {
                var Type = typeof(t);
                var SR = ArrayMakeSerializer_Object(Type);
                var Creator = ArrayGetCreator();
                void Serializer(SerializeData Data, object obj)
                {
                    var ar = (System.Array)obj;
                    SR.Serializer(Data, (ar, Creator.Write(Data, ar)));
                }
                object Deserializer(DeserializeData Data)
                {
                    var info = Creator.Read(Data);
                    SR.Deserializer(Data, (info.ar, info.Ends));
                    return info.ar;
                }
                return (Serializer, Deserializer);
            }

            public override void ArraySerializer(SerializeData Data, Array ar)
            {
                var T_Ar = System.Runtime.CompilerServices.Unsafe.As<Array, t[]>(ref ar);
                var S_Ar = System.Runtime.InteropServices.MemoryMarshal.CreateSpan(ref T_Ar[0], ar.Length);
                for (int i = 0; i < S_Ar.Length; i++)
                    Serializere.VisitedSerialize(Data, S_Ar[i], this);
            }

            public override void ArrayDeserializer(DeserializeData Data, Array ar)
            {
                var T_Ar = System.Runtime.CompilerServices.Unsafe.As<Array, t[]>(ref ar);
                var S_Ar = System.Runtime.InteropServices.MemoryMarshal.CreateSpan(ref T_Ar[0], ar.Length);
                for (int i = 0; i < S_Ar.Length; i++)
                {
                    var StandAlonePos = i;
                    Serializere.VisitedDeserialize(Data, (c) => T_Ar[StandAlonePos] = (t)c, this);
                }
            }

            private (Action<SerializeData, (System.Array ar, int[] Ends)> Serializer,
                     Action<DeserializeData, (System.Array ar, int[] Ends)> Deserializer)
                ArrayMakeSerializer_Object(Type Type)
            {
                var Setter = DynamicAssembly.TypeController.SetArray(Type);
                var Getter = DynamicAssembly.TypeController.GetArray(Type);
                var ElementType = Type.GetElementType();
                var ItemsSerializer = GetSerialize(Type.GetElementType());

                void Serializer(SerializeData Data, (Array ar, int[] Ends) obj)
                {
                    //ItemsSerializer.ArraySerializer(Data, obj.ar);
                    //return;

                    var ar = obj.ar;
                    var Ends = obj.Ends;
                    var Rank = Ends.Length;
                    var Currents = new int[Rank];
                    while (Currents[Currents.Length - 1] < Ends[Ends.Length - 1])
                    {
                        for (Currents[0] = 0; Currents[0] < Ends[0]; Currents[0]++)
                        {
                            Serializere.VisitedSerialize(Data, Getter(ar, Currents), ItemsSerializer);
                        }
                        for (int i = 1; i < Rank; i++)
                        {
                            if (Currents[i] < Ends[i])
                            {
                                Currents[i]++;
                                Currents[i - 1] = 0;
                            }
                        }
                    }
                }
                void Deserializer(DeserializeData Data, (Array ar, int[] Ends) obj)
                {
                    //ItemsSerializer.ArrayDeserializer(Data, obj.ar);
                    //return;

                    var ar = obj.ar;
                    var Ends = obj.Ends;
                    var Rank = Ends.Length;
                    var Currents = new int[Rank];

                    while (Currents[Currents.Length - 1] < Ends[Ends.Length - 1])
                    {
                        for (Currents[0] = 0; Currents[0] < Ends[0]; Currents[0]++)
                        {
                            var StandAloneCurrent = new int[Rank];
                            for (int i = 0; i < Rank; i++)
                                StandAloneCurrent[i] = Currents[i];
                            Serializere.VisitedDeserialize(Data, (c) => Setter(ar, c, StandAloneCurrent), ItemsSerializer);
                        }
                        for (int i = 1; i < Rank; i++)
                        {
                            if (Currents[i] < Ends[i])
                            {
                                Currents[i]++;
                                Currents[i - 1] = 0;
                            }
                        }
                    }
                }
                return (Serializer, Deserializer);
            }
            private unsafe (Action<SerializeData, System.Array> Serializer,
             Action<DeserializeData, (System.Array ar, int[] Ends)> Deserializer)
                ArrayMakeSerializer_Struct(int size)
            {

                var ArrayReader = Serialization.ReadBytesOfArray(typeof(t).GetElementType());
                var ArrayWriter = Serialization.WriteBytesOfArray(typeof(t).GetElementType());

                void Serializer(SerializeData Data, Array ar)
                {
                    byte[] bytes = ArrayReader((ar, size));
                    Data.Data.Write(bytes, 0, bytes.Length);
                }
                void Deserializer(DeserializeData Data, (Array ar, int[] Ends) obj)
                {
                    var ar = obj.ar;
                    var Ends = obj.Ends;
                    var Rank = Ends.Length;
                    var Len = 0;
                    Len = Ends[0];
                    for (int i = 1; i < Rank; i++)
                    {
                        Len *= Ends[i];
                    }
                    Len *= size;
                    
                    if(Len>0)
                    {
                        ArrayWriter((ar, Data.Data, Data.From, Len, size));
                        Data.From += Len;
                    }
                }
                return (Serializer, Deserializer);
            }
            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Array_Struct(int size)
            {
                var Sr = ArrayMakeSerializer_Struct(size);
                var Creator = ArrayGetCreator();

                void Serializer(SerializeData Data, object obj)
                {
                    var ar = (System.Array)obj;
                    _ = Creator.Write(Data, ar);
                    Sr.Serializer(Data, ar);
                }
                object Deserializer(DeserializeData Data)
                {
                    var info = Creator.Read(Data);
                    Sr.Deserializer(Data, (info.ar, info.Ends));
                    return info.ar;
                }
                return (Serializer, Deserializer);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Monsajem_Array()
            {
                var Type = typeof(t);
                var ItemsSerializer = GetSerialize(System.Array.CreateInstance(
                    ((Collection.Array.Base.IArray)GetUninitializedObject(Type)).ElementType, 0).GetType());
                var ObjSerializer = SerializeInfo<object>.GetSerialize();
                void Serializer(SerializeData Data, object obj)
                {
                    var ar = (Collection.Array.Base.IArray)obj;
                    ObjSerializer.Serializer(Data, ar.Comparer);
                    ObjSerializer.Serializer(Data, ar.MyOptions);
                    ItemsSerializer.Serializer(Data, ar.ToArray());
                }
                object Deserializer(DeserializeData Data)
                {
                    var ar = (Collection.Array.Base.IArray)GetUninitializedObject(Type);
                    ar.Comparer = ObjSerializer.Deserializer(Data);
                    ar.MyOptions = ObjSerializer.Deserializer(Data);
                    ar.Insert((Array)ItemsSerializer.Deserializer(Data));
                    return ar;
                }
                return (Serializer, Deserializer);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Delegate()
            {
                var Type = typeof(t);
                void Serializer(SerializeData Data, object obj)
                {
                    var MD = (MulticastDelegate)obj;
                    var Delegates = MD.GetInvocationList();
                    Data.Data.Write(BitConverter.GetBytes(Delegates.Length), 0, 4);
                    for (int i = 0; i < Delegates.Length; i++)
                    {
                        LoadedFunc LoadedFunc;
                        var Delegate = Delegates[i];
                        var DelegateMethod = Delegate.Method;
                        Data.TrustToMethod?.Invoke(DelegateMethod);
                        LoadedFunc = Serializere.VisitedInfoSerialize(Data, DelegateMethod,
                        () =>
                        {

                            var Key = new LoadedFunc(DelegateMethod);
                            if (Serializere.LoadedFuncs_Ser.TryGetValue(Key, out LoadedFunc) == false)
                            {
                                var TargetType = DelegateMethod.DeclaringType;

                                LoadedFunc = Key;
                                LoadedFunc.NameAsByte =
                                    Serializere.Write(
                                        DelegateMethod.Name,
                                        DelegateMethod.ReflectedType.MidName());
                                LoadedFunc.SerializerTarget = GetSerialize(TargetType);
                                _ = Serializere.LoadedFuncs_Ser.Add(LoadedFunc);
                            }
                            return (LoadedFunc.NameAsByte, LoadedFunc);
                        });
                        var Target = Delegates[i].Target;
                        Serializere.VisitedSerialize(Data, Target, LoadedFunc.SerializerTarget);
                    }
                }

                object Deserializer(DeserializeData Data)
                {
                    var Count = BitConverter.ToInt32(Data.Data, Data.From);
                    Data.From += 4;
                    var Results = new Delegate[Count];
                    for (int i = 0; i < Count; i++)
                    {
                        LoadedFunc LoadedFunc;
                        LoadedFunc = Serializere.VisitedInfoDeserialize(Data,
                        () =>
                        {
                            var MethodName = Serializere.Read(Data);
                            var TypeName = Serializere.Read(Data);

                            var Key = new LoadedFunc(MethodName + TypeName);
                            if (Serializere.LoadedFuncs_Des.TryGetValue(Key, out LoadedFunc) == false)
                            {
                                var ReflectedType = Assembly.Assembly.GetType(TypeName);
                                var Method = ReflectedType.GetMethod(MethodName,
                                    BindingFlags.Public |
                                    BindingFlags.NonPublic |
                                    BindingFlags.CreateInstance |
                                    BindingFlags.Instance |
                                    BindingFlags.Static);

                                var TargetType = Method.DeclaringType;
                                LoadedFunc = Key;
                                LoadedFunc.Method = Method;
                                LoadedFunc.Delegate = Method.CreateDelegate(Type, null);
                                LoadedFunc.SerializerTarget = GetSerialize(TargetType);
                                _ = Serializere.LoadedFuncs_Des.Add(LoadedFunc);
                            }
                            return LoadedFunc;
                        });

                        Data.TrustToMethod?.Invoke(LoadedFunc.Method);

                        var ThisDelegate = (Delegate)LoadedFunc.Delegate.Clone();
                        Results[i] = ThisDelegate;
                        Serializere.VisitedDeserialize(Data, (c) => Deletage_Target.SetValue(ThisDelegate, c), LoadedFunc.SerializerTarget);
                    }

                    var Result = Delegate.Combine(Results);
                    return Result;
                }

                return (Serializer, Deserializer);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Nullable()
            {
                var Type = typeof(t);
                var InnerType = Nullable.GetUnderlyingType(Type);
                var innerSerializer = GetSerialize(InnerType);

                void Serializer(SerializeData Data, object obj)
                {
                    innerSerializer.Serializer(Data, obj);
                }

                var CreateInstance = Type.GetConstructor(new Type[] { InnerType });

                object Deserializer(DeserializeData Data)
                {
                    object Result = innerSerializer.Deserializer(Data);
                    return CreateInstance.Invoke(new object[] { Result });
                }

                return (Serializer, Deserializer);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_ValueType()
            {
                var Type = typeof(t);
                var FieldsSerializer = MakeFieldsSerializer(Type);

                Action<SerializeData, object> Serializer = FieldsSerializer.Serializer;

                Func<DeserializeData, object> Deserializer = FieldsSerializer.Deserializer;

                return (Serializer, Deserializer);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeSerializer_Else()
            {
                var Type = typeof(t);
                var FieldsSerializer = MakeFieldsSerializer(Type);

                Action<SerializeData, object> Serializer = FieldsSerializer.Serializer;

                if (Type.GetInterfaces().Where((c) => c == typeof(IPreSerialize)).Count() > 0)
                {
                    var BaseSerializer = Serializer;
                    Serializer = (Data, obj) =>
                    {
                        ((IPreSerialize)obj).PreSerialize();
                        BaseSerializer(Data, obj);
                    };
                }

                if (Type.GetInterfaces().Where((c) => c == typeof(IWhenCanSerialize)).Count() > 0)
                {
                    var BaseSerializer = Serializer;
                    Serializer = (Data, obj) =>
                    {
                        if (((IWhenCanSerialize)obj).CanSerialize == false)
                        {
                            Data.Data.WriteByte(0);
                        }
                        else
                        {
                            BaseSerializer(Data, obj);
                        }
                    };
                }

                Func<DeserializeData, object> Deserializer = FieldsSerializer.Deserializer;

                if (Type.GetInterfaces().Where((c) => c == typeof(IAfterDeserialize)).Count() > 0)
                {
                    var BaseDeserializer = Deserializer;
                    Deserializer = (Data) =>
                    {
                        var Result = BaseDeserializer(Data);
                        ((IAfterDeserialize)Result).AfterDeserialize();
                        return Result;
                    };
                }

                return (Serializer, Deserializer);
            }

            private (Action<SerializeData, object> Serializer, Func<DeserializeData, object> Deserializer)
                MakeFieldsSerializer(
                Type Type)
            {
                var Filds = new DynamicAssembly.TypeFields(Type).Fields;
                Filds = Filds.Where((c) => Serializere.FieldCondition(c.Info)).ToArray();

                Filds = Filds.OrderBy((c) => c.Info.Name + c.Info.DeclaringType.FullName,
                                      StringComparer.Ordinal).ToArray();

                var FildSerializer = new (SerializeInfo Sr,
                                          DynamicAssembly.FieldControler Controller)[Filds.Length];

                var _FildsLen = Filds.Length;
                for (int i = 0; i < _FildsLen; i++)
                {
                    var ExactSerializer = GetSerialize(Filds[i].Info.FieldType);
                    FildSerializer[i] = (ExactSerializer, Filds[i]);
                }

                void Serializer(SerializeData Data, object obj)
                {
                    var FildsLen = _FildsLen;
#if DEBUG
                    Data.Data.Write(BitConverter.GetBytes(FildsLen), 0, 4);
                    for (int i = 0; i < FildsLen; i++)
                    {
                        var Field = FildSerializer[i];
                        var FieldName = Serializere.Write(Field.Controller.Info.DeclaringType.ToString() + "." + Field.Controller.Info.Name);
                        Data.Data.Write(FieldName, 0, FieldName.Length);
                    }
#endif
                    for (int i = 0; i < FildsLen; i++)
                    {
                        var Field = FildSerializer[i];
                        Serializere.VisitedSerialize(Data, Field.Controller.GetValue(obj), Field.Sr);
                    }
                }

                object Deserializer(DeserializeData Data)
                {
                    object Owner = GetUninitializedObject(Type);
#if DEBUG
                    var F_len = BitConverter.ToInt32(Data.Data, Data.From);
                    Data.From += 4;
                    string[] Fields_Types = new string[F_len];
                    for (int i = 0; i < Fields_Types.Length; i++)
                        Fields_Types[i] = Serializere.Read(Data);
                    for (int i = 0; i < Fields_Types.Length; i++)
                    {
                        var Field = FildSerializer[i];
                        var FieldName = Fields_Types[i];
                        if (FieldName != Field.Controller.Info.DeclaringType.ToString() + "." + Field.Controller.Info.Name)
                        {
                            var EX_Str = "Wrong place of fields ";
                            for (int j = 0; j < Fields_Types.Length; j++)
                            {
                                FieldName = Fields_Types[j];
                                EX_Str += "\n SR:" + FieldName;
                            }
                            EX_Str += "\n";
                            for (int j = 0; j < FildSerializer.Length; j++)
                            {
                                Field = FildSerializer[j];
                                EX_Str += "\n DR:" + Field.Controller.Info.DeclaringType.ToString() + "." + Field.Controller.Info.Name;
                            }
                            throw new Exception(EX_Str);
                        }
                    }
#endif
                    var FildsLen = _FildsLen;
                    for (int i = 0; i < FildsLen; i++)
                    {
                        var Field = FildSerializer[i];
                        Serializere.VisitedDeserialize(Data, (c) => Field.Controller.SetValue(Owner, c), Field.Sr);
                    }
                    return Owner;
                }
                return (Serializer, Deserializer);
            }
        }
    }
}