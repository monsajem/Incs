using System;
using WebAssembly.Browser.DOM;

namespace Monsajem_Incs.Views2
{
    /// <summary>
    /// A minimal page host. It intentionally does not own URL routing:
    /// the application decides when to replace the current content.
    /// </summary>
    public sealed class ViewHost
    {
        public HTMLElement Root { get; }

        public ViewHost(HTMLElement root)
        {
            Root = root ?? throw new ArgumentNullException(nameof(root));
        }

        public void Show(HTMLElement view)
        {
            if (view == null)
                throw new ArgumentNullException(nameof(view));

            Root.InnerHtml = "";
            Root.AppendChild(view);
        }

        public void Clear()
        {
            Root.InnerHtml = "";
        }
    }
}
