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
using System.Text.Json;
using System.Text.Json.Serialization;
using YouyacaoSproutBrowser.Models;

namespace YouyacaoSproutBrowser.Services;

public static class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static AppSettings Load()
    {
        try
        {
            AppPaths.EnsureCreated();
            if (!File.Exists(AppPaths.SettingsFile))
            {
                return new AppSettings { Schema = 2, WindowMaximized = true };
            }

            var json = File.ReadAllText(AppPaths.SettingsFile);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            if (settings.Schema < 2)
            {
                settings.Schema = 2;
                settings.WindowMaximized = true;
            }

            settings.SearchEngine = AddressResolver.Normalize(settings.SearchEngine);
            settings.Theme = ThemeService.Normalize(settings.Theme);
            settings.HomePage = (settings.HomePage ?? string.Empty).Trim();
            settings.BackgroundOpacity = ThemeService.NormalizeOpacity(settings.BackgroundOpacity);
            return settings;
        }
        catch
        {
            return new AppSettings { Schema = 2, WindowMaximized = true };
        }
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            settings.Schema = 2;
            AppPaths.EnsureCreated();
            File.WriteAllText(AppPaths.SettingsFile, JsonSerializer.Serialize(settings, JsonOptions));
        }
        catch
        {
            // Settings are convenience only; a failed write must not block shutdown.
        }
    }
}
