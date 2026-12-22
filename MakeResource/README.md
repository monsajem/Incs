# MakeResource build artifacts

This folder contains prebuilt assemblies, symbols, and runtime support files used by the legacy resource-generation tooling and related projects. It is an output/support directory, not the primary source location for the library.

## How it is used

The ResourcesMaker_WASM project writes build output into its MakeResource folder and lists several DLL/XML/config files as project content. The source project is under ResourcesMaker_WASM/Monsajem_ResourcesMaker; update that project and rebuild it when the generator changes.

Do not edit the copied binaries here as a substitute for changing their source projects. Replace these artifacts by rebuilding the relevant dependency and copying the corresponding output.

## Portability

Some project references use developer-specific absolute HintPaths. Before using these files in CI or on another workstation, update those references to repository-relative/project/package references and ensure every runtime dependency is included intentionally.
