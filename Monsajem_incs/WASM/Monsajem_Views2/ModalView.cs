using System;
using WebAssembly.Browser.DOM;
using WebAssembly.Browser.MonsajemDomHelpers;

namespace Monsajem_Incs.Views2
{
    /// <summary>A small DOM-only modal. Dispose or call Close to remove it.</summary>
    public sealed class ModalView : IDisposable
    {
        private readonly HTMLElement _overlay;
        private readonly Action _onClose;
        private bool _closed;

        private ModalView(HTMLElement overlay, Action onClose)
        {
            _overlay = overlay;
            _onClose = onClose;
        }

        public static ModalView Show(
            HTMLElement content,
            string title = "",
            Action onClose = null)
        {
            if (content == null)
                throw new ArgumentNullException(nameof(content));

            var overlay = js.Document.CreateElement("div");
            overlay.SetAttribute("class", "mv2-modal-overlay");
            overlay.SetStyleAttribute("position", "fixed");
            overlay.SetStyleAttribute("inset", "0");
            overlay.SetStyleAttribute("z-index", "10000");
            overlay.SetStyleAttribute("display", "flex");
            overlay.SetStyleAttribute("align-items", "center");
            overlay.SetStyleAttribute("justify-content", "center");
            overlay.SetStyleAttribute("padding", "16px");
            overlay.SetStyleAttribute("background", "rgba(0,0,0,.42)");

            var panel = js.Document.CreateElement("section");
            panel.SetAttribute("class", "mv2-modal-panel");
            panel.SetAttribute("dir", "rtl");
            panel.SetStyleAttribute("width", "min(680px, 100%)");
            panel.SetStyleAttribute("max-height", "90vh");
            panel.SetStyleAttribute("overflow", "auto");
            panel.SetStyleAttribute("background", "#fff");
            panel.SetStyleAttribute("color", "#20242a");
            panel.SetStyleAttribute("border-radius", "12px");
            panel.SetStyleAttribute("padding", "16px");
            panel.SetStyleAttribute("box-shadow", "0 16px 48px rgba(0,0,0,.2)");

            var header = js.Document.CreateElement("div");
            header.SetStyleAttribute("display", "flex");
            header.SetStyleAttribute("align-items", "center");
            header.SetStyleAttribute("justify-content", "space-between");
            header.SetStyleAttribute("gap", "12px");
            header.SetStyleAttribute("margin-bottom", "12px");

            var heading = js.Document.CreateElement("strong");
            heading.TextContent = title ?? "";

            ModalView modal = null;
            var close = js.Document.CreateElement<HTMLButtonElement>();
            close.Type = "button";
            close.TextContent = "بستن";
            close.SetStyleAttribute("border", "1px solid #dfe3e8");
            close.SetStyleAttribute("border-radius", "8px");
            close.SetStyleAttribute("padding", "7px 11px");
            close.SetStyleAttribute("background", "#f1f3f5");
            // Use the standard DOM event name; HTMLElement.OnClick maps to "onclick"
            // in the current DOM wrapper, which is not an addEventListener event name.
            close.AddEventListener("click", (sender, args) => modal?.Close(), false);

            header.AppendChild(heading);
            header.AppendChild(close);
            panel.AppendChild(header);
            panel.AppendChild(content);
            overlay.AppendChild(panel);

            modal = new ModalView(overlay, onClose);
            _ = js.Document.Body.AppendChild(overlay);
            return modal;
        }

        public void Close()
        {
            if (_closed)
                return;

            _closed = true;
            _overlay.Remove();
            _onClose?.Invoke();
        }

        public void Dispose()
        {
            Close();
        }
    }

    /// <summary>Familiar convenience entry point for modal content.</summary>
    public static class ModalMenu
    {
        public static ModalView Show(
            HTMLElement element,
            Action onBack = null,
            string title = "")
            => ModalView.Show(element, title, onBack);
    }
}
