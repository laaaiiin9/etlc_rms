using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using etlc_rms.Controls;

namespace etlc_rms.Common
{
    public sealed class Navigator
    {
        private readonly Dictionary<string, Control> _views = new Dictionary<string, Control>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, SidebarButton> _buttons = new Dictionary<string, SidebarButton>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public string ActiveKey { get; private set; }
        public event EventHandler<string> Navigated;

        public void Register(string key, Control view, SidebarButton button)
        {
            _views[key] = view;
            _buttons[key] = button;
            view.Visible = false;
        }

        public async Task NavigateAsync(string key, bool forceReload = false)
        {
            Control target;
            if (!_views.TryGetValue(key, out target))
            {
                return;
            }

            Control parent = target.Parent;
            if (parent != null)
            {
                parent.SuspendLayout();
            }

            try
            {
                target.Visible = true;
                target.BringToFront();

                foreach (var kvp in _views)
                {
                    if (!string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
                    {
                        kvp.Value.Visible = false;
                    }
                }
            }
            finally
            {
                if (parent != null)
                {
                    parent.ResumeLayout(true);
                }
            }

            foreach (var kvp in _buttons)
            {
                kvp.Value.IsActive = string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase);
            }

            ActiveKey = key;

            string title = key;
            var moduleView = target as IModuleView;
            if (moduleView != null)
            {
                title = moduleView.PageTitle;
            }

            var handler = Navigated;
            if (handler != null)
            {
                handler(this, title);
            }

            if (moduleView != null)
            {
                _loaded.Add(key);
                await moduleView.LoadDataAsync();
            }
        }
    }
}
