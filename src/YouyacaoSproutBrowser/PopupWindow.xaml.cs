using System.Windows;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace YouyacaoSproutBrowser;

public partial class PopupWindow : Window
{
    private readonly CoreWebView2Environment _environment;
    private readonly WebView2 _view = new();

    public PopupWindow(CoreWebView2Environment environment)
    {
        _environment = environment;
        InitializeComponent();
        Host.Children.Add(_view);
        Closed += (_, _) => _view.Dispose();
    }

    public CoreWebView2? Core => _view.CoreWebView2;

    public async Task AttachAsync()
    {
        await _view.EnsureCoreWebView2Async(_environment);
        if (_view.CoreWebView2 is null)
        {
            return;
        }

        _view.CoreWebView2.DocumentTitleChanged += (_, _) =>
        {
            Title = string.IsNullOrWhiteSpace(_view.CoreWebView2.DocumentTitle)
                ? "优雅草豆芽浏览器"
                : _view.CoreWebView2.DocumentTitle;
        };
        _view.CoreWebView2.Settings.AreDevToolsEnabled = true;
        _view.CoreWebView2.WindowCloseRequested += (_, _) => Close();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.F12)
            {
                _view.CoreWebView2?.OpenDevToolsWindow();
                e.Handled = true;
            }
        };
    }
}
