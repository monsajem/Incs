# Common helpers

This folder contains common types shared by multiple framework modules. The current source includes ValueHolder<T> and a placeholder OneOfTypes<T1,T2> declaration.

## ValueHolder<T>

ValueHolder<T> wraps a value and exposes a HaveValue flag that becomes true after the Value property is assigned. It also defines implicit conversion to and from T and operator overloads that forward common arithmetic and comparison operations through dynamic binding.

    using Monsajem_Incs;

    ValueHolder<int> count = 10;

    Console.WriteLine(count.HaveValue); // true
    Console.WriteLine(count.Value);     // 10

    dynamic next = count + 1;
    Console.WriteLine(next);            // 11

    int rawValue = count;
    Console.WriteLine(rawValue);        // 10

The implicit conversion from T sets Value and therefore HaveValue. A newly constructed ValueHolder<T> has HaveValue == false until its Value is assigned.

## Use cases

- Representing a value whose assignment state is meaningful separately from its default(T) value.
- Passing a typed wrapper through APIs that expect ValueHolder<T> while retaining convenient conversions.
- Using the wrapper's arithmetic/comparison operators in code that already works with dynamic operations.

## Performance and correctness notes

- The arithmetic operators return dynamic values, so the C# runtime binder may be involved. Do not assume these operations have the same performance as direct arithmetic on T.
- ValueHolder<T> is a mutable reference type. Two references to the same instance observe the same Value.
- The current implementation's conversion to T returns Value directly; it does not use HaveValue to reject an unassigned instance. Check HaveValue before interpreting default(T) as an intentionally assigned value.
- OneOfTypes<T1,T2> is currently an empty type declaration. It does not yet expose constructors, a discriminator, or value accessors and should not be used as a functional discriminated union.
