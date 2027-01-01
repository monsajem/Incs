using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.CodeAnalysis.CSharp;
using Monsajem_Incs.Serialization;

namespace Monsajem_Incs.Serialization.Runtime
{
    internal static class RuntimeSerializerCodeGenerator
    {
        public static RuntimeCompiledCodec Compile(Type rootType)
        {
            var generator = new Generator(rootType);
            var assembly = RuntimeCompiler.CompileSource(
                generator.Generate(),
                generator.ReferencedTypes);
            var generatedType = assembly.GetType(
                "Monsajem_Incs.Serialization.RuntimeGenerated." + generator.GeneratedTypeName + "`1",
                throwOnError: true).MakeGenericType(rootType);

            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
            var serializeDelegateType = typeof(RuntimeSerialize<>).MakeGenericType(rootType);
            var deserializeDelegateType = typeof(RuntimeDeserialize<>).MakeGenericType(rootType);

            var serialize = generatedType.GetMethod("Serialize", flags)
                .CreateDelegate(serializeDelegateType);
            var legacyTypedSerialize = CreateLegacyTypedSerialize(rootType, serialize);
            var deserialize = generatedType.GetMethod("Deserialize", flags)
                .CreateDelegate(deserializeDelegateType);
            var serializeObject = (Action<RuntimeWriter, object, Action<Type>>)
                generatedType.GetMethod("SerializeObjectAdapter", flags)
                    .CreateDelegate(typeof(Action<RuntimeWriter, object, Action<Type>>));

            // Compatibility API: allocate one writer at this outer boundary.
            // The generated serializer and every nested/runtime codec share it.
            Func<object, Action<Type>, byte[]> legacySerialize = (value, trustToType) =>
            {
                var writer = new RuntimeWriter();
                serializeObject(writer, value, trustToType);
                return writer.ToArray();
            };
            var legacyDeserialize = (Func<byte[], int, Action<Type>, RuntimeDeserializeResult>)
                generatedType.GetMethod("DeserializeObject", flags)
                    .CreateDelegate(typeof(Func<byte[], int, Action<Type>, RuntimeDeserializeResult>));
            var writeBody = (RuntimeWriteBody)
                generatedType.GetMethod("WriteBodyAdapter", flags).CreateDelegate(typeof(RuntimeWriteBody));
            var readNew = (RuntimeReadNew)
                generatedType.GetMethod("ReadNewAdapter", flags).CreateDelegate(typeof(RuntimeReadNew));
            var readValue = (RuntimeReadValue)
                generatedType.GetMethod("ReadValueAdapter", flags).CreateDelegate(typeof(RuntimeReadValue));

            Delegate fixedStructSerialize = null;
            Delegate fixedStructDeserialize = null;
            if (generator.HasFixedScalarStructFastPath)
            {
                fixedStructSerialize = generatedType.GetMethod("SerializeToArray", flags)
                    .CreateDelegate(typeof(RuntimeSerializeToArray<>).MakeGenericType(rootType));
                fixedStructDeserialize = generatedType.GetMethod("DeserializeFromArray", flags)
                    .CreateDelegate(typeof(RuntimeDeserialize<>).MakeGenericType(rootType));
            }

            return new RuntimeCompiledCodec(
                legacySerialize, legacyDeserialize, legacyTypedSerialize, serialize, deserialize,
                writeBody, readNew, readValue, fixedStructSerialize, fixedStructDeserialize);
        }

        private static Delegate CreateLegacyTypedSerialize(Type rootType, Delegate serialize)
        {
            var factory = typeof(RuntimeSerializerCodeGenerator).GetMethod(
                nameof(CreateLegacyTypedSerializeGeneric),
                BindingFlags.NonPublic | BindingFlags.Static)
                .MakeGenericMethod(rootType);

            return (Delegate)factory.Invoke(null, new object[] { serialize });
        }

        private static Delegate CreateLegacyTypedSerializeGeneric<T>(RuntimeSerialize<T> serialize)
        {
            Func<T, Action<Type>, byte[]> adapter = (value, trustToType) =>
            {
                var writer = new RuntimeWriter();
                serialize(writer, value, trustToType);
                return writer.ToArray();
            };

            return adapter;
        }

        private sealed class Generator
        {
            private readonly Type _rootType;
            private readonly Dictionary<Type, TypePlan> _plansByType = new Dictionary<Type, TypePlan>();
            private readonly List<TypePlan> _plans = new List<TypePlan>();
            private readonly List<FieldPlan> _fields = new List<FieldPlan>();

            public Generator(Type rootType)
            {
                _rootType = rootType ?? throw new ArgumentNullException(nameof(rootType));
                AddType(rootType);
                GeneratedTypeName = "RuntimeSerializer_" + Guid.NewGuid().ToString("N");
            }

            public string GeneratedTypeName { get; }

            public bool HasFixedScalarStructFastPath =>
                CanUseFixedScalarStruct(_plansByType[_rootType]);

            public Type[] ReferencedTypes
            {
                get
                {
                    var types = new HashSet<Type>();
                    foreach (var plan in _plans)
                    {
                        for (var current = plan.Type; current != null; current = current.BaseType)
                            types.Add(current);

                        foreach (var interfaceType in plan.Type.GetInterfaces())
                            types.Add(interfaceType);

                        foreach (var fieldPlan in plan.Fields)
                            types.Add(fieldPlan.Field.DeclaringType);
                    }

                    return types.ToArray();
                }
            }

            public string Generate()
            {
                var code = new StringBuilder(32768);
                code.Append("// Type: ").Append(GetTypeName(_rootType)).AppendLine();
                code.AppendLine("using System;");
                code.AppendLine("using System.Collections.Generic;");
                code.AppendLine("using System.IO;");
                code.AppendLine("using Monsajem_Incs.Serialization;");
                code.AppendLine("using Monsajem_Incs.Serialization.Runtime;");
                code.AppendLine("namespace Monsajem_Incs.Serialization.RuntimeGenerated");
                code.AppendLine("{");
                code.Append("public static class ").Append(GeneratedTypeName).AppendLine("<T>");
                if (_rootType.IsClass || _rootType.IsInterface || _rootType.IsAbstract)
                    code.AppendLine("where T : class");
                else if (_rootType.IsValueType && Nullable.GetUnderlyingType(_rootType) == null)
                    code.AppendLine("where T : struct");
                code.AppendLine("{");

                EmitFieldAccessors(code);
                EmitCoreMethods(code, _plansByType[_rootType]);
                if (HasFixedScalarStructFastPath)
                    EmitFixedScalarStructArrayMethods(code, _plansByType[_rootType]);
                EmitEntryPoints(code);

                foreach (var plan in _plans)
                    EmitPlanMethods(code, plan);

                code.AppendLine("}");
                code.AppendLine("}");
                return code.ToString();
            }

            private void AddType(Type type)
            {
                if (_plansByType.ContainsKey(type))
                    return;

                ValidateType(type);

                var plan = new TypePlan(type, _plans.Count);
                _plansByType.Add(type, plan);
                _plans.Add(plan);

                if (IsScalar(type) || type == typeof(string) || type.IsInterface || type.IsAbstract)
                    return;

                if (type.IsEnum)
                {
                    AddType(Enum.GetUnderlyingType(type));
                    return;
                }

                var nullableType = Nullable.GetUnderlyingType(type);
                if (nullableType != null)
                {
                    AddType(nullableType);
                    return;
                }

                if (type.IsArray)
                {
                    AddType(type.GetElementType());
                    return;
                }

                if (IsList(type))
                {
                    AddType(type.GetGenericArguments()[0]);
                    return;
                }

                if (type == typeof(object))
                    return;

                var serializableInterface = FindSerializableInterface(type);
                if (serializableInterface != null)
                {
                    plan.SerializableDataType = serializableInterface.GetGenericArguments()[0];
                    AddType(plan.SerializableDataType);
                    return;
                }

                foreach (var field in GetSerializableFields(type))
                {
                    ValidateType(field.FieldType);
                    AddType(field.FieldType);

                    var fieldPlan = new FieldPlan(_fields.Count, field, type);
                    plan.Fields.Add(fieldPlan);
                    _fields.Add(fieldPlan);
                }
            }

            private static void ValidateType(Type type)
            {
                if (type == null)
                    throw new NotSupportedException("A field with an unresolved type cannot be serialized.");
                if (type.ContainsGenericParameters || type.IsGenericParameter)
                    throw new NotSupportedException("Open generic types are not supported: " + type);
                if (type.IsPointer || type.IsByRef || type.IsByRefLike || type == typeof(void))
                    throw new NotSupportedException("Pointer, by-reference and byref-like types are not supported: " + type);
                if (typeof(Delegate).IsAssignableFrom(type))
                    throw new NotSupportedException("Delegate serialization is intentionally not enabled in the runtime serializer.");
                if (!type.IsVisible)
                    throw new NotSupportedException("Runtime C# generation requires a publicly visible type: " + type);
                if (type.IsArray && (!type.IsSZArray || type.GetArrayRank() != 1))
                    throw new NotSupportedException("Only zero-based, one-dimensional SZ arrays are currently supported: " + type);
                if (type.IsNested && type.IsGenericType)
                    throw new NotSupportedException("Nested generic types are not supported by generated source: " + type);
            }

            private static bool IsList(Type type) =>
                type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);

            private static Type FindSerializableInterface(Type type) =>
                type.GetInterfaces().FirstOrDefault(
                    i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ISerializable<>));

            private static FieldInfo[] GetSerializableFields(Type type)
            {
                // A generated core codec handles exactly the requested type.
                // It does not walk the inheritance chain or serialize base fields.
                return type.GetFields(
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                    .Where(f =>
                        !f.IsStatic &&
                        !f.IsLiteral &&
                        !f.IsDefined(typeof(System.NonSerializedAttribute), false) &&
                        !f.IsDefined(typeof(Monsajem_Incs.Serialization.NonSerializedAttribute), false))
                    .OrderBy(f => f.Name + f.DeclaringType.FullName, StringComparer.Ordinal)
                    .ToArray();
            }

            private static bool IsScalar(Type type)
            {
                return type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte) ||
                       type == typeof(short) || type == typeof(ushort) || type == typeof(int) ||
                       type == typeof(uint) || type == typeof(long) || type == typeof(ulong) ||
                       type == typeof(char) || type == typeof(float) || type == typeof(double) ||
                       type == typeof(decimal) || type == typeof(Guid) || type == typeof(DateTime) ||
                       type == typeof(TimeSpan) || type == typeof(DateTimeOffset);
            }

            // Only primitive arrays whose in-memory representation is identical
            // to the serializer's scalar wire encoding can use a raw bulk copy.
            // bool and compound scalars deliberately retain their validated codecs.
            private static bool IsBulkArrayElement(Type type)
            {
                return type == typeof(sbyte) || type == typeof(short) ||
                       type == typeof(ushort) || type == typeof(int) ||
                       type == typeof(uint) || type == typeof(long) ||
                       type == typeof(ulong) || type == typeof(char) ||
                       type == typeof(float) || type == typeof(double);
            }

            private static string GetTypeName(Type type)
            {
                if (type.IsArray)
                    return GetTypeName(type.GetElementType()) + "[]";

                if (type.IsGenericType)
                {
                    var definition = type.GetGenericTypeDefinition();
                    var fullName = definition.FullName;
                    var tick = fullName.IndexOf((char)96);
                    if (tick >= 0)
                        fullName = fullName.Substring(0, tick);

                    return "global::" + fullName.Replace('+', '.') + "<" +
                           string.Join(", ", type.GetGenericArguments().Select(GetTypeName)) + ">";
                }

                return "global::" + type.FullName.Replace('+', '.');
            }

