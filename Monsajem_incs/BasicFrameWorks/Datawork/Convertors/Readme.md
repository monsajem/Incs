# ConvertorFromTo

## Purpose

The Convertors module provides a central registry for application-defined conversions between .NET types. Register each conversion once, then reuse it through generic conversion methods or extension methods.

The public API is in the Monsajem_Incs.Convertors namespace and is exposed by the static ConvertorFromTo class.

## Register and use a conversion

    using Monsajem_Incs.Convertors;
    using System.Globalization;

    ConvertorFromTo.RegisterConvertor<string, int>(
        value => int.Parse(value, CultureInfo.InvariantCulture));

    ConvertorFromTo.RegisterConvertor<int, string>(
        value => value.ToString(CultureInfo.InvariantCulture));

    string input = "456";
    int number = input.Convert<int>();
    string output = number.Convert<string>();

    Console.WriteLine(number); // 456
    Console.WriteLine(output); // 456

The generic conversion extension is useful when the input variable already has a known source type. You can also call the generic method directly:

    int number2 = ConvertorFromTo.Convert<string, int>("789");

## Runtime type conversion

When the source or destination type is only known at runtime, use the Type-based overloads:

    Type sourceType = typeof(string);
    Type targetType = typeof(int);

    object result = ConvertorFromTo.Convert("123", sourceType, targetType);

    object boxed = "321";
    object result2 = ConvertorFromTo.Convert(boxed, typeof(int));

The API also exposes GetConvertor(fromType, toType), which returns a cached object-to-object converter delegate. This is useful when a conversion is performed repeatedly after its types have been discovered dynamically.

## Generic source types

For conversions that apply to constructed generic source types, the module provides a registration overload that accepts a generic type definition (or an object array type) and a generic MethodInfo. The method is closed over the actual generic arguments when the converter is prepared.

This overload is intended for framework-level adapters. Most application code should prefer RegisterConvertor<TFrom,TTo>(Func<TFrom,TTo>).

## Errors and recommendations

- A conversion must be registered before it is used. When no converter is available, the current implementation throws InvalidCastException.
- Register converters during application startup rather than repeatedly during normal request processing.
- Validate and handle conversion errors at the application boundary. For example, int.Parse throws for malformed input; use int.TryParse inside the registered function when invalid input should produce a fallback or validation result.
- The registry is shared static state. Avoid registering competing converters for the same source/destination pair from unrelated parts of an application.
- Register only conversions whose semantics are unambiguous. A type conversion is application logic, not just a cast.

## Useful applications

This module is useful for mapping DTOs to domain types, adapting data imported from text files, converting values received from configuration or APIs, and avoiding duplicated conversion lambdas across the application.
