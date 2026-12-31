namespace YouyacaoSproutBrowser.Services;

public static class AddressResolver
{
    public const string SearchUrlPrefix = "https://cn.bing.com/search?q=";

    public static string Resolve(string? input)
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

        return SearchUrlPrefix + Uri.EscapeDataString(text);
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
