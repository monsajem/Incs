# FileDatabase integration tests

## Purpose

This test area validates DirectoryTable<TValue,TKey> using file-backed Person and Product tables with a many-to-many relation. It contains a basic relation test, a more complex Test2 method, and an optional performance test.

## Run

    dotnet run --project Tests/Datawork/FileDatabase/Test/_Test.csproj -c Release

The project targets net5.0 and references the main library.

## Default relation scenario

The current Main calls Test(). It:
1. Removes selected old files under the Persons and Products directories.
2. Constructs updateable DirectoryTable<Person,string> and DirectoryTable<Product,string>.
3. Joins their Products_M_N / Persons_M_N relation fields.
4. Inserts a person and product.
5. Links the product to the person with PartOfTable.Accept.
6. Updates both table records and reads them back.

The main relation setup is:

    var people = new DirectoryTable<Person, string>(
        pathToPeople, person => person.Name, true);

    var products = new DirectoryTable<Product, string>(
        pathToProducts, product => product.Name, true);

    (products.Relation(p => p.Persons_M_N),
     people.Relation(p => p.Products_M_N)).Join();

    people.Insert(p => p.Name = "ali");
    products.Insert(p => p.Name = "p1");
    products.GetItem(p => p.Name == "p1")
        .Value.Persons_M_N.Accept("ali");

Use the exact API expression shape from the source when adapting this sample; this snippet illustrates the setup and relationship operation.

## Additional paths

- Test2 creates three directory tables and demonstrates more complex one-to-many/many-to-many relation joins.
- PerformanceTest is present but commented out in the current flow.
- Test uses Console.ReadKey and expects an interactive console.

## Data safety

The test deletes files under the Persons and Products folders. Run it only from a new temporary directory. The DirectoryTable implementation currently constructs paths using backslashes in some internals; validate path behavior on the operating system where you run the test.
