# Hybrid file, memory, and CDN database experiments

This folder contains database integration scenarios that combine the library's persistent DirectoryTable, in-memory table functionality, relation metadata, and the CDN DataRegister.

The project includes separate test methods for:
- DirectoryTable relations across several related tables.
- A second table setup that combines many-to-many and one-to-many relations.
- CDNTable with FileRegister<object> used to persist the CDN update register.

The project is exploratory and contains multiple test methods. Check Main in the Test project before assuming every scenario runs by default.

## Run

    dotnet run --project Tests/Datawork/Hybride_File_Memory_DB/Test/_Test.csproj -c Release

The console project targets net5.0 and references the main library.

## CDN register example from the test source

    DataRegister.Register =
        new FileRegister<object>(Path.Combine(Environment.CurrentDirectory, "RegisterDB"));

    DataRegister.AutoSave = false;

    var people = new CDNTable<Person, string>("Persons", person => person.Name);
    // Insert or update table values, then:
    DataRegister.Register.Save();

When AutoSave is disabled, save explicitly after the batch. Restore AutoSave in a finally block in reusable application code.

## Safety

The test methods delete/recreate some local directories and files. Use a disposable working directory and never point this harness at a real database.
