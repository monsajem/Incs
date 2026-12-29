using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Net.Virtual;

namespace totalDB_Test;

internal static class SyncTests
{
    private static Row R(string id, string name = null) =>
        new() { Id = id, Name = name ?? id, Group = "sync", Email = id + "@test.invalid" };

    private static (AsyncOprations Sender, AsyncOprations Receiver) CreatePipe()
    {
        var socket = new Socket();
        return (new AsyncOprations(socket), new AsyncOprations(socket.OtherSide));
    }

    private static async Task<bool> Exchange(
        Table<Row, string> source,
        Table<Row, string> target,
        string stage)
    {
        Console.WriteLine($"[SYNC] {stage}: started");
        var pipe = CreatePipe();
        var send = pipe.Sender.SendUpdate(source);
        var receive = pipe.Receiver.GetUpdate(target);
        try
        {
            await Task.WhenAll(send, receive)
                .WaitAsync(TimeSpan.FromSeconds(15))
                .ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            Console.WriteLine(
                $"[SYNC] {stage}: timeout; senderCompleted={send.IsCompleted}, receiverCompleted={receive.IsCompleted}");
            throw;
        }

        Console.WriteLine($"[SYNC] {stage}: completed");
        return receive.Result;
    }

    private static async Task<bool> Exchange(
        PartOfTable<Row, string> source,
        PartOfTable<Row, string> target,
        string stage)
    {
        Console.WriteLine($"[SYNC] {stage}: started (PartOfTable overload)");
        var pipe = CreatePipe();
        var send = pipe.Sender.SendUpdate(source);
        var receive = pipe.Receiver.GetUpdate(target);
        try
        {
            await Task.WhenAll(send, receive)
                .WaitAsync(TimeSpan.FromSeconds(15))
                .ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            Console.WriteLine(
                $"[SYNC] {stage}: timeout; senderCompleted={send.IsCompleted}, receiverCompleted={receive.IsCompleted}");
            throw;
        }

        Console.WriteLine($"[SYNC] {stage}: completed (PartOfTable overload)");
        return receive.Result;
    }

    public static async Task VirtualSocketSync()
    {
        var source = DbFactory.Create<Row, string>(row => row.Id, updateAble: true);
        var target = DbFactory.Create<Row, string>(row => row.Id, updateAble: true);

        source.Insert(new[] { R("a", "initial-a"), R("b", "initial-b") });
        Check.True(await Exchange(source, target, "initial full table snapshot").ConfigureAwait(false));
        Check.SequenceEqual(new[] { "a", "b" }, target.KeysInfo.Keys.ToArray());
        Check.Equal("initial-a", target.GetItem("a").Value.Name);
        Check.Equal("initial-b", target.GetItem("b").Value.Name);

        // A second exchange without changes must be a no-op on the receiver.
        Check.False(await Exchange(source, target, "unchanged table no-op").ConfigureAwait(false));

        // Sync the update separately from deletion and insertion. This isolates
        // the update-code path so a failure cannot be hidden by later deltas.
        source.Update("a", row => row.Name = "changed-a");
        Check.True(await Exchange(source, target, "single row update").ConfigureAwait(false));
        Check.Equal("changed-a", target.GetItem("a").Value.Name);

        source.Delete("b");
        Check.True(await Exchange(source, target, "single row deletion").ConfigureAwait(false));
        Check.SequenceEqual(new[] { "a" }, target.KeysInfo.Keys.ToArray());
        Check.True(target.IsExist("a"));

        source.Insert(R("c", "new-c"));
        Check.True(await Exchange(source, target, "single row insertion").ConfigureAwait(false));
        Check.SequenceEqual(new[] { "a", "c" }, target.KeysInfo.Keys.ToArray());
        Check.Equal("new-c", target.GetItem("c").Value.Name);

        // A new PartOfTable has its own update counter. Add members through
        // Accept so this view emits an initial membership delta on the wire.
        var sourcePart = source.GetItems(Array.Empty<string>());
        sourcePart.Accept("a");
        sourcePart.Accept("c");
        var targetPart = target.GetItems(Array.Empty<string>());

        foreach (var PartUpdate in sourcePart.UpdateAble.UpdateCodes)
        {
            var SourceParentUpdate = source.UpdateAble[PartUpdate.Key];
            var TargetParentUpdate = target.UpdateAble[PartUpdate.Key];
            Console.WriteLine(
                $"[SYNC-PARENT] key={PartUpdate.Key}; partCode={PartUpdate.UpdateCode}; sourceParentCode={SourceParentUpdate?.UpdateCode}; targetParentCode={TargetParentUpdate?.UpdateCode}; targetHasSourceCode={SourceParentUpdate != null && target.UpdateAble.IsExist(SourceParentUpdate.UpdateCode)}");
        }

        Check.True(await Exchange(sourcePart, targetPart, "initial PartOfTable membership")
            .ConfigureAwait(false));

        Check.SequenceEqual(new[] { "a", "c" }, targetPart.KeysInfo.Keys.ToArray());
        Check.True(target.IsExist("a"));
        Check.True(target.IsExist("c"));

        sourcePart.Ignore("a");
        Check.True(await Exchange(sourcePart, targetPart, "PartOfTable membership removal")
            .ConfigureAwait(false));

        Check.False(targetPart.IsExist("a"));
        Check.True(target.IsExist("a"),
            "A synchronized PartOfTable membership removal must not delete its parent record.");
        Check.True(targetPart.IsExist("c"));

        // Repeat initial membership synchronization using fresh views. This
        // exercises the Syncable request/receiver ordering under different
        // scheduler interleavings, rather than relying on one lucky run.
        for (var iteration = 0; iteration < 8; iteration++)
        {
            var repeatedSourcePart = source.GetItems(Array.Empty<string>());
            repeatedSourcePart.Accept("a");
            repeatedSourcePart.Accept("c");
            var repeatedTargetPart = target.GetItems(Array.Empty<string>());

            Check.True(await Exchange(
                repeatedSourcePart,
                repeatedTargetPart,
                $"repeated PartOfTable membership {iteration + 1}")
                .ConfigureAwait(false));
            Check.SequenceEqual(
                new[] { "a", "c" },
                repeatedTargetPart.KeysInfo.Keys.ToArray());
        }
    }

