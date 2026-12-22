# Function<T> pattern parser

## Purpose

This folder contains Function<T> and BrowsedFunction<T> in the Monsajem_Incs.Pattern namespace. The implementation is a composable scanner/parser: each Function<T> defines a predicate over an input array at a position, and child functions can recognize nested or alternative segments.

Browse produces a tree-like BrowsedFunction<T> result. Compile flattens the recognized values back into an array.

## Match a leading run of characters

A simple Function<char> can recognize a run of characters at the start of an input:

    using Monsajem_Incs.Pattern;
    using System;

    char[] source = "12345abc".ToCharArray();

    var digits = new Function<char>(
        (chars, position) => char.IsDigit(chars[position]));

    BrowsedFunction<char> parsed = digits.Browse(source);
    string recognized = new string(parsed.Compile);

    Console.WriteLine(recognized); // 12345

The scan stops when the function no longer matches and has no child function to handle the current position. The example therefore returns the leading digit sequence, not every digit in the original text.

## Compose a child recognizer

A Function<T> can contain child functions via AddSub. This allows a parent pattern to delegate a section of the input to a more specific recognizer.

    var nonDigits = new Function<char>(
        (chars, position) => !char.IsDigit(chars[position]));

    var digits = new Function<char>(
        (chars, position) => char.IsDigit(chars[position]));

    nonDigits.AddSub(digits);

    var parsed = nonDigits.Browse("id12name34".ToCharArray());
    string reconstructed = new string(parsed.Compile);

Browse returns a tree of subfunctions and values; inspect SubFunctions when the structure matters. Compile only reconstructs the recognized character sequence and discards the segmentation information.

## Constructor options

Function<T> accepts:
- Func<T[],int,bool> to test whether a position matches.
- Func<T[],int,(bool InRange,int PutLen)> to both test and specify how many input elements to consume.
- A constant match flag and one or more matching keys.

The tuple-returning predicate is useful when one match consumes more than one input item.

## Practical guidance

- Ensure the predicate does not index beyond the input array. Browse invokes it at the current position.
- A recognizer that returns InRange=false and has no matching child ends the current browse operation.
- Keep recognizers deterministic and avoid side effects inside the predicate.
- This is a low-level parsing helper, not a complete lexer/parser framework. Build explicit validation and error reporting around it for untrusted input.