            private string GetPlanTypeName(TypePlan plan) =>
                plan.Id == 0 ? "T" : GetTypeName(plan.Type);

            private static string Identifier(string name)
            {
                return SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : "@" + name;
            }

            private static string Literal(string value)
            {
                return "\"" + value
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n")
                    .Replace("\t", "\\t") + "\"";
            }

            private void EmitFieldAccessors(StringBuilder code)
            {
                foreach (var field in _fields)
                {
                    var needsGetter = !field.Field.IsPublic;
                    var needsSetter = !field.Field.IsPublic || field.Field.IsInitOnly;
                    if (!needsGetter && !needsSetter)
                        continue;

                    var fieldType = GetTypeName(field.Field.FieldType);
                    var ownerType = GetTypeName(field.OwnerType);
                    var declaringName = Literal(field.Field.DeclaringType.AssemblyQualifiedName);
                    var fieldName = Literal(field.Field.Name);

                    if (field.OwnerType.IsValueType)
                    {
                        if (needsGetter)
                        {
                            code.Append("private static readonly global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldRefGetter<")
                                .Append(ownerType).Append(", ").Append(fieldType).Append("> __getref_").Append(field.Index)
                                .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldAccess.CreateRefGetter<")
                                .Append(ownerType).Append(", ").Append(fieldType).Append(">(")
                                .Append(fieldName).Append(", ").Append(declaringName).AppendLine(");");
                        }

                        if (needsSetter && !field.Field.IsInitOnly)
                        {
                            code.Append("private static readonly global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldRefSetter<")
                                .Append(ownerType).Append(", ").Append(fieldType).Append("> __setref_").Append(field.Index)
                                .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldAccess.CreateRefSetter<")
                                .Append(ownerType).Append(", ").Append(fieldType).Append(">(")
                                .Append(fieldName).Append(", ").Append(declaringName).AppendLine(");");
                        }
                        else if (field.Field.IsInitOnly)
                        {
                            code.Append("private static readonly global::System.Action<object, ").Append(fieldType)
                                .Append("> __set_").Append(field.Index)
                                .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldAccess.CreateSetter<")
                                .Append(fieldType).Append(">(typeof(").Append(ownerType).Append("), ")
                                .Append(fieldName).Append(", ").Append(declaringName).AppendLine(");");
                        }
                    }
                    else
                    {
                        if (needsGetter)
                        {
                            code.Append("private static readonly global::System.Func<").Append(ownerType).Append(", ")
                                .Append(fieldType).Append("> __get_").Append(field.Index)
                                .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldAccess.CreateGetter<")
                                .Append(ownerType).Append(", ").Append(fieldType).Append(">(")
                                .Append(fieldName).Append(", ").Append(declaringName).AppendLine(");");
                        }

                        if (needsSetter)
                        {
                            code.Append("private static readonly global::System.Action<").Append(ownerType).Append(", ")
                                .Append(fieldType).Append("> __set_").Append(field.Index)
                                .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeFieldAccess.CreateSetter<")
                                .Append(ownerType).Append(", ").Append(fieldType).Append(">(")
                                .Append(fieldName).Append(", ").Append(declaringName).AppendLine(");");
                        }
                    }
                }
            }

            private void EmitCoreMethods(StringBuilder code, TypePlan plan)
            {
                var type = plan.Type;
                var concreteTypeName = GetTypeName(type);

                code.AppendLine("// Core_SR writes the declared type payload only; the caller owns the root markers.");
                code.AppendLine("[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]");
                code.AppendLine("public static void Core_SR(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, T value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                if (type.IsInterface || type.IsAbstract)
                    code.AppendLine("throw new global::System.InvalidOperationException(\"Core_SR requires a concrete declared type; polymorphic dispatch belongs to the outer codec.\");");
                else
                {
                    code.Append("ref ").Append(concreteTypeName)
                        .AppendLine(" __typedValue = ref global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.Reinterpret<T, " +
                            concreteTypeName + ">(ref value);");
                    EmitCoreWriteBody(code, plan, "__typedValue", new HashSet<Type>());
                }
                code.AppendLine("}");

                code.AppendLine("// Core_DR reads the declared type payload; reference roots are supplied pre-created.");
                code.AppendLine("[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]");
                code.AppendLine("public static void Core_DR(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, ref T value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                if (type.IsInterface || type.IsAbstract)
                    code.AppendLine("throw new global::System.InvalidOperationException(\"Core_DR requires a concrete declared type; polymorphic dispatch belongs to the outer codec.\");");
                else
                {
                    code.Append("ref ").Append(concreteTypeName)
                        .AppendLine(" __typedValue = ref global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.Reinterpret<T, " +
                            concreteTypeName + ">(ref value);");
                    if (type.IsValueType)
                        code.Append("__typedValue = default(").Append(concreteTypeName).AppendLine(");");
                    EmitCoreReadBody(code, plan, "__typedValue", new HashSet<Type>());
                }
                code.AppendLine("}");
            }

            private void EmitCoreWriteBody(
                StringBuilder code,
                TypePlan plan,
                string value,
                HashSet<Type> inlineStack)
            {
                var type = plan.Type;

                if (type == typeof(string))
                {
                    code.Append("writer.WriteString(").Append(value).AppendLine(");");
                }
                else if (IsScalar(type))
                {
                    EmitWriteScalar(code, type, value);
                }
                else if (type.IsEnum || Nullable.GetUnderlyingType(type) != null)
                {
                    EmitCoreWriteInline(code, type, value, inlineStack);
                }
                else if (type.IsArray)
                {
                    var elementType = type.GetElementType();
                    code.Append("writer.WriteLength(").Append(value).AppendLine(".Length);");
                    if (elementType == typeof(byte))
                    {
                        code.Append("writer.WriteRawBytes(").Append(value).AppendLine(");");
                    }
                    else if (IsBulkArrayElement(elementType))
                    {
                        code.Append("if (").Append(value).AppendLine(".Length >= 32)");
                        code.AppendLine("{");
                        code.Append("writer.WriteUnmanagedArray(").Append(value).AppendLine(");");
                        code.AppendLine("}");
                        code.AppendLine("else");
                        code.AppendLine("{");
                        var index = NewInlineVariable("arrayIndex");
                        var item = NewInlineVariable("arrayItem");
                        code.Append("for (int ").Append(index).Append(" = 0; ").Append(index)
                            .Append(" < ").Append(value).Append(".Length; ").Append(index).AppendLine("++)");
                        code.AppendLine("{");
                        code.Append("var ").Append(item).Append(" = ").Append(value).Append("[")
                            .Append(index).AppendLine("];");
                        EmitCoreWriteInline(code, elementType, item, inlineStack);
                        code.AppendLine("}");
                        code.AppendLine("}");
                    }
                    else
                    {
                        var index = NewInlineVariable("arrayIndex");
                        var item = NewInlineVariable("arrayItem");
                        code.Append("for (int ").Append(index).Append(" = 0; ").Append(index)
                            .Append(" < ").Append(value).Append(".Length; ").Append(index).AppendLine("++)");
                        code.AppendLine("{");
                        code.Append("var ").Append(item).Append(" = ").Append(value).Append("[")
                            .Append(index).AppendLine("];");
                        EmitCoreWriteInline(code, elementType, item, inlineStack);
                        code.AppendLine("}");
                    }
                }
                else if (IsList(type))
                {
                    var elementType = type.GetGenericArguments()[0];
                    var index = NewInlineVariable("listIndex");
                    var item = NewInlineVariable("listItem");
                    code.Append("writer.WriteLength(").Append(value).AppendLine(".Count);");
                    code.Append("for (int ").Append(index).Append(" = 0; ").Append(index)
                        .Append(" < ").Append(value).Append(".Count; ").Append(index).AppendLine("++)");
                    code.AppendLine("{");
                    code.Append("var ").Append(item).Append(" = ").Append(value).Append("[")
                        .Append(index).AppendLine("];");
                    EmitCoreWriteInline(code, elementType, item, inlineStack);
                    code.AppendLine("}");
                }
                else
                {
                    EmitCoreWriteStructBodyInline(code, plan, value, inlineStack);
                }
            }

            private void EmitCoreWriteStructBodyInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                var serializable = FindSerializableInterface(plan.Type);
                if (serializable != null)
                {
                    var dataType = serializable.GetGenericArguments()[0];
                    var data = NewInlineVariable("serializableData");
                    if (plan.Type.IsValueType)
                    {
                        code.Append("var ").Append(data)
                            .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.GetData<")
                            .Append(GetTypeName(plan.Type)).Append(", ").Append(GetTypeName(dataType))
                            .Append(">(ref ").Append(instance).AppendLine(");");
                    }
                    else
                    {
                        code.Append("var ").Append(data).Append(" = ((")
                            .Append(GetTypeName(serializable)).Append(")").Append(instance)
                            .AppendLine(").GetData();");
                    }

                    EmitCoreWriteInline(code, dataType, data, inlineStack);
                    return;
                }

                if (plan.Type.IsValueType && CanUseFixedScalarStruct(plan))
                {
                    EmitFixedScalarStructWriteToWriter(code, plan, instance);
                    return;
                }

                EmitCoreWriteFieldsInline(code, plan, instance, inlineStack);
            }

            private void EmitCoreWriteFieldsInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                foreach (var field in plan.Fields)
                {
                    var local = NewInlineVariable("coreField");
                    code.Append("var ").Append(local).Append(" = ")
                        .Append(GetFieldReadExpression(plan, field, instance)).AppendLine(";");
                    EmitCoreWriteInline(code, field.Field.FieldType, local, inlineStack);
                }
            }

            private void EmitCoreWriteInline(
                StringBuilder code,
                Type type,
                string value,
                HashSet<Type> inlineStack)
            {
                if (IsScalar(type))
                {
                    EmitWriteScalar(code, type, value);
                    return;
                }

                if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    EmitCoreWriteInline(
                        code,
                        underlying,
                        "(" + GetTypeName(underlying) + ")(" + value + ")",
                        inlineStack);
                    return;
                }

                var nullableType = Nullable.GetUnderlyingType(type);
                if (nullableType != null)
                {
                    code.Append("writer.WriteBoolean(").Append(value).AppendLine(".HasValue);");
                    code.Append("if (").Append(value).AppendLine(".HasValue)");
                    code.AppendLine("{");
                    var inner = NewInlineVariable("coreNullableValue");
                    code.Append("var ").Append(inner).Append(" = ").Append(value).AppendLine(".Value;");
                    EmitCoreWriteInline(code, nullableType, inner, inlineStack);
                    code.AppendLine("}");
                    return;
                }

                if (type.IsValueType)
                {
                    if (!_plansByType.TryGetValue(type, out var plan))
                        throw new NotSupportedException("Missing generated plan for value type: " + type);

                    if (!inlineStack.Add(type))
                    {
                        code.Append("Write_").Append(plan.Id)
                            .Append("(writer, ").Append(value).AppendLine(", trustToType);");
                        return;
                    }

                    try
                    {
                        EmitCoreWriteStructBodyInline(code, plan, value, inlineStack);
                    }
                    finally
                    {
                        inlineStack.Remove(type);
                    }

                    return;
                }

