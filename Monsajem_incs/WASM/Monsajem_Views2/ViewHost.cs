using System;
using System.Collections.Generic;
using WebAssembly.Browser.DOM;

namespace Monsajem_Incs.Views2
{
    /// <summary>
    /// A lightweight in-memory page host.
    /// URL synchronization is deliberately left to the application.
    /// </summary>
    public sealed class ViewHost
    {
        private readonly Dictionary<string, Func<HTMLElement>> _pages =
            new Dictionary<string, Func<HTMLElement>>(StringComparer.Ordinal);
        private readonly List<string> _history = new List<string>();
        private int _historyPosition = -1;

        public HTMLElement Root { get; }
        public string CurrentPage { get; private set; }

        public event Action<string> PageChanged;

        public ViewHost(HTMLElement root)
        {
            Root = root ?? throw new ArgumentNullException(nameof(root));
        }

        /// <summary>Registers a named page factory. Addresses must be unique.</summary>
        public ViewHost Register(string address, Func<HTMLElement> makePage)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Page address cannot be empty.", nameof(address));
            if (makePage == null)
                throw new ArgumentNullException(nameof(makePage));

            _pages.Add(address, makePage);
            return this;
        }

        /// <summary>Creates and displays a registered page, adding it to in-memory history.</summary>
        public void Navigate(string address)
        {
            NavigateCore(address, true);
        }

        /// <summary>Displays an already-built element without changing page history.</summary>
        public void Show(HTMLElement view)
        {
            if (view == null)
                throw new ArgumentNullException(nameof(view));

            Mount(view);
            CurrentPage = null;
            PageChanged?.Invoke(null);
        }

        public bool Back()
        {
            if (_historyPosition <= 0)
                return false;

            var targetPosition = _historyPosition - 1;
            NavigateCore(_history[targetPosition], false, targetPosition);
            return true;
        }

        public bool Forward()
        {
            if (_historyPosition < 0 || _historyPosition >= _history.Count - 1)
                return false;

            var targetPosition = _historyPosition + 1;
            NavigateCore(_history[targetPosition], false, targetPosition);
            return true;
        }

        public void Clear()
        {
            Root.InnerHtml = "";
            _history.Clear();
            _historyPosition = -1;
            CurrentPage = null;
            PageChanged?.Invoke(null);
        }

        private void Mount(HTMLElement view)
        {
            Root.InnerHtml = "";
            Root.AppendChild(view);
        }

        private void NavigateCore(
            string address,
            bool remember,
            int? historyPosition = null)
        {
            if (!_pages.TryGetValue(address, out var factory))
                throw new KeyNotFoundException($"Page '{address}' is not registered.");

            // Build first, so a failed page factory does not destroy the currently visible page.
            var page = factory();
            if (page == null)
                throw new InvalidOperationException($"Page factory '{address}' returned null.");

            Mount(page);

            if (remember &&
                (_historyPosition < 0 || _history[_historyPosition] != address))
            {
                if (_historyPosition < _history.Count - 1)
                    _history.RemoveRange(_historyPosition + 1, _history.Count - _historyPosition - 1);

                _history.Add(address);
                _historyPosition = _history.Count - 1;
            }
            else if (!remember && historyPosition.HasValue)
            {
                // Commit Back/Forward only after the factory and DOM insertion succeed.
                _historyPosition = historyPosition.Value;
            }

            CurrentPage = address;
            PageChanged?.Invoke(address);
        }
    }
}
