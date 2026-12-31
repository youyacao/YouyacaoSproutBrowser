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

using YouyacaoSproutBrowser.Models;

namespace YouyacaoSproutBrowser.Services;

public static class AddressResolver
{
    public static string Resolve(string? input, SearchEngine engine = SearchEngine.Baidu)
    {
        var text = (input ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            return string.Empty;
        }

        if (HasScheme(text) || text.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
        {
            return text;
        }

        if (LooksLikeHost(text))
        {
            return "https://" + text;
        }

        return BuildSearchUrl(text, engine);
    }

    public static string BuildSearchUrl(string? query, SearchEngine engine = SearchEngine.Baidu)
    {
        var text = (query ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            return string.Empty;
        }

        var encoded = Uri.EscapeDataString(text);
        return Normalize(engine) == SearchEngine.Bing
            ? "https://cn.bing.com/search?q=" + encoded
            : "https://www.baidu.com/s?wd=" + encoded;
    }

    public static SearchEngine Normalize(SearchEngine engine)
    {
        return engine == SearchEngine.Bing ? SearchEngine.Bing : SearchEngine.Baidu;
    }

    public static bool LooksLikeUrl(string? input)
    {
        var text = (input ?? string.Empty).Trim();
        return text.Length > 0 && (HasScheme(text) || LooksLikeHost(text));
    }

    private static bool HasScheme(string text)
    {
        return text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
               text.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
               text.StartsWith("file://", StringComparison.OrdinalIgnoreCase);
    }

    private static bool LooksLikeHost(string text)
    {
        if (text.Contains(' ') || text.Contains('\t'))
        {
            return false;
        }

        if (text.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("localhost:", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("localhost/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (Uri.CheckHostName(text.Split('/')[0].Split(':')[0]) is UriHostNameType.IPv4 or UriHostNameType.IPv6)
        {
            return true;
        }

        var host = text.Split('/')[0];
        return host.Contains('.') && !host.StartsWith('.') && !host.EndsWith('.');
    }
}