                // Reference fields keep their null/reference/polymorphism boundary.
                var referencePlan = _plansByType[type];
                if (referencePlan.Id == 0)
                {
                    code.Append("Write_0(writer, global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                        .Append(GetTypeName(_rootType)).Append(", T>(").Append(value).AppendLine("), trustToType);");
                }
                else
                {
                    code.Append("Write_").Append(referencePlan.Id)
                        .Append("(writer, ").Append(value).AppendLine(", trustToType);");
                }
            }

            private void EmitCoreReadBody(
                StringBuilder code,
                TypePlan plan,
                string value,
                HashSet<Type> inlineStack)
            {
                var type = plan.Type;

                if (type == typeof(string))
                {
                    code.Append(value).AppendLine(" = reader.ReadString();");
                }
                else if (IsScalar(type))
                {
                    code.Append(value).Append(" = ").Append(GetReadScalarExpression(type)).AppendLine(";");
                }
                else if (type.IsEnum || Nullable.GetUnderlyingType(type) != null)
                {
                    EmitCoreReadInline(code, type, value, inlineStack);
                }
                else if (type.IsArray)
                {
                    var elementType = type.GetElementType();
                    var length = NewInlineVariable("arrayLength");
                    code.Append("var ").Append(length).AppendLine(" = reader.ReadLength();");
                    code.Append(value).Append(" = new ").Append(GetTypeName(elementType))
                        .Append("[").Append(length).AppendLine("];");

                    if (elementType == typeof(byte))
                    {
                        code.Append("reader.ReadRawBytes(").Append(value).AppendLine(");");
                    }
                    else if (IsBulkArrayElement(elementType))
                    {
                        code.Append("reader.ReadUnmanagedArray(").Append(value).AppendLine(");");
                    }
                    else
                    {
                        var index = NewInlineVariable("arrayIndex");
                        var item = NewInlineVariable("arrayItem");
                        code.Append("for (int ").Append(index).Append(" = 0; ").Append(index)
                            .Append(" < ").Append(length).Append("; ").Append(index).AppendLine("++)");
                        code.AppendLine("{");
                        code.Append("var ").Append(item).Append(" = default(")
                            .Append(GetTypeName(elementType)).AppendLine(");");
                        EmitCoreReadInline(code, elementType, item, inlineStack);
                        code.Append(value).Append("[").Append(index).Append("] = ").Append(item).AppendLine(";");
                        code.AppendLine("}");
                    }
                }
                else if (IsList(type))
                {
                    var elementType = type.GetGenericArguments()[0];
                    var length = NewInlineVariable("listLength");
                    var index = NewInlineVariable("listIndex");
                    var item = NewInlineVariable("listItem");
                    code.Append("var ").Append(length).AppendLine(" = reader.ReadLength();");
                    code.Append(value).Append(" = new ").Append(GetTypeName(type))
                        .Append("(").Append(length).AppendLine(");");
                    code.Append("for (int ").Append(index).Append(" = 0; ").Append(index)
                        .Append(" < ").Append(length).Append("; ").Append(index).AppendLine("++)");
                    code.AppendLine("{");
                    code.Append("var ").Append(item).Append(" = default(")
                        .Append(GetTypeName(elementType)).AppendLine(");");
                    EmitCoreReadInline(code, elementType, item, inlineStack);
                    code.Append(value).Append(".Add(").Append(item).AppendLine(");");
                    code.AppendLine("}");
                }
                else
                {
                    EmitCoreReadStructBodyInline(code, plan, value, inlineStack);
                }
            }

            private void EmitCoreReadStructBodyInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                var serializable = FindSerializableInterface(plan.Type);
                if (serializable != null)
                {
                    var dataType = serializable.GetGenericArguments()[0];
                    var data = NewInlineVariable("coreSerializableData");
                    code.Append("var ").Append(data).Append(" = default(")
                        .Append(GetTypeName(dataType)).AppendLine(");");
                    EmitCoreReadInline(code, dataType, data, inlineStack);

                    if (plan.Type.IsValueType)
                    {
                        code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.SetData(ref ")
                            .Append(instance).Append(", ").Append(data).AppendLine(");");
                    }
                    else
                    {
                        code.Append("((").Append(GetTypeName(serializable)).Append(")")
                            .Append(instance).Append(").SetData(").Append(data).AppendLine(");");
                    }

                    return;
                }

                if (plan.Type.IsValueType && CanUseFixedScalarStruct(plan))
                {
                    EmitFixedScalarStructReadFromReader(code, plan, instance);
                    return;
                }

                EmitCoreReadFieldsInline(code, plan, instance, inlineStack);
            }

            private void EmitCoreReadFieldsInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                foreach (var field in plan.Fields)
                {
                    var local = NewInlineVariable("coreField");
                    code.Append("var ").Append(local).Append(" = default(")
                        .Append(GetTypeName(field.Field.FieldType)).AppendLine(");");
                    EmitCoreReadInline(code, field.Field.FieldType, local, inlineStack);
                    EmitReadFieldAssignment(code, plan, field, instance, local);
                }
            }

            private void EmitCoreReadInline(
                StringBuilder code,
                Type type,
                string target,
                HashSet<Type> inlineStack)
            {
                if (IsScalar(type))
                {
                    code.Append(target).Append(" = ").Append(GetReadScalarExpression(type)).AppendLine(";");
                    return;
                }

                if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    code.Append(target).Append(" = (").Append(GetTypeName(type)).Append(")")
                        .Append(GetReadScalarExpression(underlying)).AppendLine(";");
                    return;
                }

                var nullableType = Nullable.GetUnderlyingType(type);
                if (nullableType != null)
                {
                    var inner = NewInlineVariable("coreNullableValue");
                    code.AppendLine("if (reader.ReadBoolean())");
                    code.AppendLine("{");
                    code.Append("var ").Append(inner).Append(" = default(")
                        .Append(GetTypeName(nullableType)).AppendLine(");");
                    EmitCoreReadInline(code, nullableType, inner, inlineStack);
                    code.Append(target).Append(" = new ").Append(GetTypeName(type))
                        .Append("(").Append(inner).AppendLine(");");
                    code.AppendLine("}");
                    code.AppendLine("else");
                    code.AppendLine("{");
                    code.Append(target).AppendLine(" = default;");
                    code.AppendLine("}");
                    return;
                }

                if (type.IsValueType)
                {
                    if (!_plansByType.TryGetValue(type, out var plan))
                        throw new NotSupportedException("Missing generated plan for value type: " + type);

                    if (!inlineStack.Add(type))
                    {
                        code.Append(target).Append(" = Read_").Append(plan.Id)
                            .AppendLine("(reader, trustToType);");
                        return;
                    }

                    try
                    {
                        code.Append(target).Append(" = default(")
                            .Append(GetTypeName(type)).AppendLine(");");
                        EmitCoreReadStructBodyInline(code, plan, target, inlineStack);
                    }
                    finally
                    {
                        inlineStack.Remove(type);
                    }

                    return;
                }

                var referencePlan = _plansByType[type];
                if (referencePlan.Id == 0)
                {
                    code.Append(target).Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<T, ")
                        .Append(GetTypeName(_rootType)).Append(">(Read_0(reader, trustToType));").AppendLine();
                }
                else
                {
                    code.Append(target).Append(" = Read_").Append(referencePlan.Id)
                        .AppendLine("(reader, trustToType);");
                }
            }


            private static int GetFixedScalarWireSize(Type type)
            {
                if (type.IsEnum)
                    return GetFixedScalarWireSize(Enum.GetUnderlyingType(type));

                if (type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte))
                    return 1;
                if (type == typeof(short) || type == typeof(ushort) || type == typeof(char))
                    return 2;
                if (type == typeof(int) || type == typeof(uint) || type == typeof(float))
                    return 4;
                if (type == typeof(long) || type == typeof(ulong) || type == typeof(double) ||
                    type == typeof(DateTime) || type == typeof(TimeSpan))
                    return 8;
                if (type == typeof(decimal) || type == typeof(Guid) || type == typeof(DateTimeOffset))
                    return 16;

                return -1;
            }

            private static bool CanUseFixedScalarStruct(TypePlan plan)
            {
                if (!plan.Type.IsValueType ||
                    plan.Fields.Count == 0 ||
                    FindSerializableInterface(plan.Type) != null ||
                    typeof(IWhenCanSerialize).IsAssignableFrom(plan.Type) ||
                    typeof(IAfterDeserialize).IsAssignableFrom(plan.Type) ||
                    typeof(IPreSerialize).IsAssignableFrom(plan.Type))
                    return false;

                foreach (var field in plan.Fields)
                {
                    if (GetFixedScalarWireSize(field.Field.FieldType) < 0)
                        return false;
                }

                return true;
            }


            private void EmitFixedScalarStructWriteToWriter(
                StringBuilder code,
                TypePlan plan,
                string instance)
            {
                code.Append("WriteFixedScalarStruct_").Append(plan.Id)
                    .Append("(writer, ").Append(instance).AppendLine(");");
            }

            private void EmitFixedScalarStructReadFromReader(
                StringBuilder code,
                TypePlan plan,
                string instance)
            {
                code.Append(instance).Append(" = ReadFixedScalarStruct_")
                    .Append(plan.Id).AppendLine("(reader);");
            }


            private void EmitFixedScalarStructMethods(StringBuilder code, TypePlan plan)
            {
                var typeName = GetTypeName(plan.Type);
                var size = plan.Fields.Sum(field => GetFixedScalarWireSize(field.Field.FieldType));

                code.Append("private static void WriteFixedScalarStruct_").Append(plan.Id)
                    .Append("(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, ")
                    .Append(typeName).AppendLine(" value)");
                code.AppendLine("{");
                var writeBuffer = NewInlineVariable("fixedStructBytes");
                code.Append("global::System.Span<byte> ").Append(writeBuffer)
                    .Append(" = stackalloc byte[").Append(size).AppendLine("];");
                EmitFixedScalarStructWriteFields(code, plan, "value", writeBuffer);
                code.Append("writer.WriteRawBytes(").Append(writeBuffer).AppendLine(");");
                code.AppendLine("}");

                code.Append("private static ").Append(typeName).Append(" ReadFixedScalarStruct_")
                    .Append(plan.Id).AppendLine("(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader)");
                code.AppendLine("{");
                var readBuffer = NewInlineVariable("fixedStructBytes");
                code.Append("global::System.Span<byte> ").Append(readBuffer)
                    .Append(" = stackalloc byte[").Append(size).AppendLine("];");
                code.Append("reader.ReadRawBytes(").Append(readBuffer).AppendLine(");");
                code.Append("var value = default(").Append(typeName).AppendLine(");");
                EmitFixedScalarStructReadFields(code, plan, "value", readBuffer);
                code.AppendLine("return value;");
                code.AppendLine("}");
            }

            private void EmitFixedScalarStructArrayMethods(StringBuilder code, TypePlan plan)
            {
                var typeName = GetTypeName(plan.Type);
                var size = plan.Fields.Sum(field => GetFixedScalarWireSize(field.Field.FieldType));

                code.AppendLine("public static byte[] SerializeToArray(T value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("var data = new byte[").Append(size).AppendLine("];");
                code.AppendLine("global::System.Span<byte> __fixedBytes = data;");
                code.Append("ref ").Append(typeName)
                    .Append(" __fixedValue = ref global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.Reinterpret<T, ")
                    .Append(typeName).AppendLine(">(ref value);");
                EmitFixedScalarStructWriteFields(code, plan, "__fixedValue", "__fixedBytes");
                code.AppendLine("return data;");
                code.AppendLine("}");

                code.AppendLine("public static T DeserializeFromArray(byte[] data, int offset, global::System.Action<global::System.Type> trustToType, out int position)");
                code.AppendLine("{");
                code.AppendLine("if (data == null) throw new global::System.ArgumentNullException(nameof(data));");
                code.Append("if ((uint)offset > (uint)data.Length || data.Length - offset < ")
                    .Append(size).AppendLine(")");
                code.AppendLine("    throw new global::System.IO.InvalidDataException(\"Serialized input ended unexpectedly.\");");
                code.Append("global::System.Span<byte> __fixedBytes = data.AsSpan(offset, ")
                    .Append(size).AppendLine(");");
                code.Append("var __fixedValue = default(").Append(typeName).AppendLine(");");
                EmitFixedScalarStructReadFields(code, plan, "__fixedValue", "__fixedBytes");
                code.Append("position = offset + ").Append(size).AppendLine(";");
                code.Append("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                    .Append(typeName).AppendLine(", T>(__fixedValue);");
                code.AppendLine("}");
            }

            private void EmitFixedScalarStructWriteFields(
                StringBuilder code,
                TypePlan plan,
                string instance,
                string buffer)
            {
                var offset = 0;
                var bufferStart = NewInlineVariable("fixedStructStart");
                code.Append("ref byte ").Append(bufferStart)
                    .Append(" = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(")
                    .Append(buffer).AppendLine(");");

                foreach (var field in plan.Fields)
                {
                    var value = NewInlineVariable("fixedField");
                    var fieldType = field.Field.FieldType;
                    var size = GetFixedScalarWireSize(fieldType);
                    code.Append("var ").Append(value).Append(" = ")
                        .Append(GetFieldReadExpression(plan, field, instance)).AppendLine(";");
                    EmitFixedScalarWrite(code, fieldType, value, buffer, bufferStart, offset);
                    offset += size;
                }
            }

            private void EmitFixedScalarWrite(
                StringBuilder code,
                Type type,
                string value,
                string buffer,
                string bufferStart,
                int offset)
            {
                if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    EmitFixedScalarWrite(
                        code,
                        underlying,
                        "(" + GetTypeName(underlying) + ")(" + value + ")",
                        buffer,
                        bufferStart,
                        offset);
                    return;
                }

                var size = GetFixedScalarWireSize(type);
                var slice = buffer + ".Slice(" + offset + ", " + size + ")";
                var binary = "global::System.Buffers.Binary.BinaryPrimitives.";

                if (type == typeof(bool))
                    code.Append("global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                        .Append(bufferStart).Append(", ").Append(offset).Append(") = (byte)(")
                        .Append(value).AppendLine(" ? 1 : 0);");
                else if (type == typeof(byte))
                    code.Append("global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                        .Append(bufferStart).Append(", ").Append(offset).Append(") = ")
                        .Append(value).AppendLine(";");
                else if (type == typeof(sbyte))
                    code.Append("global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                        .Append(bufferStart).Append(", ").Append(offset).Append(") = unchecked((byte)")
                        .Append(value).AppendLine(");");
                else if (type == typeof(short))
                    EmitWriteLittleEndianValue(code, "short", "WriteInt16LittleEndian", buffer, bufferStart, offset, size, value);
                else if (type == typeof(ushort))
                    EmitWriteLittleEndianValue(code, "ushort", "WriteUInt16LittleEndian", buffer, bufferStart, offset, size, value);
                else if (type == typeof(char))
                    EmitWriteLittleEndianValue(code, "ushort", "WriteUInt16LittleEndian", buffer, bufferStart, offset, size, "(ushort)" + value);
                else if (type == typeof(int))
                    EmitWriteLittleEndianValue(code, "int", "WriteInt32LittleEndian", buffer, bufferStart, offset, size, value);
                else if (type == typeof(uint))
                    EmitWriteLittleEndianValue(code, "uint", "WriteUInt32LittleEndian", buffer, bufferStart, offset, size, value);
                else if (type == typeof(long))
                    EmitWriteLittleEndianValue(code, "long", "WriteInt64LittleEndian", buffer, bufferStart, offset, size, value);
                else if (type == typeof(ulong))
                    EmitWriteLittleEndianValue(code, "ulong", "WriteUInt64LittleEndian", buffer, bufferStart, offset, size, value);
                else if (type == typeof(float))
                    EmitWriteLittleEndianValue(code, "int", "WriteInt32LittleEndian", buffer, bufferStart, offset, size,
                        "global::System.BitConverter.SingleToInt32Bits(" + value + ")");
                else if (type == typeof(double))
                    EmitWriteLittleEndianValue(code, "long", "WriteInt64LittleEndian", buffer, bufferStart, offset, size,
                        "global::System.BitConverter.DoubleToInt64Bits(" + value + ")");
                else if (type == typeof(decimal))
                {
                    var bits = NewInlineVariable("decimalBits");
                    code.Append("global::System.Span<int> ").Append(bits).AppendLine(" = stackalloc int[4];");
                    code.Append("global::System.Decimal.GetBits(").Append(value).Append(", ").Append(bits).AppendLine(");");
                    code.AppendLine("if (global::System.BitConverter.IsLittleEndian)");
                    code.AppendLine("{");
                    for (var index = 0; index < 4; index++)
                    {
                        code.Append("global::System.Runtime.CompilerServices.Unsafe.WriteUnaligned<int>(ref global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                            .Append(bufferStart).Append(", ").Append(offset + index * 4).Append("), ")
                            .Append(bits).Append("[").Append(index).AppendLine("]);");
                    }
                    code.AppendLine("}");
                    code.AppendLine("else");
                    code.AppendLine("{");
                    for (var index = 0; index < 4; index++)
                    {
                        code.Append(binary).Append("WriteInt32LittleEndian(")
                            .Append(buffer).Append(".Slice(").Append(offset + index * 4).Append(", 4), ")
                            .Append(bits).Append("[").Append(index).AppendLine("]);");
                    }
                    code.AppendLine("}");
                }
                else if (type == typeof(Guid))
                    code.Append(value).Append(".TryWriteBytes(").Append(slice).AppendLine(");");
                else if (type == typeof(DateTime))
                    EmitWriteLittleEndianValue(code, "long", "WriteInt64LittleEndian", buffer, bufferStart, offset, size,
                        value + ".ToBinary()");
                else if (type == typeof(TimeSpan))
                    EmitWriteLittleEndianValue(code, "long", "WriteInt64LittleEndian", buffer, bufferStart, offset, size,
                        value + ".Ticks");
                else if (type == typeof(DateTimeOffset))
                {
                    EmitWriteLittleEndianValue(code, "long", "WriteInt64LittleEndian", buffer, bufferStart, offset, 8,
                        value + ".Ticks");
                    EmitWriteLittleEndianValue(code, "long", "WriteInt64LittleEndian", buffer, bufferStart, offset + 8, 8,
                        value + ".Offset.Ticks");
                }
                else
                    throw new NotSupportedException("Unsupported fixed scalar: " + type);
            }

            private static void EmitWriteLittleEndianValue(
                StringBuilder code,
                string storageType,
                string binaryMethod,
                string buffer,
                string bufferStart,
                int offset,
                int size,
                string value)
            {
                code.AppendLine("if (global::System.BitConverter.IsLittleEndian)");
                code.AppendLine("{");
                code.Append("global::System.Runtime.CompilerServices.Unsafe.WriteUnaligned<")
                    .Append(storageType)
                    .Append(">(ref global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                    .Append(bufferStart).Append(", ").Append(offset).Append("), ")
                    .Append(value).AppendLine(");");
                code.AppendLine("}");
                code.AppendLine("else");
                code.AppendLine("{");
                code.Append("global::System.Buffers.Binary.BinaryPrimitives.")
                    .Append(binaryMethod).Append("(").Append(buffer).Append(".Slice(")
                    .Append(offset).Append(", ").Append(size).Append("), ")
                    .Append(value).AppendLine(");");
                code.AppendLine("}");
            }

            private void EmitFixedScalarStructReadFields(
                StringBuilder code,
                TypePlan plan,
                string instance,
                string buffer)
            {
                var offset = 0;
                var bufferStart = NewInlineVariable("fixedStructStart");
                code.Append("ref byte ").Append(bufferStart)
                    .Append(" = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(")
                    .Append(buffer).AppendLine(");");

                foreach (var field in plan.Fields)
                {
                    var value = NewInlineVariable("fixedField");
                    code.Append("var ").Append(value).Append(" = default(")
                        .Append(GetTypeName(field.Field.FieldType)).AppendLine(");");
                    EmitFixedScalarRead(code, field.Field.FieldType, value, buffer, bufferStart, offset);
                    EmitReadFieldAssignment(code, plan, field, instance, value);
                    offset += GetFixedScalarWireSize(field.Field.FieldType);
                }
            }

            private void EmitFixedScalarRead(
                StringBuilder code,
                Type type,
                string target,
                string buffer,
                string bufferStart,
                int offset)
            {
                if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    var raw = NewInlineVariable("enumValue");
                    code.Append("var ").Append(raw).Append(" = default(")
                        .Append(GetTypeName(underlying)).AppendLine(");");
                    EmitFixedScalarRead(code, underlying, raw, buffer, bufferStart, offset);
                    code.Append(target).Append(" = (").Append(GetTypeName(type)).Append(")")
                        .Append(raw).AppendLine(";");
                    return;
                }

                var size = GetFixedScalarWireSize(type);
                var slice = buffer + ".Slice(" + offset + ", " + size + ")";
                var binary = "global::System.Buffers.Binary.BinaryPrimitives.";

                if (type == typeof(bool))
                {
                    var raw = NewInlineVariable("booleanByte");
                    code.Append("var ").Append(raw).Append(" = global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                        .Append(bufferStart).Append(", ").Append(offset).AppendLine(");");
                    code.Append("if (").Append(raw).AppendLine(" > 1) throw new global::System.IO.InvalidDataException(\"Invalid Boolean value.\");");
                    code.Append(target).Append(" = ").Append(raw).AppendLine(" != 0;");
                }
                else if (type == typeof(byte))
                    code.Append(target).Append(" = global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                        .Append(bufferStart).Append(", ").Append(offset).AppendLine(");");
                else if (type == typeof(sbyte))
                    code.Append(target).Append(" = unchecked((sbyte)global::System.Runtime.CompilerServices.Unsafe.Add(ref ")
                        .Append(bufferStart).Append(", ").Append(offset).AppendLine("));");
                else if (type == typeof(short))
                    EmitReadLittleEndianValue(code, target, "short", "ReadInt16LittleEndian", buffer, bufferStart, offset, size);
                else if (type == typeof(ushort))
                    EmitReadLittleEndianValue(code, target, "ushort", "ReadUInt16LittleEndian", buffer, bufferStart, offset, size);
                else if (type == typeof(char))
                    code.Append(target).Append(" = (char)(")
                        .Append(GetReadLittleEndianExpression("ushort", "ReadUInt16LittleEndian", buffer, bufferStart, offset, size))
                        .AppendLine(");");
                else if (type == typeof(int))
                    EmitReadLittleEndianValue(code, target, "int", "ReadInt32LittleEndian", buffer, bufferStart, offset, size);
                else if (type == typeof(uint))
                    EmitReadLittleEndianValue(code, target, "uint", "ReadUInt32LittleEndian", buffer, bufferStart, offset, size);
                else if (type == typeof(long))
                    EmitReadLittleEndianValue(code, target, "long", "ReadInt64LittleEndian", buffer, bufferStart, offset, size);
                else if (type == typeof(ulong))
                    EmitReadLittleEndianValue(code, target, "ulong", "ReadUInt64LittleEndian", buffer, bufferStart, offset, size);
                else if (type == typeof(float))
                    code.Append(target).Append(" = global::System.BitConverter.Int32BitsToSingle(")
                        .Append(GetReadLittleEndianExpression("int", "ReadInt32LittleEndian", buffer, bufferStart, offset, size))
                        .AppendLine(");");
                else if (type == typeof(double))
                    code.Append(target).Append(" = global::System.BitConverter.Int64BitsToDouble(")
                        .Append(GetReadLittleEndianExpression("long", "ReadInt64LittleEndian", buffer, bufferStart, offset, size))
                        .AppendLine(");");
                else if (type == typeof(decimal))
                {
                    var lo = NewInlineVariable("decimalLo");
                    var mid = NewInlineVariable("decimalMid");
                    var hi = NewInlineVariable("decimalHi");
                    var flags = NewInlineVariable("decimalFlags");
                    code.Append("var ").Append(lo).Append(" = ")
                        .Append(GetReadLittleEndianExpression("int", "ReadInt32LittleEndian", buffer, bufferStart, offset, 4))
                        .AppendLine(";");
                    code.Append("var ").Append(mid).Append(" = ")
                        .Append(GetReadLittleEndianExpression("int", "ReadInt32LittleEndian", buffer, bufferStart, offset + 4, 4))
                        .AppendLine(";");
                    code.Append("var ").Append(hi).Append(" = ")
                        .Append(GetReadLittleEndianExpression("int", "ReadInt32LittleEndian", buffer, bufferStart, offset + 8, 4))
                        .AppendLine(";");
                    code.Append("var ").Append(flags).Append(" = ")
                        .Append(GetReadLittleEndianExpression("int", "ReadInt32LittleEndian", buffer, bufferStart, offset + 12, 4))
                        .AppendLine(";");
                    code.Append("if ((").Append(flags).AppendLine(" & 0x7F00FFFF) != 0) throw new global::System.IO.InvalidDataException(\"Invalid Decimal flags.\");");
                    var scale = NewInlineVariable("decimalScale");
                    code.Append("var ").Append(scale).Append(" = (byte)((")
                        .Append(flags).AppendLine(" >> 16) & 0xFF);");
                    code.Append("if (").Append(scale).AppendLine(" > 28) throw new global::System.IO.InvalidDataException(\"Invalid Decimal scale.\");");
                    code.Append(target).Append(" = new decimal(").Append(lo).Append(", ").Append(mid).Append(", ")
                        .Append(hi).Append(", (").Append(flags).Append(" & int.MinValue) != 0, ")
                        .Append(scale).AppendLine(");");
                }
                else if (type == typeof(Guid))
                    code.Append(target).Append(" = new global::System.Guid(").Append(slice).AppendLine(");");
                else if (type == typeof(DateTime))
                    code.Append(target).Append(" = global::System.DateTime.FromBinary(")
                        .Append(GetReadLittleEndianExpression("long", "ReadInt64LittleEndian", buffer, bufferStart, offset, size))
                        .AppendLine(");");
                else if (type == typeof(TimeSpan))
                    code.Append(target).Append(" = global::System.TimeSpan.FromTicks(")
                        .Append(GetReadLittleEndianExpression("long", "ReadInt64LittleEndian", buffer, bufferStart, offset, size))
                        .AppendLine(");");
                else if (type == typeof(DateTimeOffset))
                {
                    var ticks = NewInlineVariable("dateTimeOffsetTicks");
                    var offsetTicks = NewInlineVariable("dateTimeOffsetOffsetTicks");
                    code.Append("var ").Append(ticks).Append(" = ")
                        .Append(GetReadLittleEndianExpression("long", "ReadInt64LittleEndian", buffer, bufferStart, offset, 8))
                        .AppendLine(";");
                    code.Append("var ").Append(offsetTicks).Append(" = ")
                        .Append(GetReadLittleEndianExpression("long", "ReadInt64LittleEndian", buffer, bufferStart, offset + 8, 8))
                        .AppendLine(";");
                    code.Append(target).Append(" = new global::System.DateTimeOffset(").Append(ticks)
                        .Append(", global::System.TimeSpan.FromTicks(").Append(offsetTicks).AppendLine("));");
                }
                else
                    throw new NotSupportedException("Unsupported fixed scalar: " + type);
            }

            private static void EmitReadLittleEndianValue(
                StringBuilder code,
                string target,
                string storageType,
                string binaryMethod,
                string buffer,
                string bufferStart,
                int offset,
                int size)
            {
                code.Append(target).Append(" = ")
                    .Append(GetReadLittleEndianExpression(storageType, binaryMethod, buffer, bufferStart, offset, size))
                    .AppendLine(";");
            }

            private static string GetReadLittleEndianExpression(
                string storageType,
                string binaryMethod,
                string buffer,
                string bufferStart,
                int offset,
                int size)
            {
                return "global::System.BitConverter.IsLittleEndian ? " +
                    "global::System.Runtime.CompilerServices.Unsafe.ReadUnaligned<" + storageType +
                    ">(ref global::System.Runtime.CompilerServices.Unsafe.Add(ref " + bufferStart +
                    ", " + offset + ")) : global::System.Buffers.Binary.BinaryPrimitives." +
                    binaryMethod + "(" + buffer + ".Slice(" + offset + ", " + size + "))";
            }

            private void EmitEntryPoints(StringBuilder code)
            {
                var root = _plansByType[_rootType];
                var rootTypeName = GetTypeName(_rootType);

                code.AppendLine("public static void Serialize(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, T value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("Write_").Append(root.Id).AppendLine("(writer, value, trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static T Deserialize(byte[] data, int offset, global::System.Action<global::System.Type> trustToType, out int position)");
                code.AppendLine("{");
                code.AppendLine("var reader = new global::Monsajem_Incs.Serialization.Runtime.RuntimeReader(data, offset);");
                code.Append("var value = Read_").Append(root.Id).AppendLine("(reader, trustToType);");
                code.AppendLine("position = reader.Position;");
                code.AppendLine("return value;");
                code.AppendLine("}");

                code.AppendLine("public static void SerializeObject(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, T value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.AppendLine("Serialize(writer, value, trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static void SerializeObjectAdapter(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, object value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.AppendLine("Serialize(writer, (T)value, trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static global::Monsajem_Incs.Serialization.Runtime.RuntimeDeserializeResult DeserializeObject(byte[] data, int offset, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("var value = Deserialize(data, offset, trustToType, out var position);").AppendLine();
                code.AppendLine("return new global::Monsajem_Incs.Serialization.Runtime.RuntimeDeserializeResult(value, position);");
                code.AppendLine("}");

                code.AppendLine("public static void WriteBody(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, T instance, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("WriteBody_").Append(root.Id).Append("(writer, global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<T, ")
                    .Append(rootTypeName).AppendLine(">(instance), trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static void WriteBodyAdapter(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, object instance, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.AppendLine("WriteBody(writer, (T)instance, trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static T ReadNew(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, int referenceId, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                    .Append(rootTypeName).Append(", T>(ReadNewTyped_").Append(root.Id)
                    .AppendLine("(reader, referenceId, trustToType));");
                code.AppendLine("}");

                code.AppendLine("public static object ReadNewAdapter(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, int referenceId, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.AppendLine("return ReadNew(reader, referenceId, trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static T ReadValue(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("return ReadValueTyped_").Append(root.Id).AppendLine("(reader, trustToType);");
                code.AppendLine("}");

                code.AppendLine("public static object ReadValueAdapter(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.AppendLine("return ReadValue(reader, trustToType);");
                code.AppendLine("}");
            }

            private void EmitPlanMethods(StringBuilder code, TypePlan plan)
            {
                if (CanUseFixedScalarStruct(plan))
                    EmitFixedScalarStructMethods(code, plan);

                EmitWriteMethod(code, plan);
                EmitReadMethod(code, plan);
                EmitWriteBodyMethod(code, plan);
                EmitReadNewMethod(code, plan);
                EmitReadValueMethod(code, plan);
            }

            private void EmitWriteMethod(StringBuilder code, TypePlan plan)
            {
                var type = plan.Type;
                var typeName = GetTypeName(type);
                var generatedTypeName = GetPlanTypeName(plan);
                var parameterName = plan.Id == 0 ? "__source" : "value";

                code.AppendLine("[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]");
                code.Append("private static void Write_").Append(plan.Id)
                    .Append("(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, ")
                    .Append(generatedTypeName)
                    .Append(" ").Append(parameterName).AppendLine(", global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");

                if (plan.Id == 0)
                {
                    code.Append("ref ").Append(typeName)
                        .Append(" value = ref global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.Reinterpret<T, ")
                        .Append(typeName).AppendLine(">(ref __source);");
                }

                if (type == typeof(string))
                {
                    code.AppendLine("if (value == null) { writer.WriteNullReference(); return; }");
                    code.AppendLine("if (!writer.BeginReference(value)) return;");
                    code.AppendLine("writer.WriteString(value);");
                }
                else if (IsScalar(type))
                {
                    EmitWriteScalar(code, type, "value");
                }
                else if (type.IsEnum || Nullable.GetUnderlyingType(type) != null)
                {
                    EmitWriteInline(code, type, "value", new HashSet<Type>());
                }
                else if (type == typeof(object))
                {
                    // object is a dynamic boundary. T is closed with the requested
                    // root type; dynamic dispatch is used only for non-exact values.
                    if (plan.Id == 0)
                    {
                        code.AppendLine("if (__source is null) { writer.WriteNullReference(); return; }");
                        code.AppendLine("if (__source.GetType() != typeof(T))");
                        code.AppendLine("{");
                        code.AppendLine("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.WriteDynamic<T>(writer, __source, typeof(T), trustToType);");
                        code.AppendLine("return;");
                        code.AppendLine("}");
                        code.AppendLine("if (!writer.BeginReference(__source)) return;");
                        code.AppendLine("Core_SR(writer, __source, trustToType);");
                    }
                    else
                    {
                        code.AppendLine("if (value == null) { writer.WriteNullReference(); return; }");
                        code.AppendLine("if (value.GetType() != typeof(object))");
                        code.AppendLine("{");
                        code.AppendLine("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.WriteDynamic(writer, value, typeof(object), trustToType);");
                        code.AppendLine("return;");
                        code.AppendLine("}");
                        code.AppendLine("if (!writer.BeginReference(value)) return;");
                        EmitWriteStructBodyInline(code, plan, "value", new HashSet<Type>());
                    }
                }
                else if (type.IsInterface || type.IsAbstract)
                {
                    if (plan.Id == 0)
                        code.AppendLine("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.WriteDynamic<T>(writer, __source, typeof(T), trustToType);");
                    else
                        code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.WriteDynamic(writer, value, typeof(")
                            .Append(typeName).AppendLine("), trustToType);");
                }
                else if (type.IsValueType)
                {
                    if (plan.Id == 0)
                    {
                        if (FindSerializableInterface(type) == null &&
                            typeof(IWhenCanSerialize).IsAssignableFrom(type))
                        {
                            var canSerialize = NewInlineVariable("rootCanSerialize");
                            code.Append("var ").Append(canSerialize)
                                .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.CanSerialize(ref value);")
                                .AppendLine();
                            code.Append("writer.WriteBoolean(").Append(canSerialize).AppendLine(");");
                            code.Append("if (").Append(canSerialize).AppendLine(")");
                            code.AppendLine("{");
                            code.AppendLine("Core_SR(writer, __source, trustToType);");
                            code.AppendLine("}");
                        }
                        else
                        {
                            code.AppendLine("Core_SR(writer, __source, trustToType);");
                        }
                    }
                    else
                    {
                        EmitWriteStructBodyInline(code, plan, "value", new HashSet<Type>());
                    }
                }
                else
                {
                    code.AppendLine("if (value == null)");
                    code.AppendLine("{");
                    code.AppendLine("writer.WriteNullReference();");
                    code.AppendLine("return;");
                    code.AppendLine("}");

                    if (typeof(IWhenCanSerialize).IsAssignableFrom(type))
                    {
                        code.AppendLine("if (!((global::Monsajem_Incs.Serialization.IWhenCanSerialize)value).CanSerialize)");
                        code.AppendLine("{");
                        code.AppendLine("writer.WriteNullReference();");
                        code.AppendLine("return;");
                        code.AppendLine("}");
                    }

                    // The declared concrete type is authoritative here. No GetType()
                    // check or runtime codec lookup is performed; inheritance is
                    // intentionally handled only at object/interface boundaries.
                    code.AppendLine("if (!writer.BeginReference(value)) return;");

                    if (type.IsArray || IsList(type))
                    {
                        // Collection bodies have their own indexed loop and
                        // reference registration semantics.
                        code.Append("WriteBody_").Append(plan.Id).AppendLine("(writer, value, trustToType);");
                    }
                    else
                    {
                        // Reference tracking and lifecycle hooks stay outside Core_SR.
                        if (typeof(IPreSerialize).IsAssignableFrom(type))
                            code.AppendLine("((global::Monsajem_Incs.Serialization.IPreSerialize)value).PreSerialize();");

                        if (plan.Id == 0)
                            code.AppendLine("Core_SR(writer, __source, trustToType);");
                        else
                            EmitWriteStructBodyInline(code, plan, "value", new HashSet<Type>());
                    }
                }

                code.AppendLine("}");
            }

            private void EmitReadMethod(StringBuilder code, TypePlan plan)
            {
                var type = plan.Type;
                var typeName = GetTypeName(type);
                var generatedTypeName = GetPlanTypeName(plan);
                var isRoot = plan.Id == 0;

                code.AppendLine("[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]");
                code.Append("private static ").Append(generatedTypeName).Append(" Read_").Append(plan.Id)
                    .AppendLine("(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");

                if (type == typeof(string))
                {
                    code.AppendLine("var token = reader.ReadReferenceToken();");
                    code.AppendLine("switch (token.Kind)");
                    code.AppendLine("{");
                    code.AppendLine("case 0: return default;");
                    code.Append("case 1: return ");
                    if (isRoot)
                        code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).Append(", T>(");
                    code.Append("ReadNewTyped_").Append(plan.Id).Append("(reader, token.Id, trustToType)");
                    if (isRoot)
                        code.Append(")");
                    code.AppendLine(";");
                    code.Append("case 2: return reader.GetReference<").Append(isRoot ? "T" : "string").AppendLine(">(token.Id);");
                    code.AppendLine("default: throw new global::System.IO.InvalidDataException(\"Invalid string reference marker.\");");
                    code.AppendLine("}");
                }
                else if (IsScalar(type))
                {
                    if (isRoot)
                    {
                        code.Append("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).Append(", T>(").Append(GetReadScalarExpression(type)).AppendLine(");");
                    }
                    else
                        EmitReadScalar(code, type);
                }
                else if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    if (isRoot)
                    {
                        code.Append("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).Append(", T>((").Append(typeName).Append(")")
                            .Append(GetReadScalarExpression(underlying)).AppendLine(");");
                    }
                    else
                    {
                        code.Append("return (").Append(typeName).Append(")")
                            .Append(GetReadScalarExpression(underlying)).AppendLine(";");
                    }
                }
                else if (Nullable.GetUnderlyingType(type) != null)
                {
                    var inner = Nullable.GetUnderlyingType(type);
                    code.AppendLine("if (!reader.ReadBoolean()) return default;");
                    var value = NewInlineVariable("nullableValue");
                    code.Append("var ").Append(value).Append(" = default(")
                        .Append(GetTypeName(inner)).AppendLine(");");
                    EmitReadInline(code, inner, value, new HashSet<Type>());
                    if (isRoot)
                    {
                        code.Append("var __nullableResult = new ").Append(typeName).Append("(")
                            .Append(value).AppendLine(");");
                        code.Append("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).AppendLine(", T>(__nullableResult);");
                    }
                    else
                    {
                        code.Append("return new ").Append(typeName).Append("(")
                            .Append(value).AppendLine(");");
                    }
                }
                else if (type.IsValueType)
                {
                    var value = NewInlineVariable("rootValue");
                    code.Append("var ").Append(value).Append(" = default(")
                        .Append(generatedTypeName).AppendLine(");");

                    if (isRoot)
                    {
                        code.Append("ref ").Append(typeName)
                            .Append(" __typedValue = ref global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.Reinterpret<T, ")
                            .Append(typeName).Append(">(ref ").Append(value).AppendLine(");");
                        if (FindSerializableInterface(type) == null &&
                            typeof(IWhenCanSerialize).IsAssignableFrom(type))
                        {
                            var hasData = NewInlineVariable("rootHasData");
                            code.Append("var ").Append(hasData).AppendLine(" = reader.ReadBoolean();");
                            code.Append("if (").Append(hasData).AppendLine(")");
                            code.AppendLine("{");
                            code.Append("Core_DR(reader, ref ").Append(value).AppendLine(", trustToType);");
                            if (typeof(IAfterDeserialize).IsAssignableFrom(type))
                            {
                                code.AppendLine("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.AfterDeserialize(ref __typedValue);");
                            }
                            code.AppendLine("}");
                        }
                        else
                        {
                            code.Append("Core_DR(reader, ref ").Append(value).AppendLine(", trustToType);");
                            if (typeof(IAfterDeserialize).IsAssignableFrom(type))
                            {
                                code.AppendLine("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.AfterDeserialize(ref __typedValue);");
                            }
                        }
                    }
                    else
                    {
                        EmitReadInline(code, type, value, new HashSet<Type>());
                    }

                    code.Append("return ").Append(value).AppendLine(";");
                }
                else if (type == typeof(object))
                {
                    code.AppendLine("var token = reader.ReadReferenceToken();");
                    code.AppendLine("switch (token.Kind)");
                    code.AppendLine("{");
                    code.AppendLine("case 0: return default;");
                    code.Append("case 1: return ");
                    if (isRoot)
                        code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).Append(", T>(");
                    code.Append("ReadNewTyped_").Append(plan.Id).Append("(reader, token.Id, trustToType)");
                    if (isRoot)
                        code.Append(")");
                    code.AppendLine(";");
                    code.Append("case 2: return reader.GetReference<").Append(isRoot ? "T" : "object").AppendLine(">(token.Id);");
                    code.AppendLine("case 3:");
                    code.AppendLine("case 4:");
                    if (isRoot)
                        code.AppendLine("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReadDynamicAfterToken<T>(reader, token, typeof(T), trustToType);");
                    else
                        code.AppendLine("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReadDynamicAfterToken(reader, token, typeof(object), trustToType);");
                    code.AppendLine("default: throw new global::System.IO.InvalidDataException(\"Invalid object marker.\");");
                    code.AppendLine("}");
                }
                else if (type.IsInterface || type.IsAbstract)
                {
                    if (isRoot)
                        code.AppendLine("return global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReadDynamic<T>(reader, typeof(T), trustToType);");
                    else
                        code.Append("return (").Append(typeName)
                            .Append(")global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReadDynamic(reader, typeof(")
                            .Append(typeName).AppendLine("), trustToType);");
                }
                else
                {
                    code.AppendLine("var token = reader.ReadReferenceToken();");
                    code.AppendLine("switch (token.Kind)");
                    code.AppendLine("{");
                    code.AppendLine("case 0: return default;");
                    code.Append("case 1: return ");
                    if (isRoot)
                        code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).Append(", T>(");
                    code.Append("ReadNewTyped_").Append(plan.Id).Append("(reader, token.Id, trustToType)");
                    if (isRoot)
                        code.Append(")");
                    code.AppendLine(";");
                    code.Append("case 2: return reader.GetReference<").Append(isRoot ? "T" : typeName).AppendLine(">(token.Id);");
                    code.AppendLine("default: throw new global::System.IO.InvalidDataException(\"Invalid object marker.\");");
                    code.AppendLine("}");
                }

                code.AppendLine("}");
            }

            private void EmitWriteBodyMethod(StringBuilder code, TypePlan plan)
            {
                var type = plan.Type;
                var typeName = GetTypeName(type);

                code.AppendLine("[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]");
                code.Append("private static void WriteBody_").Append(plan.Id)
                    .Append("(global::Monsajem_Incs.Serialization.Runtime.RuntimeWriter writer, ")
                    .Append(typeName)
                    .AppendLine(" value, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");

                if (type == typeof(string))
                {
                    code.AppendLine("writer.WriteString(value);");
                }
                else if (IsScalar(type))
                {
                    EmitWriteScalar(code, type, "value");
                }
                else if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    EmitWriteInline(code, underlying, "(" + GetTypeName(underlying) + ")value", new HashSet<Type>());
                }
                else if (Nullable.GetUnderlyingType(type) != null)
                {
                    EmitWriteInline(code, type, "value", new HashSet<Type>());
                }
                else if (type.IsArray)
                {
                    var elementType = type.GetElementType();
                    code.AppendLine("writer.WriteLength(value.Length);");
                    if (elementType == typeof(byte))
                        code.AppendLine("writer.WriteRawBytes(value);");
                    else if (IsBulkArrayElement(elementType))
                    {
                        code.AppendLine("if (value.Length >= 32)");
                        code.AppendLine("{");
                        code.AppendLine("writer.WriteUnmanagedArray(value);");
                        code.AppendLine("}");
                        code.AppendLine("else");
                        code.AppendLine("{");
                        code.AppendLine("for (int i = 0; i < value.Length; i++)");
                        code.AppendLine("{");
                        var item = NewInlineVariable("arrayItem");
                        code.Append("var ").Append(item).AppendLine(" = value[i];");
                        EmitWriteInline(code, elementType, item, new HashSet<Type>());
                        code.AppendLine("}");
                        code.AppendLine("}");
                    }
                    else
                    {
                        code.AppendLine("for (int i = 0; i < value.Length; i++)");
                        code.AppendLine("{");
                        var item = NewInlineVariable("arrayItem");
                        code.Append("var ").Append(item).AppendLine(" = value[i];");
                        EmitWriteInline(code, elementType, item, new HashSet<Type>());
                        code.AppendLine("}");
                    }
                }
                else if (IsList(type))
                {
                    var elementType = type.GetGenericArguments()[0];
                    code.AppendLine("writer.WriteLength(value.Count);");
                    code.AppendLine("for (int i = 0; i < value.Count; i++)");
                    code.AppendLine("{");
                    var item = NewInlineVariable("listItem");
                    code.Append("var ").Append(item).AppendLine(" = value[i];");
                    EmitWriteInline(code, elementType, item, new HashSet<Type>());
                    code.AppendLine("}");
                }
                else if (type.IsInterface || type.IsAbstract)
                {
                    code.AppendLine("throw new global::System.InvalidOperationException(\"An abstract type has no object body.\");");
                }
                else
                {
                    if (!type.IsValueType && typeof(IPreSerialize).IsAssignableFrom(type))
                        code.AppendLine("((global::Monsajem_Incs.Serialization.IPreSerialize)value).PreSerialize();");

                    if (plan.Id == 0 && type.IsClass)
                    {
                        code.Append("Core_SR(writer, global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                            .Append(typeName).AppendLine(", T>(value), trustToType);");
                    }
                    else
                    {
                        EmitWriteStructBodyInline(code, plan, "value", new HashSet<Type>());
                    }
                }

                code.AppendLine("}");
            }

            private void EmitReadNewMethod(StringBuilder code, TypePlan plan)
            {
                var type = plan.Type;
                var typeName = GetTypeName(type);

                code.Append("private static ").Append(typeName).Append(" ReadNewTyped_").Append(plan.Id)
                    .AppendLine("(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, int referenceId, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");

                if (type == typeof(string))
                {
                    code.AppendLine("var value = reader.ReadString();");
                    code.AppendLine("if (value == null) throw new global::System.IO.InvalidDataException(\"Null string used as a reference definition.\");");
                    code.AppendLine("reader.RegisterReference(referenceId, value);");
                    code.AppendLine("return value;");
                }
                else if (type.IsArray)
                {
                    var elementType = type.GetElementType();
                    code.AppendLine("var length = reader.ReadLength();");
                    code.Append("var value = new ").Append(GetTypeName(elementType)).AppendLine("[length];");
                    code.AppendLine("reader.RegisterReference(referenceId, value);");
                    if (elementType == typeof(byte))
                        code.AppendLine("reader.ReadRawBytes(value);");
                    else if (IsBulkArrayElement(elementType))
                        code.AppendLine("reader.ReadUnmanagedArray(value);");
                    else
                    {
                        code.AppendLine("for (int i = 0; i < length; i++)");
                        code.AppendLine("{");
                        var item = NewInlineVariable("arrayItem");
                        code.Append("var ").Append(item).Append(" = default(").Append(GetTypeName(elementType)).AppendLine(");");
                        EmitReadInline(code, elementType, item, new HashSet<Type>());
                        code.Append("value[i] = ").Append(item).AppendLine(";");
                        code.AppendLine("}");
                    }
                    code.AppendLine("return value;");
                }
                else if (IsList(type))
                {
                    var elementType = type.GetGenericArguments()[0];
                    code.AppendLine("var length = reader.ReadLength();");
                    code.Append("var value = new ").Append(typeName).AppendLine("(length);");
                    code.AppendLine("reader.RegisterReference(referenceId, value);");
                    code.AppendLine("for (int i = 0; i < length; i++)");
                    code.AppendLine("{");
                    var item = NewInlineVariable("listItem");
                    code.Append("var ").Append(item).Append(" = default(").Append(GetTypeName(elementType)).AppendLine(");");
                    EmitReadInline(code, elementType, item, new HashSet<Type>());
                    code.Append("value.Add(").Append(item).AppendLine(");");
                    code.AppendLine("}");
                    code.AppendLine("return value;");
                }
                else if (type.IsClass && !type.IsAbstract)
                {
                    code.Append("var instance = global::Monsajem_Incs.Serialization.Runtime.RuntimeObjectFactory.Create<")
                        .Append(typeName).AppendLine(">();");
                    code.AppendLine("reader.RegisterReference(referenceId, instance);");

                    // Known class fields are read directly in ReadNew_N after
                    // registration, so cycles can resolve without a ReadBody_N call.
                    if (plan.Id == 0)
                    {
                        code.Append("ref T __genericInstance = ref global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.Reinterpret<")
                            .Append(typeName).AppendLine(", T>(ref instance);");
                        code.AppendLine("Core_DR(reader, ref __genericInstance, trustToType);");
                    }
                    else
                    {
                        var serializable = FindSerializableInterface(type);
                        if (serializable != null)
                        {
                            var dataType = serializable.GetGenericArguments()[0];
                            var data = NewInlineVariable("serializableData");
                            code.Append("var ").Append(data).Append(" = default(")
                                .Append(GetTypeName(dataType)).AppendLine(");");
                            EmitReadInline(code, dataType, data, new HashSet<Type>());
                            code.Append("((").Append(GetTypeName(serializable)).Append(")instance).SetData(")
                                .Append(data).AppendLine(");");
                        }
                        else
                        {
                            EmitReadFieldsInline(code, plan, "instance", new HashSet<Type>());
                        }
                    }

                    if (typeof(IAfterDeserialize).IsAssignableFrom(type))
                        code.AppendLine("((global::Monsajem_Incs.Serialization.IAfterDeserialize)instance).AfterDeserialize();");

                    code.AppendLine("return instance;");
                }
                else
                {
                    code.AppendLine("throw new global::System.IO.InvalidDataException(\"This type cannot be read as a reference definition.\");");
                }

                code.AppendLine("}");

                // Type-erased adapter is used only after runtime polymorphic dispatch
                // has discovered a concrete Type.
                code.Append("private static object ReadNew_").Append(plan.Id)
                    .AppendLine("(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, int referenceId, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("return ReadNewTyped_").Append(plan.Id).AppendLine("(reader, referenceId, trustToType);");
                code.AppendLine("}");
            }

            private void EmitReadValueMethod(StringBuilder code, TypePlan plan)
            {
                var generatedTypeName = GetPlanTypeName(plan);

                code.Append("private static ").Append(generatedTypeName).Append(" ReadValueTyped_").Append(plan.Id)
                    .AppendLine("(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("return Read_").Append(plan.Id).AppendLine("(reader, trustToType);");
                code.AppendLine("}");

                // Boxing is confined to the type-erased runtime polymorphic boundary.
                code.Append("private static object ReadValue_").Append(plan.Id)
                    .AppendLine("(global::Monsajem_Incs.Serialization.Runtime.RuntimeReader reader, global::System.Action<global::System.Type> trustToType)");
                code.AppendLine("{");
                code.Append("return ReadValueTyped_").Append(plan.Id).AppendLine("(reader, trustToType);");
                code.AppendLine("}");
            }

            private int _inlineVariableIndex;

            private string NewInlineVariable(string purpose) =>
                "__" + purpose + "_" + (_inlineVariableIndex++).ToString(global::System.Globalization.CultureInfo.InvariantCulture);

            private string GetFieldReadExpression(TypePlan owner, FieldPlan field, string instance)
            {
                if (!field.Field.IsPublic)
                {
                    return owner.Type.IsValueType
                        ? "__getref_" + field.Index + "(ref " + instance + ")"
                        : "__get_" + field.Index + "(" + instance + ")";
                }

                if (owner.Type.IsValueType)
                    return instance + "." + Identifier(field.Field.Name);

                // Only declared fields are in the plan, so the owner and declaring
                // types are identical. Access the field directly without a cast.
                return instance + "." + Identifier(field.Field.Name);
            }

            private void EmitWriteStructBodyInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                var serializable = FindSerializableInterface(plan.Type);
                if (serializable != null)
                {
                    var dataType = serializable.GetGenericArguments()[0];
                    var data = NewInlineVariable("serializableData");
                    if (plan.Type.IsValueType)
                    {
                        code.Append("var ").Append(data)
                            .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.GetData<")
                            .Append(GetTypeName(plan.Type)).Append(", ").Append(GetTypeName(dataType))
                            .Append(">(ref ").Append(instance).AppendLine(");");
                    }
                    else
                    {
                        code.Append("var ").Append(data).Append(" = ((")
                            .Append(GetTypeName(serializable)).Append(")").Append(instance)
                            .AppendLine(").GetData();");
                    }
                    EmitWriteInline(code, dataType, data, inlineStack);
                    return;
                }

                if (plan.Type.IsValueType && CanUseFixedScalarStruct(plan))
                {
                    EmitFixedScalarStructWriteToWriter(code, plan, instance);
                    return;
                }

                if (plan.Type.IsValueType && typeof(IWhenCanSerialize).IsAssignableFrom(plan.Type))
                {
                    var canSerialize = NewInlineVariable("canSerialize");
                    code.Append("var ").Append(canSerialize)
                        .Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.CanSerialize(ref ")
                        .Append(instance).AppendLine(");");
                    code.Append("writer.WriteBoolean(").Append(canSerialize).AppendLine(");");
                    code.Append("if (").Append(canSerialize).AppendLine(")");
                    code.AppendLine("{");
                    EmitWriteFieldsInline(code, plan, instance, inlineStack);
                    code.AppendLine("}");
                }
                else
                {
                    EmitWriteFieldsInline(code, plan, instance, inlineStack);
                }
            }

            private void EmitWriteFieldsInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                foreach (var field in plan.Fields)
                {
                    var local = NewInlineVariable("field");
                    code.Append("var ").Append(local).Append(" = ")
                        .Append(GetFieldReadExpression(plan, field, instance)).AppendLine(";");
                    EmitWriteInline(code, field.Field.FieldType, local, inlineStack);
                }
            }

            /// <summary>
            /// Emits small value operations directly into the current generated
            /// method. Reference types retain a call boundary because they need
            /// reference tracking and may recurse through cyclic graphs.
            /// </summary>
            private void EmitWriteInline(
                StringBuilder code,
                Type type,
                string value,
                HashSet<Type> inlineStack)
            {
                if (IsScalar(type))
                {
                    EmitWriteScalar(code, type, value);
                    return;
                }

                if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    EmitWriteInline(code, underlying, "(" + GetTypeName(underlying) + ")(" + value + ")", inlineStack);
                    return;
                }

                var nullableType = Nullable.GetUnderlyingType(type);
                if (nullableType != null)
                {
                    code.Append("writer.WriteBoolean(").Append(value).AppendLine(".HasValue);");
                    code.Append("if (").Append(value).AppendLine(".HasValue)");
                    code.AppendLine("{");
                    var inner = NewInlineVariable("nullableValue");
                    code.Append("var ").Append(inner).Append(" = ").Append(value).AppendLine(".Value;");
                    EmitWriteInline(code, nullableType, inner, inlineStack);
                    code.AppendLine("}");
                    return;
                }

                if (type.IsValueType)
                {
                    if (!_plansByType.TryGetValue(type, out var plan) || !inlineStack.Add(type))
                    {
                        if (!_plansByType.TryGetValue(type, out plan))
                            throw new NotSupportedException("Missing generated plan for value type: " + type);
                        code.Append("Write_").Append(plan.Id).Append("(writer, ").Append(value).AppendLine(", trustToType);");
                        return;
                    }

                    try
                    {
                        EmitWriteStructBodyInline(code, plan, value, inlineStack);
                    }
                    finally
                    {
                        inlineStack.Remove(type);
                    }
                    return;
                }

                var referencePlan = _plansByType[type];
                if (referencePlan.Id == 0)
                {
                    code.Append("Write_0(writer, global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<")
                        .Append(GetTypeName(_rootType)).Append(", T>(").Append(value).AppendLine("), trustToType);");
                }
                else
                {
                    code.Append("Write_").Append(referencePlan.Id)
                        .Append("(writer, ").Append(value).AppendLine(", trustToType);");
                }
            }

            private void EmitReadInline(
                StringBuilder code,
                Type type,
                string target,
                HashSet<Type> inlineStack)
            {
                if (IsScalar(type))
                {
                    code.Append(target).Append(" = ").Append(GetReadScalarExpression(type)).AppendLine(";");
                    return;
                }

                if (type.IsEnum)
                {
                    var underlying = Enum.GetUnderlyingType(type);
                    code.Append(target).Append(" = (").Append(GetTypeName(type)).Append(")")
                        .Append(GetReadScalarExpression(underlying)).AppendLine(";");
                    return;
                }

                var nullableType = Nullable.GetUnderlyingType(type);
                if (nullableType != null)
                {
                    var inner = NewInlineVariable("nullableValue");
                    code.AppendLine("if (reader.ReadBoolean())");
                    code.AppendLine("{");
                    code.Append("var ").Append(inner).Append(" = default(")
                        .Append(GetTypeName(nullableType)).AppendLine(");");
                    EmitReadInline(code, nullableType, inner, inlineStack);
                    code.Append(target).Append(" = new ").Append(GetTypeName(type))
                        .Append("(").Append(inner).AppendLine(");");
                    code.AppendLine("}");
                    code.AppendLine("else");
                    code.AppendLine("{");
                    code.Append(target).AppendLine(" = default;");
                    code.AppendLine("}");
                    return;
                }

                if (type.IsValueType)
                {
                    if (!_plansByType.TryGetValue(type, out var plan) || !inlineStack.Add(type))
                    {
                        if (!_plansByType.TryGetValue(type, out plan))
                            throw new NotSupportedException("Missing generated plan for value type: " + type);
                        code.Append(target).Append(" = Read_").Append(plan.Id)
                            .AppendLine("(reader, trustToType);");
                        return;
                    }

                    try
                    {
                        code.Append(target).Append(" = default(").Append(GetTypeName(type)).AppendLine(");");
                        var serializable = FindSerializableInterface(type);
                        if (serializable != null)
                        {
                            var dataType = serializable.GetGenericArguments()[0];
                            var data = NewInlineVariable("serializableData");
                            code.Append("var ").Append(data).Append(" = default(")
                                .Append(GetTypeName(dataType)).AppendLine(");");
                            EmitReadInline(code, dataType, data, inlineStack);
                            code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.SetData(ref ")
                                .Append(target).Append(", ").Append(data).AppendLine(");");
                        }
                        else if (CanUseFixedScalarStruct(_plansByType[type]))
                        {
                            EmitFixedScalarStructReadFromReader(code, _plansByType[type], target);
                        }
                        else if (typeof(IWhenCanSerialize).IsAssignableFrom(type))
                        {
                            var hasData = NewInlineVariable("hasData");
                            code.Append("var ").Append(hasData).AppendLine(" = reader.ReadBoolean();");
                            code.Append("if (").Append(hasData).AppendLine(")");
                            code.AppendLine("{");
                            EmitReadFieldsInline(code, plan, target, inlineStack);
                            if (typeof(IAfterDeserialize).IsAssignableFrom(type))
                            {
                                code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.AfterDeserialize(ref ")
                                    .Append(target).AppendLine(");");
                            }
                            code.AppendLine("}");
                            return;
                        }
                        else
                        {
                            EmitReadFieldsInline(code, plan, target, inlineStack);
                        }

                        if (typeof(IAfterDeserialize).IsAssignableFrom(type))
                        {
                            code.Append("global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.AfterDeserialize(ref ")
                                .Append(target).AppendLine(");");
                        }
                    }
                    finally
                    {
                        inlineStack.Remove(type);
                    }
                    return;
                }

                var referencePlan = _plansByType[type];
                if (referencePlan.Id == 0)
                {
                    code.Append(target).Append(" = global::Monsajem_Incs.Serialization.Runtime.RuntimeSerializationRuntime.ReinterpretValue<T, ")
                        .Append(GetTypeName(_rootType)).Append(">(Read_0(reader, trustToType));").AppendLine();
                }
                else
                {
                    code.Append(target).Append(" = Read_").Append(referencePlan.Id)
                        .AppendLine("(reader, trustToType);");
                }
            }

            private void EmitReadFieldsInline(
                StringBuilder code,
                TypePlan plan,
                string instance,
                HashSet<Type> inlineStack)
            {
                foreach (var field in plan.Fields)
                {
                    var local = NewInlineVariable("field");
                    code.Append("var ").Append(local).Append(" = default(")
                        .Append(GetTypeName(field.Field.FieldType)).AppendLine(");");
                    EmitReadInline(code, field.Field.FieldType, local, inlineStack);
                    EmitReadFieldAssignment(code, plan, field, instance, local);
                }
            }

            private void EmitReadFieldAssignment(
                StringBuilder code,
                TypePlan owner,
                FieldPlan field,
                string instance,
                string value)
            {
                var memberName = Identifier(field.Field.Name);
                if (owner.Type.IsValueType)
                {
                    if (field.Field.IsPublic && !field.Field.IsInitOnly)
                    {
                        code.Append(instance).Append(".").Append(memberName).Append(" = ").Append(value).AppendLine(";");
                    }
                    else if (field.Field.IsInitOnly)
                    {
                        var boxed = NewInlineVariable("boxedStruct");
                        code.Append("var ").Append(boxed).Append(" = (object)").Append(instance).AppendLine(";");
                        code.Append("__set_").Append(field.Index).Append("(").Append(boxed).Append(", ")
                            .Append(value).AppendLine(");");
                        code.Append(instance).Append(" = (").Append(GetTypeName(owner.Type)).Append(")")
                            .Append(boxed).AppendLine(";");
                    }
                    else
                    {
                        code.Append("__setref_").Append(field.Index).Append("(ref ")
                            .Append(instance).Append(", ").Append(value).AppendLine(");");
                    }
                }
                else if (field.Field.IsPublic && !field.Field.IsInitOnly)
                {
                    code.Append(instance).Append(".").Append(memberName).Append(" = ")
                        .Append(value).AppendLine(";");
                }
                else
                {
                    code.Append("__set_").Append(field.Index).Append("(")
                        .Append(instance).Append(", ").Append(value).AppendLine(");");
                }
            }

            private static string GetReadScalarExpression(Type type)
            {
                var method = type == typeof(bool) ? "ReadBoolean" :
                    type == typeof(byte) || type == typeof(sbyte) ? "ReadByte" :
                    type == typeof(short) ? "ReadInt16" :
                    type == typeof(ushort) || type == typeof(char) ? "ReadUInt16" :
                    type == typeof(int) ? "ReadInt32" :
                    type == typeof(uint) ? "ReadUInt32" :
                    type == typeof(long) ? "ReadInt64" :
                    type == typeof(ulong) ? "ReadUInt64" :
                    type == typeof(float) ? "ReadSingle" :
                    type == typeof(double) ? "ReadDouble" :
                    type == typeof(decimal) ? "ReadDecimal" :
                    type == typeof(Guid) ? "ReadGuid" :
                    type == typeof(DateTime) ? "ReadDateTime" :
                    type == typeof(TimeSpan) ? "ReadTimeSpan" :
                    type == typeof(DateTimeOffset) ? "ReadDateTimeOffset" :
                    throw new NotSupportedException("Unsupported scalar: " + type);

                if (type == typeof(sbyte))
                    return "unchecked((sbyte)reader.ReadByte())";
                if (type == typeof(char))
                    return "(char)reader.ReadUInt16()";
                return "reader." + method + "()";
            }

            private static void EmitWriteScalar(StringBuilder code, Type type, string value)
            {
                var method = type == typeof(bool) ? "WriteBoolean" :
                    type == typeof(byte) ? "WriteByte" :
                    type == typeof(sbyte) ? "WriteByte" :
                    type == typeof(short) ? "WriteInt16" :
                    type == typeof(ushort) || type == typeof(char) ? "WriteUInt16" :
                    type == typeof(int) ? "WriteInt32" :
                    type == typeof(uint) ? "WriteUInt32" :
                    type == typeof(long) ? "WriteInt64" :
                    type == typeof(ulong) ? "WriteUInt64" :
                    type == typeof(float) ? "WriteSingle" :
                    type == typeof(double) ? "WriteDouble" :
                    type == typeof(decimal) ? "WriteDecimal" :
                    type == typeof(Guid) ? "WriteGuid" :
                    type == typeof(DateTime) ? "WriteDateTime" :
                    type == typeof(TimeSpan) ? "WriteTimeSpan" :
                    type == typeof(DateTimeOffset) ? "WriteDateTimeOffset" :
                    throw new NotSupportedException("Unsupported scalar: " + type);

                if (type == typeof(sbyte))
                    code.Append("writer.").Append(method).Append("(unchecked((byte)").Append(value).AppendLine("));");
                else if (type == typeof(char))
                    code.Append("writer.").Append(method).Append("((ushort)").Append(value).AppendLine(");");
                else
                    code.Append("writer.").Append(method).Append("(").Append(value).AppendLine(");");
            }

            private static void EmitReadScalar(StringBuilder code, Type type)
            {
                var method = type == typeof(bool) ? "ReadBoolean" :
                    type == typeof(byte) || type == typeof(sbyte) ? "ReadByte" :
                    type == typeof(short) ? "ReadInt16" :
                    type == typeof(ushort) || type == typeof(char) ? "ReadUInt16" :
                    type == typeof(int) ? "ReadInt32" :
                    type == typeof(uint) ? "ReadUInt32" :
                    type == typeof(long) ? "ReadInt64" :
                    type == typeof(ulong) ? "ReadUInt64" :
                    type == typeof(float) ? "ReadSingle" :
                    type == typeof(double) ? "ReadDouble" :
                    type == typeof(decimal) ? "ReadDecimal" :
                    type == typeof(Guid) ? "ReadGuid" :
                    type == typeof(DateTime) ? "ReadDateTime" :
                    type == typeof(TimeSpan) ? "ReadTimeSpan" :
                    type == typeof(DateTimeOffset) ? "ReadDateTimeOffset" :
                    throw new NotSupportedException("Unsupported scalar: " + type);

                if (type == typeof(sbyte))
                    code.AppendLine("return unchecked((sbyte)reader.ReadByte());");
                else if (type == typeof(char))
                    code.AppendLine("return (char)reader.ReadUInt16();");
                else
                    code.Append("return reader.").Append(method).AppendLine("();");
            }

            private sealed class TypePlan
            {
                public TypePlan(Type type, int id)
                {
                    Type = type;
                    Id = id;
                }

                public Type Type { get; }
                public int Id { get; }
                public Type SerializableDataType { get; set; }
                public List<FieldPlan> Fields { get; } = new List<FieldPlan>();
            }

            private sealed class FieldPlan
            {
                public FieldPlan(int index, FieldInfo field, Type ownerType)
                {
                    Index = index;
                    Field = field;
                    OwnerType = ownerType;
                }

                public int Index { get; }
                public FieldInfo Field { get; }
                public Type OwnerType { get; }
            }
        }
    }
}
