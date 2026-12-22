# KeyValueDatabase network synchronization

## Purpose

This module adds SendUpdate and GetUpdate extension methods to the NetworkService operation interfaces. It exchanges key/value table changes over an already connected IAsyncOprations or ISyncOprations channel.

The table must have update tracking enabled. Both peers must agree on the table key type and the update protocol.

## Server sends updates, client receives them

Inside the server's NetworkService session callback:

    await operations.SendUpdate(products);

Inside the corresponding client session callback:

    bool changed = await operations.GetUpdate(products, product =>
    {
        Console.WriteLine("Received product: " + product.Name);
    });

Here operations is an IAsyncOprations instance and products is the local Table<Product,int> on each side.

## Client sends changes back

The direction can be reversed. The side that owns changes calls SendUpdate, and the receiving side calls GetUpdate at the matching point in the protocol:

    await operations.SendUpdate(localProducts);
    bool received = await operations.GetUpdate(remoteProducts);

Do not call SendUpdate on one peer while the other peer is also waiting for GetUpdate on an unrelated operation sequence. Both sides must use the same operation ordering.

## Synchronize a PartOfTable

The same extension methods accept PartOfTable<TValue,TKey>:

    var selected = products.GetItems(new[] { 10, 20, 30 });

    await operations.SendUpdate(selected);
    bool received = await operations.GetUpdate(selected);

This exchanges updates for the selected table view rather than the whole table.

## Synchronous operations

The Sync.cs file provides synchronous SendUpdate and GetUpdate extension methods for ISyncOprations. These block the calling thread while the asynchronous protocol completes. Prefer the async methods in UI and server applications.

## Requirements and cautions

- Use an updateable table (IsUpdateAble enabled by its provider).
- Ensure both peers have the matching records and key definitions before exchanging deltas.
- Keep the SendUpdate/GetUpdate order aligned on both peers.
- Handle transport exceptions and a false GetUpdate result according to the application's recovery strategy.
- This module sends serialized values. Do not treat data from a remote peer as trusted without validating it after deserialization.
