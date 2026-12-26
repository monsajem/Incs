using System;

namespace Monsajem_Incs.HttpService.NewHttpService.JavaScript
{
    /// <summary>
    /// Compatibility surface for the previous XMLHttpRequest wrapper.
    /// This is deliberately not a browser XMLHttpRequest: it sends the operation
    /// through the page's already-open newHttpService WebSocket.
    /// </summary>
    public sealed class XMLHttpRequest_js : Ref_js
    {
        private String_js? _path;
        private Ref_js? _data;
        private string _method = "GET";

        public void Open_Get(String_js path, bool Async)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
            _method = "GET";
            _data = null;
        }

        public void Open_Post(String_js path, bool Async)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
            _method = "POST";
            _data = null;
        }

        public void Send(Ref_js Data)
        {
            _data = Data;
            SendCore();
        }

        public void Send()
        {
            _data = null;
            SendCore();
        }

        private void SendCore()
        {
            if (_path == null)
                throw new InvalidOperationException("Open_Get or Open_Post must be called before Send.");

            var path = _path.HowGet;
            var xhr = HowGet;
            var method = _method;

            if (_data is MultyPartData_js)
            {
                js.SendJS(
                    "window.__newHttpService.callFormData(" +
                    path + ",null,function(){return " + _data.HowGet + ";}," +
                    "'" + method + "').then(function(__xhrResponse){" +
                    CompleteResponse(xhr, "__xhrResponse") +
                    "},function(__xhrError){" +
                    FailResponse(xhr) +
                    "});");
                return;
            }

            var data = _data?.HowGet ?? "null";
            js.SendJS(
                "window.__newHttpService.call(" + path + "," + data + ",'" + method +
                "').then(function(__xhrResponse){" +
                CompleteResponse(xhr, "__xhrResponse") +
                "},function(__xhrError){" +
                FailResponse(xhr) +
                "});");
        }

        private static string CompleteResponse(string xhr, string response)
        {
            return xhr + ".readyState=4;" +
                xhr + ".status=" + response + ".status;" +
                xhr + ".responseText=(typeof " + response + ".body==='string'?" +
                response + ".body:(" + response + ".body==null?'':" +
                "new TextDecoder().decode(" + response + ".body)));" +
                "if(typeof " + xhr + ".onreadystatechange==='function')" +
                xhr + ".onreadystatechange();";
        }

        private static string FailResponse(string xhr)
        {
            return xhr + ".readyState=4;" + xhr + ".status=0;" +
                xhr + ".responseText='';" +
                "if(typeof " + xhr + ".onreadystatechange==='function')" +
                xhr + ".onreadystatechange();" +
                "console.error('newHttpService WebSocket request failed:',__xhrError);";
        }

        public Runable_js onreadystatechange
        {
            get => GetInner<Runable_js>("onreadystatechange");
            set => onreadystatechange.Set(value);
        }

        public String_js responseText => GetInner<String_js>("responseText");

        public Number_js readyState => GetInner<Number_js>("readyState");

        public Number_js status => GetInner<Number_js>("status");

        internal override string HowDeclare =>
            "({readyState:0,status:0,responseText:'',onreadystatechange:null})";
    }
}
