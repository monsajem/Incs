# SafeAccess and asynchronous coordination

## Purpose

This folder contains synchronization helpers and utilities for coordinating access to shared state and asynchronous work. The types are in the Monsajem_Incs.Async namespace.

The main components are:

- Locker<T>: lock-protected access to a value and notification when it changes.
- AsyncTaskQueue: processes submitted asynchronous actions in a queue.
- DelegateActions: waits for delegate events and starts actions on new threads.
- Task_EX: helpers for waiting for multiple tasks, serial or bounded execution, and timeout checks.

## Protect a shared value with Locker<T>

    using Monsajem_Incs.Async;
    using System;

    var counter = new Locker<int>();

    using (counter.Lock())
    {
        counter.Value++;
    }

    int snapshot = counter.LockedValue;
    Console.WriteLine(snapshot);

Lock returns an IDisposable token. The monitor is released when the token is disposed, so use it with using. LockedValue acquires the lock for an individual get or set. Value itself is the raw property and should be accessed while holding the lock when multiple threads share the instance.

## Wait for the next change

    using Monsajem_Incs.Async;
    using System.Threading.Tasks;

    var state = new Locker<string>();

    Task changed = state.WaitForChange();

    state.Value = "ready";
    await changed;

WaitForChange registers a one-time notification on the OnChanged event. Create the wait task before performing the action that should trigger the notification.

## Queue asynchronous operations

    using Monsajem_Incs.Async;
    using System;
    using System.Threading.Tasks;

    using var queue = new AsyncTaskQueue();

    Task<int> first = queue.AddToQueue(async () =>
    {
        await Task.Delay(20);
        return 10;
    });

    Task second = queue.AddToQueue(async () =>
    {
        await Task.Delay(10);
        Console.WriteLine("second queued action");
    });

    int result = await first;
    await second;

AsyncTaskQueue is intended for work that should be processed through one queue rather than started independently by every caller. Dispose the queue when no more work should be submitted; already queued operations are processed before the worker exits.

## Task helper methods

Task_EX contains helpers such as:

- CheckAll: observe several tasks and propagate failures.
- CheckAny: wait for the first task to complete and return it.
- StartWaitAsQueue: start and await tasks or actions sequentially.
- StartWait: run asynchronous actions and wait for all of them.
- StartWait(limit, actions): keep a bounded number of actions in flight.
- TimeOut: fail if a task does not complete within the specified duration.

Example:

    using Monsajem_Incs.Async;
    using System.Threading.Tasks;

    await Task_EX.StartWait(
        3,
        async () =>
        {
            await Task.Delay(100);
        },
        async () =>
        {
            await Task.Delay(100);
        });

## Concurrency guidance

- Keep critical sections short. Do not hold Locker<T>.Lock while awaiting network or file I/O.
- Use one consistent locking strategy for each shared object; mixing raw Value access and LockedValue without a clear policy can create races.
- AsyncTaskQueue is for serialized processing. It is not a general-purpose parallel worker pool.
- The queue API has no cancellation token. Use application-level cancellation inside the queued action when needed.
- Handle exceptions from the Task returned by AddToQueue; the caller observes failures through that task.
