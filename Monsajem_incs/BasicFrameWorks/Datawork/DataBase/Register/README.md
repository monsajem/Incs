# Database registers

## Purpose

A Register<T> is a small persistence abstraction for one typed value. It defines a common Load/Save lifecycle and lets storage implementations decide where the value is stored.

The abstract base type is in Monsajem_Incs.Database.Register.Base. Concrete providers in this folder include file, memory, stream, and web-storage registers.

## Save and load with a file register

    using Monsajem_Incs.Database.Register;
    using System;
    using System.IO;

    public class AppSettings
    {
        public string Theme;
        public int PageSize;
    }

    public static class Example
    {
        public static void Run()
        {
            string file = @"C:\Data\Incs\settings.bin";
            Directory.CreateDirectory(Path.GetDirectoryName(file));

            var settings = new FileRegister<AppSettings>(file);
            settings.Load(() => new AppSettings
            {
                Theme = "light",
                PageSize = 25
            });

            settings.Value.Theme = "dark";
            settings.Save();
        }
    }

Load(Func<T>) attempts to load existing data. If loading fails, it invokes the factory, assigns the returned value, and saves the initial value. Load() without a factory uses default(T) as the fallback.

## Common members

- Value: the current in-memory value.
- Load(): read the value using the provider.
- Load(createNewData): read or create a fallback value.
- Save(): persist the current Value.
- Save(value): replace Value and persist it.
- SaveAfterBlocks(): obtain a block token for deferring the save until the active block scope closes.
- GetData / SetData: serialization contract methods used by framework components.

## Choosing a provider

- FileRegister<T>: stores the value as serialized bytes in a file.
- MemoryRegister<T>: keeps the register in memory for the lifetime of the process.
- StreamRegister<T>: stores through a stream-backed mechanism.
- WebStorageBased<T>: integrates with browser web storage.

## Recommendations

- Ensure the parent directory exists before creating a FileRegister whose path is inside that directory.
- Call Load before relying on Value when the application expects previously saved state.
- Handle failures according to the application's recovery policy; Load(factory) deliberately treats load failure as a reason to create a replacement value.
- Saving serializes the whole register value for FileRegister, so this type is best suited to metadata or state objects rather than a high-frequency, large append-only data log.