    public static async Task VirtualSocketDuplexParity()
    {
        var socket = new Socket();
        var left = new AsyncOprations(socket);
        var right = new AsyncOprations(socket.OtherSide);

        static async Task SendTwo(AsyncOprations operations, string prefix)
        {
            await operations.SendData(prefix + "-1").ConfigureAwait(false);
            await operations.SendData(prefix + "-2").ConfigureAwait(false);
        }

        static async Task<string[]> ReceiveTwo(AsyncOprations operations)
        {
            var first = await operations.GetData<string>().ConfigureAwait(false);
            var second = await operations.GetData<string>().ConfigureAwait(false);
            return new[] { first, second };
        }

        // Exercise both directions simultaneously. The debug parity protocol
        // must not allow a receive to consume the other direction's response.
        var leftToRight = SendTwo(left, "left");
        var rightToLeft = SendTwo(right, "right");
        var receivedAtRight = ReceiveTwo(right);
        var receivedAtLeft = ReceiveTwo(left);

        await Task.WhenAll(
            leftToRight,
            rightToLeft,
            receivedAtRight,
            receivedAtLeft).ConfigureAwait(false);

        Check.SequenceEqual(new[] { "left-1", "left-2" }, receivedAtRight.Result);
        Check.SequenceEqual(new[] { "right-1", "right-2" }, receivedAtLeft.Result);
    }

    public static async Task Preconditions()
    {
        var noTracking = DbFactory.Create<Row, string>(row => row.Id);
        var tracked = DbFactory.Create<Row, string>(row => row.Id, updateAble: true);
        var pipe = CreatePipe();

        Check.Throws<InvalidOperationException>(() => pipe.Sender.SendUpdate(noTracking));
        await Check.ThrowsAsync<InvalidOperationException>(
            () => pipe.Receiver.GetUpdate(noTracking)).ConfigureAwait(false);

        var untrackedPart = noTracking.GetItems(Array.Empty<string>());
        Check.Throws<InvalidOperationException>(() => pipe.Sender.SendUpdate(untrackedPart));
        await Check.ThrowsAsync<InvalidOperationException>(
            () => pipe.Receiver.GetUpdate(untrackedPart)).ConfigureAwait(false);

        // The tracked table itself is valid even when it is empty.
        var validPart = tracked.GetItems(Array.Empty<string>());
        Check.NotNull(validPart.UpdateAble);
    }
}
