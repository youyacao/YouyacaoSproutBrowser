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
using System.Windows.Media;
using YouyacaoSproutBrowser.Models;

namespace YouyacaoSproutBrowser.Services;

public sealed class ThemePalette
{
    public required Color WindowStart { get; init; }
    public required Color WindowEnd { get; init; }
    public required Color RailStart { get; init; }
    public required Color RailEnd { get; init; }
    public required Color ToolbarStart { get; init; }
    public required Color ToolbarEnd { get; init; }
    public required Color Surface { get; init; }
    public required Color Accent { get; init; }
    public required Color AccentHover { get; init; }
    public required Color AccentSoft { get; init; }
    public required Color TextPrimary { get; init; }
    public required Color TextSecondary { get; init; }
    public required Color Border { get; init; }
    public required Color Hover { get; init; }
    public required Color TabIcon { get; init; }
    public required Color DockTrack { get; init; }
    public required Color Footer { get; init; }
    public required Color FooterText { get; init; }
    public required string PageStart { get; init; }
    public required string PageEnd { get; init; }
    public required string PageGlow { get; init; }
}

public static class ThemeService
{
    public static AppTheme Current { get; private set; } = AppTheme.Green;

    public static ThemePalette CurrentPalette => GetPalette(Current);

    public static event EventHandler? ThemeChanged;

    public static AppTheme Normalize(AppTheme theme)
    {
        return theme is AppTheme.Blue or AppTheme.Yellow or AppTheme.Red ? theme : AppTheme.Green;
    }

    public static double NormalizeOpacity(double opacity)
    {
        if (double.IsNaN(opacity) || opacity <= 0)
        {
            return 0.42;
        }

        return Math.Clamp(opacity, 0.12, 1);
    }

    public static string GetBackgroundFileName(AppTheme theme)
    {
        return Normalize(theme) switch
        {
            AppTheme.Blue => "lanbg.png",
            AppTheme.Yellow => "huangbg.png",
            AppTheme.Red => "hongbg.png",
            _ => "lvbg.png"
        };
    }

    public static string GetBackgroundPackUri(AppTheme theme)
    {
        return "pack://application:,,,/Assets/" + GetBackgroundFileName(theme);
    }

