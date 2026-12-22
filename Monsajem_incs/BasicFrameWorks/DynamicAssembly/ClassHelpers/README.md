# ClassHelpers

## Purpose

ClassHelpers provides reflection helpers for inspecting class members and an AutoRun attribute that marks methods to be invoked through the AutoRuns extension.

## Invoke marked methods

    using Monsajem_Incs.DynamicAssembly;
    using System;

    public class StartupTasks
    {
        [AutoRun]
        private void InitializeCache()
        {
            Console.WriteLine("Cache initialized");
        }

        [AutoRun]
        public void RegisterHandlers()
        {
            Console.WriteLine("Handlers registered");
        }
    }

    var startup = new StartupTasks();
    startup.AutoRuns();

AutoRuns searches methods on the object's type (including selected inherited methods) for the AutoRun attribute, then invokes each marked method with no arguments.

## Inspect fields

    using Monsajem_Incs.DynamicAssembly;
    using System.Reflection;

    FieldInfo[] fields = ClassHelpers.GetFields(typeof(StartupTasks));

GetFields includes public and non-public instance fields and follows the class hierarchy for private fields declared in base classes.

## Guidance

- Mark only methods that are intended to run during the explicit AutoRuns call.
- Methods marked AutoRun must be invocable without arguments; the implementation invokes them with a null argument array.
- Exceptions from invoked methods propagate through reflection invocation.
- AutoRuns is not a dependency-injection or application-host lifecycle system. Control when it is called and ensure the object is fully initialized first.
