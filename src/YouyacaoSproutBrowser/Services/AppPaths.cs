using System.IO;

namespace YouyacaoSproutBrowser.Services;

public static class AppPaths
{
    public static string Root { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YouyacaoSproutBrowser");

    public static string SettingsFile => Path.Combine(Root, "settings.json");

    public static string BookmarksFile => Path.Combine(Root, "bookmarks.json");

    public static string WebViewUserData => Path.Combine(Root, "WebView2");

    public static string AssetsDirectory => Path.Combine(AppContext.BaseDirectory, "Assets");

    public static void EnsureCreated()
    {
        Directory.CreateDirectory(Root);
        Directory.CreateDirectory(WebViewUserData);
    }
}
