# Monsajem_ResourcesMaker library

## Purpose

This .NET Framework 4.8 class library contains ResourcesMaker, which scans a directory tree and emits C# classes representing its resource files and subdirectories.

The main entry point is ResourcesMaker.MakeCs(DirectoryInfo). It returns generated C# source. The template Monsajem.tt invokes this method to generate Monsajem.cs.

## Example

    using Monsajem_ResourcesMaker;
    using System.IO;

    var maker = new ResourcesMaker();

    string source = maker.MakeCs(
        new DirectoryInfo(@"C:\MyApp\Resorces"));

    File.WriteAllText(
        @"C:\MyApp\Monsajem.cs",
        source);

This example shows the library call and writing its returned string. The repository's T4 template performs the same generation automatically using Host.ResolvePath.

## Naming behavior

- Subdirectories become nested groups in the generated resource classes.
- File names have dots and hyphens replaced with underscores for generated C# class names.
- HTML is parsed through AngleSharp and converted into DOM-aware wrapper code.
- CSS/JavaScript and other resource types are emitted according to type-specific generator rules.

## Development requirements

- The project targets .NET Framework 4.8.
- It uses AngleSharp and the Monsajem_LanguageCompiler assembly.
- The current csproj points to a developer-specific absolute DLL path. Replace that with a project/package reference before using the generator on a different workstation or CI agent.
- Review generated source after changing resource parsing or element-name rules; invalid C# identifiers in file names can break generation.
