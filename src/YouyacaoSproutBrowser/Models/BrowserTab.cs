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

using System.Windows.Media;
using Microsoft.Web.WebView2.Wpf;

namespace YouyacaoSproutBrowser.Models;

public sealed class BrowserTab : ObservableObject
{
    private string _title = "新标签页";
    private string _url = string.Empty;
    private ImageSource? _favicon;
    private bool _isActive;
    private bool _isLoading;
    private bool _canGoBack;
    private bool _canGoForward;

    public Guid Id { get; } = Guid.NewGuid();

    public string Title
    {
        get => _title;
        set
        {
            if (SetField(ref _title, string.IsNullOrWhiteSpace(value) ? "新标签页" : value.Trim()))
            {
                Raise(nameof(DisplayTitle));
            }
        }
    }

    public string Url
    {
        get => _url;
        set
        {
            if (SetField(ref _url, value ?? string.Empty))
            {
                Raise(nameof(DisplayUrl));
                Raise(nameof(IsNewTab));
            }
        }
    }

    public ImageSource? Favicon
    {
        get => _favicon;
        set => SetField(ref _favicon, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetField(ref _isActive, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetField(ref _isLoading, value);
    }

    public bool CanGoBack
    {
        get => _canGoBack;
        set => SetField(ref _canGoBack, value);
    }

    public bool CanGoForward
    {
        get => _canGoForward;
        set => SetField(ref _canGoForward, value);
    }

    public string DisplayTitle => Title;

    public string DisplayUrl => IsNewTab ? "新标签页" : Url;

    public bool IsNewTab =>
        string.IsNullOrWhiteSpace(Url) ||
        Url.Equals("about:blank", StringComparison.OrdinalIgnoreCase) ||
        Url.StartsWith("data:text/html", StringComparison.OrdinalIgnoreCase);

    public WebView2? View { get; set; }

    public bool IsDiscarded { get; set; }

    public DateTime LastActiveUtc { get; set; } = DateTime.UtcNow;
}
