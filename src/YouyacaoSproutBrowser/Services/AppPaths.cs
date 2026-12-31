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

using System.IO;

namespace YouyacaoSproutBrowser.Services;

public static class AppPaths
{
    public static string Root { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YouyacaoSproutBrowser");

    public static string SettingsFile => Path.Combine(Root, "settings.json");

    public static string BookmarksFile => Path.Combine(Root, "bookmarks.json");

    public static string SessionFile => Path.Combine(Root, "session.json");

    public static string WebViewUserData => Path.Combine(Root, "WebView2");

    public static string AssetsDirectory => Path.Combine(AppContext.BaseDirectory, "Assets");

    public const string AssetHostName = "youyacao.assets";

    public static string AssetHostUri => "https://" + AssetHostName + "/";

    public static void EnsureCreated()
    {
        Directory.CreateDirectory(Root);
        Directory.CreateDirectory(WebViewUserData);
    }
}
