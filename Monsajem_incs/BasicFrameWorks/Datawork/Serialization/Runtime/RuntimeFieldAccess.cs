using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Monsajem_Incs.Serialization.Runtime
{
    public delegate TField RuntimeFieldRefGetter<TOwner, TField>(ref TOwner instance);
    public delegate void RuntimeFieldRefSetter<TOwner, TField>(ref TOwner instance, TField value);

    /// <summary>
    /// Creates strongly typed field accessors once, during serializer compilation.
    /// The generated serializer calls these cached delegates instead of using
    /// FieldInfo.GetValue/SetValue for every field access.
    /// </summary>
    public static class RuntimeFieldAccess
    {
        public static Func<object, TField> CreateGetter<TField>(
            Type ownerType,
            string fieldName,
            string declaringTypeName)
        {
            var field = FindField(ownerType, fieldName, declaringTypeName);
            if (field.FieldType != typeof(TField))
                throw new InvalidOperationException("Generated field type no longer matches runtime metadata.");

            var method = new DynamicMethod(
                "RuntimeFieldGet_" + field.Name,
                typeof(TField),
                new[] { typeof(object) },
                typeof(RuntimeFieldAccess).Module,
                true);

            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            EmitOwnerCast(il, field.DeclaringType);
            il.Emit(OpCodes.Ldfld, field);
            il.Emit(OpCodes.Ret);

            return (Func<object, TField>)method.CreateDelegate(typeof(Func<object, TField>));
        }

        public static Action<object, TField> CreateSetter<TField>(
            Type ownerType,
            string fieldName,
            string declaringTypeName)
        {
            var field = FindField(ownerType, fieldName, declaringTypeName);
            if (field.FieldType != typeof(TField))
                throw new InvalidOperationException("Generated field type no longer matches runtime metadata.");

            // Reflection is retained only for readonly instance fields. Normal fields
            // use a generated, typed setter and avoid boxing the assigned value.
            if (field.IsInitOnly)
                return (instance, value) => field.SetValue(instance, value);

            var method = new DynamicMethod(
                "RuntimeFieldSet_" + field.Name,
                typeof(void),
                new[] { typeof(object), typeof(TField) },
                typeof(RuntimeFieldAccess).Module,
                true);

            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            EmitOwnerCast(il, field.DeclaringType);
            il.Emit(OpCodes.Ldarg_1);

            if (field.FieldType.IsValueType)
                il.Emit(OpCodes.Unbox_Any, field.FieldType);
            else
                il.Emit(OpCodes.Castclass, field.FieldType);

            il.Emit(OpCodes.Stfld, field);
            il.Emit(OpCodes.Ret);

            return (Action<object, TField>)method.CreateDelegate(typeof(Action<object, TField>));
        }

        /// <summary>
        /// Creates a typed class-field getter. Unlike the object-based overload,
        /// it does not need to cast the owner on every field access.
        /// </summary>
        public static Func<TOwner, TField> CreateGetter<TOwner, TField>(
            string fieldName,
            string declaringTypeName)
            where TOwner : class
        {
            var field = FindField(typeof(TOwner), fieldName, declaringTypeName);
            if (field.FieldType != typeof(TField))
                throw new InvalidOperationException("Generated field type no longer matches runtime metadata.");

            var method = new DynamicMethod(
                "RuntimeFieldGet_" + field.Name,
                typeof(TField),
                new[] { typeof(TOwner) },
                typeof(RuntimeFieldAccess).Module,
                true);

            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            EmitOwnerCast(il, field.DeclaringType);
            il.Emit(OpCodes.Ldfld, field);
            il.Emit(OpCodes.Ret);

            return (Func<TOwner, TField>)method.CreateDelegate(typeof(Func<TOwner, TField>));
        }

        /// <summary>
        /// Creates a typed class-field setter. The field assignment is performed
        /// directly by generated IL, without reflection or value boxing.
        /// </summary>
        public static Action<TOwner, TField> CreateSetter<TOwner, TField>(
            string fieldName,
            string declaringTypeName)
            where TOwner : class
        {
            var field = FindField(typeof(TOwner), fieldName, declaringTypeName);
            if (field.FieldType != typeof(TField))
                throw new InvalidOperationException("Generated field type no longer matches runtime metadata.");

            if (field.IsInitOnly)
                return (instance, value) => field.SetValue(instance, value);

            var method = new DynamicMethod(
                "RuntimeFieldSet_" + field.Name,
                typeof(void),
                new[] { typeof(TOwner), typeof(TField) },
                typeof(RuntimeFieldAccess).Module,
                true);

            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            EmitOwnerCast(il, field.DeclaringType);
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Stfld, field);
            il.Emit(OpCodes.Ret);

            return (Action<TOwner, TField>)method.CreateDelegate(typeof(Action<TOwner, TField>));
        }

        /// <summary>
        /// Creates a by-reference getter for a struct field. The owner stays
        /// unboxed while its field is read.
        /// </summary>
        public static RuntimeFieldRefGetter<TOwner, TField> CreateRefGetter<TOwner, TField>(
            string fieldName,
            string declaringTypeName)
            where TOwner : struct
        {
            var field = FindField(typeof(TOwner), fieldName, declaringTypeName);
            if (field.FieldType != typeof(TField))
                throw new InvalidOperationException("Generated field type no longer matches runtime metadata.");

            var method = new DynamicMethod(
                "RuntimeFieldRefGet_" + field.Name,
                typeof(TField),
                new[] { typeof(TOwner).MakeByRefType() },
                typeof(RuntimeFieldAccess).Module,
                true);

            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldfld, field);
            il.Emit(OpCodes.Ret);

            return (RuntimeFieldRefGetter<TOwner, TField>)method.CreateDelegate(
                typeof(RuntimeFieldRefGetter<TOwner, TField>));
        }

        /// <summary>
        /// Creates a by-reference setter for a mutable struct field. The owner
        /// remains unboxed and is updated in place.
        /// </summary>
        public static RuntimeFieldRefSetter<TOwner, TField> CreateRefSetter<TOwner, TField>(
            string fieldName,
            string declaringTypeName)
            where TOwner : struct
        {
            var field = FindField(typeof(TOwner), fieldName, declaringTypeName);
            if (field.FieldType != typeof(TField))
                throw new InvalidOperationException("Generated field type no longer matches runtime metadata.");
            if (field.IsInitOnly)
                throw new InvalidOperationException("Readonly struct fields require the reflection setter path.");

            var method = new DynamicMethod(
                "RuntimeFieldRefSet_" + field.Name,
                typeof(void),
                new[] { typeof(TOwner).MakeByRefType(), typeof(TField) },
                typeof(RuntimeFieldAccess).Module,
                true);

            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Stfld, field);
            il.Emit(OpCodes.Ret);

            return (RuntimeFieldRefSetter<TOwner, TField>)method.CreateDelegate(
                typeof(RuntimeFieldRefSetter<TOwner, TField>));
        }

        private static void EmitOwnerCast(ILGenerator il, Type declaringType)
        {
            if (declaringType.IsValueType)
                il.Emit(OpCodes.Unbox, declaringType);
            else
                il.Emit(OpCodes.Castclass, declaringType);
        }

        private static FieldInfo FindField(Type ownerType, string fieldName, string declaringTypeName)
        {
            for (var current = ownerType; current != null; current = current.BaseType)
            {
                var fields = current.GetFields(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly);

                foreach (var field in fields)
                {
                    if (field.Name == fieldName &&
                        string.Equals(field.DeclaringType.AssemblyQualifiedName, declaringTypeName, StringComparison.Ordinal))
                    {
                        if (field.IsStatic || field.IsLiteral)
                            throw new InvalidOperationException("Static and literal fields cannot be serialized.");

                        return field;
                    }
                }
            }

            throw new MissingFieldException(ownerType.FullName, fieldName);
        }
    }

    public static class RuntimeObjectFactory
    {
        /// <summary>
        /// Creates an instance of a statically known reference type without
        /// routing the generated read path through an object-returning factory.
        /// </summary>
        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static T Create<T>() where T : class
        {
            if (typeof(T) == typeof(object))
                return (T)(object)new object();

            return (T)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(T));
        }

        // Compatibility overload for callers that only know the type at runtime.
        public static object Create(Type type)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            if (type == typeof(object))
                return new object();

            if (type.IsValueType)
                return Activator.CreateInstance(type);

            if (type.IsAbstract || type.IsInterface)
                throw new InvalidOperationException("An abstract type cannot be instantiated directly.");

            return System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type);
        }
    }
}
