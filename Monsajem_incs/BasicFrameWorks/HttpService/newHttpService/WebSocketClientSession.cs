using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Monsajem_Incs.HttpService.NewHttpService
{
    internal sealed class WebSocketClientSession
    {
        private readonly Service _service;
        private readonly WebSocket _socket;
        private readonly int _maxMessageBytes;
        private readonly TimeSpan _requestTimeout;
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private readonly CancellationTokenSource _closed = new();
        private readonly ConcurrentDictionary<string, RequestContext> _requests =
            new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<string, TaskCompletionSource<ContinuationResult>>
            _continuations = new(StringComparer.Ordinal);

        public WebSocketClientSession(
            Service service, WebSocket socket, int maxMessageBytes,
            TimeSpan requestTimeout, Uri? baseUri,
            string? remoteAddress, string? identityName, string? ticketId)
        {
            _service = service;
            _socket = socket;
            _maxMessageBytes = maxMessageBytes;
            _requestTimeout = requestTimeout;
            BaseUri = baseUri;
            RemoteAddress = remoteAddress;
            IdentityName = identityName;
            TicketId = ticketId;
            Id = Guid.NewGuid().ToString("N");
        }

        public string Id { get; }
        public Uri? BaseUri { get; }
        public string? RemoteAddress { get; }
        public string? IdentityName { get; }
        public string? TicketId { get; }
        public CancellationToken ClosedToken => _closed.Token;

        public async Task RunAsync(CancellationToken ServerCancellation)
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                ServerCancellation, _closed.Token);

            try
            {
                await SendJsonAsync(new { type = "ready", sessionId = Id }, linked.Token)
                    .ConfigureAwait(false);

                while (!linked.IsCancellationRequested &&
                    _socket.State == WebSocketState.Open)
                {
                    var message = await ReceiveMessageAsync(linked.Token).ConfigureAwait(false);
                    if (message == null)
                        break;

                    if (message.Value.MessageType == WebSocketMessageType.Text)
                        await HandleTextMessageAsync(message.Value.Data, linked.Token)
                            .ConfigureAwait(false);
                    else if (message.Value.MessageType == WebSocketMessageType.Binary)
                        await HandleBinaryMessageAsync(message.Value.Data, linked.Token)
                            .ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) { }
            catch (WebSocketException) { }
            catch (Exception ex) { _service.ReportSessionError(ex); }
            finally
            {
                _closed.Cancel();

                foreach (var continuation in _continuations.Values)
                    continuation.TrySetException(new WebSocketException("The WebSocket connection was closed."));
                _continuations.Clear();

                foreach (var request in _requests.Values)
                    request.SessionReady.TrySetCanceled();

                try
                {
                    if (_socket.State == WebSocketState.Open ||
                        _socket.State == WebSocketState.CloseReceived)
                        await _socket.CloseOutputAsync(
                            WebSocketCloseStatus.NormalClosure, "Session closed",
                            CancellationToken.None).ConfigureAwait(false);
                }
                catch { }

                _socket.Dispose();
                _service.OnSessionClosed(this);
            }
        }

        private async Task<(WebSocketMessageType MessageType, byte[] Data)?> ReceiveMessageAsync(
            CancellationToken CancellationToken)
        {
            var rented = ArrayPool<byte>.Shared.Rent(16 * 1024);
            try
            {
                using var buffer = new MemoryStream();
                WebSocketMessageType? messageType = null;

                while (true)
                {
                    var result = await _socket.ReceiveAsync(
                        new ArraySegment<byte>(rented), CancellationToken).ConfigureAwait(false);

                    if (result.MessageType == WebSocketMessageType.Close)
                        return null;

                    if (messageType.HasValue && messageType.Value != result.MessageType)
                        throw new InvalidDataException("A WebSocket message changed its frame type.");

                    messageType = result.MessageType;
                    if (buffer.Length + result.Count > _maxMessageBytes)
                    {
                        await _socket.CloseOutputAsync(
                            WebSocketCloseStatus.MessageTooBig, "Message limit exceeded",
                            CancellationToken.None).ConfigureAwait(false);
                        throw new InvalidDataException("The incoming WebSocket message is too large.");
                    }

                    buffer.Write(rented, 0, result.Count);
                    if (result.EndOfMessage)
                        return (messageType.Value, buffer.ToArray());
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }

        private async Task HandleTextMessageAsync(byte[] bytes, CancellationToken CancellationToken)
        {
            using var document = JsonDocument.Parse(bytes);
            var root = document.RootElement;
            var type = ReadString(root, "type");

            switch (type)
            {
                case "request":
                    StartRequest(
                        ReadString(root, "id"),
                        ReadString(root, "path"),
                        ReadString(root, "method") ?? "WS",
                        ReadPayload(root, "data"),
                        Array.Empty<UploadedFile>());
                    break;

                case "continue":
                    CompleteContinuation(
                        ReadString(root, "id"),
                        new ContinuationResult
                        {
                            JsonValue = ReadRawJson(root, "value"),
                            Error = ReadString(root, "error")
                        });
                    break;

                case "ping":
                    _service.RenewTicket(TicketId);
                    await SendJsonAsync(new { type = "pong" }, CancellationToken)
                        .ConfigureAwait(false);
                    break;

                case "cancel":
                    if (ReadString(root, "id") is string cancelId &&
                        _requests.TryGetValue(cancelId, out var request))
                    {
                        request.IsCompleted = true;
                        request.StatusCode = 499;
                        request.ErrorMessage = "The client cancelled the request.";
                    }
                    break;
            }
        }

        private Task HandleBinaryMessageAsync(byte[] bytes, CancellationToken CancellationToken)
        {
            if (bytes.Length < 4)
                throw new InvalidDataException("Invalid binary WebSocket packet.");

            var headerLength = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(0, 4));
            if (headerLength <= 0 || headerLength > bytes.Length - 4)
                throw new InvalidDataException("Invalid binary WebSocket header length.");

            using var document = JsonDocument.Parse(bytes.AsMemory(4, headerLength));
            var root = document.RootElement;
            var type = ReadString(root, "type");
            var id = ReadString(root, "id");
            var files = ReadFiles(root, bytes, 4 + headerLength);

            if (type == "continue")
            {
                CompleteContinuation(id, new ContinuationResult { UploadedFiles = files });
            }
            else if (type == "request")
            {
                StartRequest(
                    id,
                    ReadString(root, "path"),
                    ReadString(root, "method") ?? "WS",
                    ReadPayload(root, "data"),
                    files);
            }

            return Task.CompletedTask;
        }

        private UploadedFile[] ReadFiles(
            JsonElement root, byte[] packet, int payloadOffset)
        {
            if (!root.TryGetProperty("files", out var fileArray) ||
                fileArray.ValueKind != JsonValueKind.Array)
                return Array.Empty<UploadedFile>();

            var files = new UploadedFile[fileArray.GetArrayLength()];
            var offset = payloadOffset;
            var index = 0;

            foreach (var item in fileArray.EnumerateArray())
            {
                var length = item.GetProperty("length").GetInt32();
                if (length < 0 || offset + (long)length > packet.Length)
                    throw new InvalidDataException("Invalid file length in WebSocket upload.");

                files[index++] = new UploadedFile
                {
                    FieldName = ReadString(item, "fieldName") ??
                        ReadString(item, "name") ?? "file",
                    FileName = ReadString(item, "fileName") ??
                        ReadString(item, "name") ?? "file",
                    ContentType = ReadString(item, "contentType") ??
                        "application/octet-stream",
                    Data = packet.AsSpan(offset, length).ToArray()
                };
                offset += length;
            }

            if (offset != packet.Length)
                throw new InvalidDataException("The WebSocket upload contains trailing or missing bytes.");

            return files;
        }

        private void StartRequest(
            string? requestId, string? path, string method, string payload,
            UploadedFile[] files)
        {
            if (string.IsNullOrWhiteSpace(requestId) ||
                string.IsNullOrWhiteSpace(path) || !path.StartsWith("/", StringComparison.Ordinal))
                return;

            var context = _service.CreateWebSocketRequest(
                this, requestId, path, method, payload, files);

            if (!_requests.TryAdd(requestId, context))
            {
                _ = SendJsonAsync(new
                {
                    type = "response",
                    id = requestId,
                    status = 409,
                    contentType = "text/plain",
                    body = "A request with this id is already active."
                }, _closed.Token);
                return;
            }

            _service.ExecuteWebSocketRequest(context);
        }

        private void CompleteContinuation(string? id, ContinuationResult result)
        {
            if (string.IsNullOrWhiteSpace(id))
                return;

            if (_continuations.TryRemove(id, out var completion))
                completion.TrySetResult(result);
        }

        public Task<ContinuationResult> WaitContinuation(string id)
        {
            if (!_continuations.TryGetValue(id, out var completion))
                throw new InvalidOperationException("The continuation is no longer registered.");

            return completion.Task;
        }

        internal void ContinueExternally(string id, string payload)
        {
            CompleteContinuation(id, new ContinuationResult
            {
                JsonValue = string.IsNullOrEmpty(payload) ? null : payload
            });
        }

        public TaskCompletionSource<ContinuationResult> RegisterContinuation(string id)
        {
            var completion = new TaskCompletionSource<ContinuationResult>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            if (!_continuations.TryAdd(id, completion))
                throw new InvalidOperationException("A continuation with this id already exists.");

            return completion;
        }

        public void RemoveContinuation(string id)
        {
            _continuations.TryRemove(id, out _);
        }

        public async Task SendScriptAsync(string script, CancellationToken CancellationToken = default)
        {
            await SendJsonAsync(new { type = "script", code = script }, CancellationToken)
                .ConfigureAwait(false);
        }

        public async Task CompleteRequestAsync(RequestContext context)
        {
            var body = context.ResponseBuffer.ToArray();
            if (body.Length > _maxMessageBytes)
            {
                context.StatusCode = 413;
                context.ContentType = "text/plain; charset=utf-8";
                body = Encoding.UTF8.GetBytes("The response exceeds the configured WebSocket message limit.");
                context.IsHtml = true;
            }

            if (!string.IsNullOrEmpty(context.RedirectLocation))
            {
                await SendJsonAsync(new
                {
                    type = "redirect",
                    id = context.RequestId,
                    location = context.RedirectLocation,
                    status = context.StatusCode
                }, _closed.Token).ConfigureAwait(false);
                return;
            }

            var textResponse = context.IsHtml ||
                context.ContentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) ||
                context.ContentType.Contains("json", StringComparison.OrdinalIgnoreCase);

            await SendJsonAsync(new
            {
                type = "response",
                id = context.RequestId,
                status = context.StatusCode,
                contentType = context.ContentType,
                encoding = textResponse ? "text" : "base64",
                body = textResponse
                    ? Encoding.UTF8.GetString(body)
                    : Convert.ToBase64String(body),
                error = context.ErrorMessage
            }, _closed.Token).ConfigureAwait(false);
        }

        public void RemoveRequest(string requestId)
        {
            _requests.TryRemove(requestId, out _);
        }

        private async Task SendJsonAsync(object value, CancellationToken CancellationToken)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
            await _sendLock.WaitAsync(CancellationToken).ConfigureAwait(false);
            try
            {
                if (_socket.State != WebSocketState.Open)
                    throw new WebSocketException("The WebSocket is not open.");

                await _socket.SendAsync(new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text, true, CancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public Task CloseAsync()
        {
            _closed.Cancel();
            try { _socket.Abort(); } catch { }
            return Task.CompletedTask;
        }

        private static string? ReadString(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var value))
                return null;

            return value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }

        private static string ReadPayload(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var value) ||
                value.ValueKind == JsonValueKind.Null)
                return "";

            return value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? ""
                : value.GetRawText();
        }

        private static string? ReadRawJson(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var value))
                return null;

            return value.ValueKind == JsonValueKind.Null ? null : value.GetRawText();
        }
    }
}