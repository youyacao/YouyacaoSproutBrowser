// ============================================================================
// 优雅草豆芽浏览器（Youyacao Sprout Browser）
// 产品来自成都市一颗优雅草科技有限公司
// 优雅草软件大全
// www.youyacao.cn
// 主程序：卓伊凡
// 抖音号：zhuoivan
// 微信号：yikeyouyacao
// QQ号：422108995
// 优雅草科技官网：www.youyacao.com
// 本产品是优雅草科技2026年12月31日年末发出的重磅产品之一
// 世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力
// ============================================================================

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
