# DirectCalculator

## Purpose

DirectCalculator<Input,Result> is a low-level lookup-table calculator. It accepts unmanaged input and result types, a precomputed Result array, and a CalcPos function that maps an input value to an index in that table.

The class uses pointer-based copying and is intended for specialized workloads where a precomputed lookup table is more suitable than evaluating a formula for each input.

## API shape

- DirectCalculator<Result,Input> is constructed with the lookup Result[] array.
- CalcPos maps one Input value to the starting index in the lookup table.
- Calc(Input[]) returns a new result array.

Both generic types must be unmanaged.

## Minimal one-value example

    using Monsajem_Incs.Calculator;

    byte[] lookup = new byte[256];
    for (int i = 0; i < lookup.Length; i++)
        lookup[i] = (byte)i;

    var calculator = new DirectCalculator<int, byte>(lookup);
    calculator.CalcPos = value => value;

    byte[] result = calculator.Calc(new[] { 17 });
    Console.WriteLine(result[0]); // 17

This example deliberately uses one input value to demonstrate the lookup-table mapping. It does not establish that bulk input is correct for every input/result size combination.

## Important implementation warning

The current Calc implementation advances pointer indexes using Unsafe.SizeOf<Input>() and Unsafe.SizeOf<Result>() values. Those sizes are byte counts, while the pointer expressions index arrays in elements. For multi-element input arrays or result types larger than one byte, this arithmetic appears capable of skipping elements or producing an incorrect output length.

Treat this class as experimental until the index arithmetic is reviewed and tested for the exact types and data sizes you intend to use. Add tests for one-item and multi-item batches, different unmanaged input/result sizes, boundary lookup indexes, and output length before relying on it in production.

## When it may be useful

A lookup-table approach can be useful for repeated mapping from compact numeric inputs to precomputed result blocks, such as small conversion tables or domain-specific transformations. It is not a general-purpose expression evaluator and does not compute CalcPos for you; the application must supply a correct index mapping.
