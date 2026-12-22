# KeyValueDB tests

This area verifies the directory-backed KeyValueDB storage provider. It is intended to check the basic table lifecycle using a record key extracted from a value.

## Run

    dotnet run --project Tests/Datawork/KeyValueDB/_Test/_Test.csproj -c Release

The project targets net5.0 and references the main library.

## Example from the harness

    var table = new Monsajem_Incs.Database.KeyValue.DirBased.Table<Person, string>(
        Path.Combine(Environment.CurrentDirectory, "tbl_Person"),
        person => person.Name,
        IsUpdatAble: true);

    table.Insert(person => person.Name = "ali");
    string name = table[0].Value.Name;

The test creates a Person record, inserts it, and reads the first entry. The current harness is a smoke test; it does not yet verify restart/reopen persistence or large-scale throughput.

Run in a temporary directory, then add a second process/reopen step if testing durability.
