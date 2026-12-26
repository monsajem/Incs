using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using Monsajem_Incs.HttpService.NewHttpService.JavaScript;

namespace Monsajem_Incs.HttpService.NewHttpService
{
    /// <summary>
    /// Configuration for the persistent WebSocket based HTTP service.
    /// </summary>
    public sealed class ServiceOptions
    {
        public string WebSocketPath { get; set; } = "/_newHttpService/ws";
        public bool InjectBrowserClient { get; set; } = true;
        public int MaxMessageBytes { get; set; } = 32 * 1024 * 1024;
        public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromMinutes(2);
        public TimeSpan KeepAliveInterval { get; set; } = TimeSpan.FromSeconds(25);
        public TimeSpan BrowserTicketLifetime { get; set; } = TimeSpan.FromMinutes(5);
        public AuthenticationSchemes AuthenticationSchemes { get; set; } =
            System.Net.AuthenticationSchemes.Anonymous;
        public bool EnableRemoteDelegates { get; set; }

        /// <summary>
        /// Required authorization for serialized remote delegates. The service
        /// refuses delegate calls unless both this callback and EnableRemoteDelegates
        /// are configured.
        /// </summary>
        public Func<RemoteActionContext, bool>? AuthorizeRemoteDelegate { get; set; }
    }

    public sealed class RemoteActionContext
    {
        public string ActionName { get; internal set; } = "";
        public string Path { get; internal set; } = "";
        public string? RemoteAddress { get; internal set; }
        public string? SessionId { get; internal set; }
        public string? IdentityName { get; internal set; }
    }

    internal sealed class RequestContext
    {
        public RequestContext(Service service, string path, string requestId)
        {
            Service = service;
            Path = path;
            RequestId = requestId;
            Segments = Monsajem_Incs.HttpService.NewHttpService.Service.SplitPath(path);
            QueryString = Monsajem_Incs.HttpService.NewHttpService.Service.ParseQuery(path);
        }

        public Service Service { get; }
        public HttpListenerContext? HttpContext { get; set; }
        public Uri? BaseUri { get; set; }
        public string? RemoteAddress { get; set; }
        public string? IdentityName { get; set; }
        public WebSocketClientSession? Session { get; set; }
        public TaskCompletionSource<WebSocketClientSession> SessionReady { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public string? BrowserTicket { get; set; }
        public string RequestId { get; }
        public string Path { get; }
        public string[] Segments { get; }
        public NameValueCollection QueryString { get; }
        public string Method { get; set; } = "WS";
        public string Payload { get; set; } = "";
        public Monsajem_Incs.HttpService.FileData[] Files { get; set; } =
            Array.Empty<Monsajem_Incs.HttpService.FileData>();
        public UploadedFile[] UploadedFiles { get; set; } = Array.Empty<UploadedFile>();
        public MemoryStream HttpBuffer { get; } = new();
        public MemoryStream ResponseBuffer { get; } = new();
        public StringBuilder ScriptBuffer { get; } = new();
        public string ContentType { get; set; } = "text/html; charset=utf-8";
        public bool IsHtml { get; set; } = true;
        public int StatusCode { get; set; } = (int)HttpStatusCode.OK;
        public bool IsStreamingHttpResponse { get; set; }
        public bool IsCompleted { get; set; }
        public string? RedirectLocation { get; set; }
        public string? ErrorMessage { get; set; }
        public CancellationToken CancellationToken { get; set; }
        public string? LastFetchValue { get; set; }
        public string? PendingFetchId { get; set; }
        public Task<ContinuationResult>? PendingFetchTask { get; set; }
        public Runable_base_js? MainFunction { get; set; }
        public bool InitializingMainFunction { get; set; }
    }

    internal sealed class UploadedFile
    {
        public string FieldName { get; set; } = "";
        public string FileName { get; set; } = "";
        public string ContentType { get; set; } = "application/octet-stream";
        public byte[] Data { get; set; } = Array.Empty<byte>();
    }

    internal sealed class ContinuationResult
    {
        public string? JsonValue { get; set; }
        public UploadedFile[] UploadedFiles { get; set; } = Array.Empty<UploadedFile>();
        public string? Error { get; set; }
    }
}