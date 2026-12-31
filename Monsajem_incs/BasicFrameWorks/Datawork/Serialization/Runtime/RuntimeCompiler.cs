using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Monsajem_Incs.Serialization.Runtime
{
    /// <summary>
    /// Compiles generated C# source into an in-memory assembly.
    /// The generated assembly is loaded into the default AssemblyLoadContext.
    /// </summary>
    public static class RuntimeCompiler
    {
        private static readonly Lazy<MetadataReference[]> References =
            new Lazy<MetadataReference[]>(BuildReferences);

        public static System.Reflection.Assembly CompileSource(string code) =>
            CompileSource(code, Array.Empty<Type>());

        public static System.Reflection.Assembly CompileSource(string code, params Type[] additionalTypes)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Source code cannot be empty.", nameof(code));

            var syntaxTree = CSharpSyntaxTree.ParseText(
                code,
                new CSharpParseOptions(LanguageVersion.Latest));

            var compilation = CSharpCompilation.Create(
                assemblyName: "Monsajem_RuntimeGenerated_" + Guid.NewGuid().ToString("N"),
                syntaxTrees: new[] { syntaxTree },
                references: GetCompilationReferences(additionalTypes),
                options: new CSharpCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary,
                    optimizationLevel: OptimizationLevel.Release,
                    concurrentBuild: true));

            using (var stream = new MemoryStream())
            {
                var emitResult = compilation.Emit(stream);
                if (!emitResult.Success)
                {
                    var errors = emitResult.Diagnostics
                        .Where(d => d.Severity == DiagnosticSeverity.Error)
                        .Select(d => d.ToString());

                    throw new InvalidOperationException(
                        "Runtime C# compilation failed:" +
                        Environment.NewLine +
                        string.Join(Environment.NewLine, errors));
                }

                stream.Position = 0;
                return AssemblyLoadContext.Default.LoadFromStream(stream);
            }
        }

        private static MetadataReference[] GetCompilationReferences(Type[] additionalTypes)
        {
            var references = new Dictionary<string, MetadataReference>(StringComparer.OrdinalIgnoreCase);

            foreach (var reference in References.Value)
            {
                if (!string.IsNullOrWhiteSpace(reference.Display))
                    references[reference.Display] = reference;
            }

            if (additionalTypes != null)
            {
                foreach (var type in additionalTypes)
                {
                    if (type == null)
                        continue;

                    var assembly = type.Assembly;
                    if (assembly.IsDynamic)
                        throw new NotSupportedException(
                            "Runtime source generation cannot reference a dynamic assembly: " + assembly.FullName);

                    string location;
                    try
                    {
                        location = assembly.Location;
                    }
                    catch
                    {
                        location = null;
                    }

                    if (string.IsNullOrWhiteSpace(location) || !File.Exists(location))
                        throw new NotSupportedException(
                            "Runtime source generation requires a file-backed assembly reference: " + assembly.FullName);

                    if (!references.ContainsKey(location))
                        references.Add(location, MetadataReference.CreateFromFile(location));
                }
            }

            return references.Values.ToArray();
        }

        private static MetadataReference[] BuildReferences()
        {
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Include the complete target-framework reference set. This is more
            // reliable than relying only on assemblies already touched by the app.
            var trustedAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
            if (!string.IsNullOrEmpty(trustedAssemblies))
            {
                foreach (var path in trustedAssemblies.Split(Path.PathSeparator))
                {
                    if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                        paths.Add(path);
                }
            }

            // Include application, plugin and library assemblies currently loaded.
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic)
                    continue;

                try
                {
                    var location = assembly.Location;
                    if (!string.IsNullOrWhiteSpace(location) && File.Exists(location))
                        paths.Add(location);
                }
                catch
                {
                    // Some runtime assemblies intentionally do not expose a path.
                }
            }
            return paths
                .Select(path => MetadataReference.CreateFromFile(path))
                .ToArray();
        }
    }
}
