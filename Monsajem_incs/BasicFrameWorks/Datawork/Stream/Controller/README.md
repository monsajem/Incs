# StreamController

## Purpose

StreamController wraps another System.IO.Stream while reserving a fixed-size header area at the beginning. Its public Position and Length are relative to the data area, while GetHeader and SetHeader read/write the reserved header bytes.

It is used by StreamCollection to store its index/header metadata separately from the sequence of data records.

## Create a controller

    using Monsajem_Incs.DataWork;
    using System.IO;

    using var file = new MemoryStream();
    using var stream = new StreamController(
        file,
        HeaderSize: 4,
        MinLen: 1024);

    stream.SetHeader(new byte[] { 1, 0, 0, 0 });

    stream.Position = 0;
    stream.Write(new byte[] { 10, 20, 30 }, 0, 3);
    stream.Position = 0;

    byte[] data = new byte[3];
    stream.Read(data, 0, data.Length);

The stream's data section starts after the reserved header bytes. Position and Seek(..., Begin) are adjusted to hide the header from ordinary stream operations.

## Header access

- GetHeader returns the reserved header bytes without changing the caller-visible Position.
- SetHeader writes the supplied bytes at the start of the wrapped stream.
- AddLen and DropLen adjust the data-section length.
- SetLength grows or shrinks the wrapped stream according to the internal capacity margin.

## Requirements

The wrapped stream must support the operations needed by the controller, especially reading, writing, seeking, setting length, and flushing. The controller does not dispose the underlying stream automatically.

Use a header size that matches the metadata you plan to store. SetHeader expects the supplied buffer to contain at least HeaderSize bytes.