    public static void Apply(AppTheme theme)
    {
        Current = Normalize(theme);
        var palette = GetPalette(Current);
        var resources = Application.Current.Resources;

        SetColor(resources, "BgWindowColor", palette.WindowEnd);
        SetColor(resources, "BgRailColor", palette.RailStart);
        SetColor(resources, "BgToolbarColor", palette.ToolbarStart);
        SetColor(resources, "BgSurfaceColor", palette.Surface);
        SetColor(resources, "AccentColor", palette.Accent);
        SetColor(resources, "AccentSoftColor", palette.AccentSoft);
        SetColor(resources, "TextPrimaryColor", palette.TextPrimary);
        SetColor(resources, "TextSecondaryColor", palette.TextSecondary);
        SetColor(resources, "BorderColor", palette.Border);
        SetColor(resources, "HoverColor", palette.Hover);

        SetBrush(resources, "BgWindowBrush", palette.WindowEnd);
        SetBrush(resources, "BgRailBrush", palette.RailStart);
        SetBrush(resources, "BgToolbarBrush", palette.ToolbarStart);
        SetBrush(resources, "BgSurfaceBrush", palette.Surface);
        SetBrush(resources, "AccentBrush", palette.Accent);
        SetBrush(resources, "AccentHoverBrush", palette.AccentHover);
        SetBrush(resources, "AccentSoftBrush", palette.AccentSoft);
        SetBrush(resources, "TextPrimaryBrush", palette.TextPrimary);
        SetBrush(resources, "TextSecondaryBrush", palette.TextSecondary);
        SetBrush(resources, "BorderBrush", palette.Border);
        SetBrush(resources, "HoverBrush", palette.Hover);
        SetBrush(resources, "TabIconBrush", palette.TabIcon);
        SetBrush(resources, "DockTrackBrush", palette.DockTrack);
        SetBrush(resources, "FooterBrush", palette.Footer);
        SetBrush(resources, "FooterTextBrush", palette.FooterText);

        SetGradient(resources, "WindowGradientBrush", palette.WindowStart, palette.WindowEnd, 45);
        SetGradient(resources, "RailGradientBrush", palette.RailStart, palette.RailEnd, 90);
        SetGradient(resources, "ToolbarGradientBrush", palette.ToolbarStart, palette.ToolbarEnd, 0);
        SetGradient(resources, "BarGradientBrush", palette.ToolbarEnd, palette.AccentSoft, 0);

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    public static ThemePalette GetPalette(AppTheme theme)
    {
        return Normalize(theme) switch
        {
            AppTheme.Blue => new ThemePalette
            {
                WindowStart = Parse("#D7E7FF"),
                WindowEnd = Parse("#F4F8FF"),
                RailStart = Parse("#D4E4FB"),
                RailEnd = Parse("#EAF2FF"),
                ToolbarStart = Parse("#F7FAFF"),
                ToolbarEnd = Parse("#E4EEFC"),
                Surface = Parse("#FFFFFF"),
                Accent = Parse("#2F6FED"),
                AccentHover = Parse("#2458C7"),
                AccentSoft = Parse("#D6E4FF"),
                TextPrimary = Parse("#172033"),
                TextSecondary = Parse("#5B6B86"),
                Border = Parse("#C9D7EE"),
                Hover = Parse("#D9E6FB"),
                TabIcon = Parse("#D5E4FB"),
                DockTrack = Parse("#DCE8FA"),
                Footer = Parse("#10203A"),
                FooterText = Parse("#D6E4FF"),
                PageStart = "#d7e7ff",
                PageEnd = "#f7faff",
                PageGlow = "#2f6fed"
            },
            AppTheme.Yellow => new ThemePalette
            {
                WindowStart = Parse("#FBEFC4"),
                WindowEnd = Parse("#FFF9EA"),
                RailStart = Parse("#F6E7B0"),
                RailEnd = Parse("#FFF4D2"),
                ToolbarStart = Parse("#FFFDF6"),
                ToolbarEnd = Parse("#F8EBC0"),
                Surface = Parse("#FFFFFF"),
                Accent = Parse("#C49212"),
                AccentHover = Parse("#A67A0C"),
                AccentSoft = Parse("#F8E7B0"),
                TextPrimary = Parse("#2B2414"),
                TextSecondary = Parse("#7A6A45"),
                Border = Parse("#E6D7A8"),
                Hover = Parse("#F3E4B0"),
                TabIcon = Parse("#F3E2A8"),
                DockTrack = Parse("#F4E6B8"),
                Footer = Parse("#2A220F"),
                FooterText = Parse("#F8E7B0"),
                PageStart = "#fbefc4",
                PageEnd = "#fffdf6",
                PageGlow = "#c49212"
            },
            AppTheme.Red => new ThemePalette
            {
                WindowStart = Parse("#F8D9D6"),
                WindowEnd = Parse("#FFF6F5"),
                RailStart = Parse("#F3D0CD"),
                RailEnd = Parse("#FBE4E2"),
                ToolbarStart = Parse("#FFF9F8"),
                ToolbarEnd = Parse("#F6DEDB"),
                Surface = Parse("#FFFFFF"),
                Accent = Parse("#C43C3C"),
                AccentHover = Parse("#A43030"),
                AccentSoft = Parse("#F6D2CF"),
                TextPrimary = Parse("#2C1716"),
                TextSecondary = Parse("#7A5552"),
                Border = Parse("#E6C7C4"),
                Hover = Parse("#F3D4D1"),
                TabIcon = Parse("#F3D0CD"),
                DockTrack = Parse("#F4D6D3"),
                Footer = Parse("#2C1212"),
                FooterText = Parse("#F6D2CF"),
                PageStart = "#f8d9d6",
                PageEnd = "#fff8f7",
                PageGlow = "#c43c3c"
            },
            _ => new ThemePalette
            {
                WindowStart = Parse("#DCEDE3"),
                WindowEnd = Parse("#F4F8F5"),
                RailStart = Parse("#D7E8DE"),
                RailEnd = Parse("#EAF3ED"),
                ToolbarStart = Parse("#F8FBF9"),
                ToolbarEnd = Parse("#E4EFE8"),
                Surface = Parse("#FFFFFF"),
                Accent = Parse("#2B7A57"),
                AccentHover = Parse("#246848"),
                AccentSoft = Parse("#D7EBDF"),
                TextPrimary = Parse("#1B2420"),
                TextSecondary = Parse("#5E6C66"),
                Border = Parse("#D3DCD6"),
                Hover = Parse("#DCE6E0"),
                TabIcon = Parse("#D5E4DB"),
                DockTrack = Parse("#E4ECE7"),
                Footer = Parse("#111814"),
                FooterText = Parse("#D7EBDF"),
                PageStart = "#dcede3",
                PageEnd = "#f7faf8",
                PageGlow = "#2b7a57"
            }
        };
    }

    private static Color Parse(string hex) => (Color)ColorConverter.ConvertFromString(hex)!;

    private static void SetColor(ResourceDictionary resources, string key, Color color)
    {
        resources[key] = color;
    }

    private static void SetBrush(ResourceDictionary resources, string key, Color color)
    {
        if (TryFindBrush(resources, key) is SolidColorBrush brush && !brush.IsFrozen)
        {
            brush.Color = color;
            resources[key] = brush;
            return;
        }

        resources[key] = new SolidColorBrush(color);
    }

    private static void SetGradient(ResourceDictionary resources, string key, Color start, Color end, double angle)
    {
        if (TryFindBrush(resources, key) is LinearGradientBrush brush && !brush.IsFrozen && brush.GradientStops.Count >= 2)
        {
            brush.GradientStops[0].Color = start;
            brush.GradientStops[1].Color = end;
            resources[key] = brush;
            return;
        }

        resources[key] = new LinearGradientBrush(start, end, angle);
    }

    private static object? TryFindBrush(ResourceDictionary resources, string key)
    {
        if (resources.Contains(key))
        {
            return resources[key];
        }

        foreach (var merged in resources.MergedDictionaries)
        {
            if (merged.Contains(key))
            {
                return merged[key];
            }
        }

        return resources[key];
    }
}
