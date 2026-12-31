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

public static class NewTabPage
{
    public static string BuildHtml(Models.AppTheme theme = Models.AppTheme.Green, double backgroundOpacity = 0.42)
    {
        var palette = ThemeService.GetPalette(theme);
        var opacity = ThemeService.NormalizeOpacity(backgroundOpacity);
        var logoTag = string.Empty;
        var logoPath = Path.Combine(AppPaths.AssetsDirectory, "logo.png");
        if (File.Exists(logoPath))
        {
            logoTag = $"<img class=\"logo\" src=\"{AppPaths.AssetHostUri}logo.png\" alt=\"优雅草豆芽浏览器\" />";
        }

        var backgroundTag = string.Empty;
        var backgroundFile = ThemeService.GetBackgroundFileName(theme);
        var backgroundPath = Path.Combine(AppPaths.AssetsDirectory, backgroundFile);
        if (File.Exists(backgroundPath))
        {
            backgroundTag = $"<div class=\"photo\" style=\"background-image:url('{AppPaths.AssetHostUri}{backgroundFile}');opacity:{opacity.ToString(System.Globalization.CultureInfo.InvariantCulture)}\"></div>";
        }

        return $$"""
            <!DOCTYPE html>
            <html lang="zh-CN">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <title>新标签页</title>
              <style>
                :root { color-scheme: light; }
                html, body {
                  margin: 0;
                  height: 100%;
                  background:
                    radial-gradient(circle at 18% 20%, {{palette.PageGlow}}33, transparent 32%),
                    linear-gradient(135deg, {{palette.PageStart}}, {{palette.PageEnd}});
                  color: #1b2420;
                  font-family: "Segoe UI", "Microsoft YaHei UI", sans-serif;
                }
                .photo {
                  position: fixed;
                  inset: 0;
                  background-size: cover;
                  background-position: center;
                  pointer-events: none;
                }
                main {
                  position: relative;
                  min-height: 100%;
                  display: flex;
                  align-items: center;
                  justify-content: center;
                }
                section {
                  width: min(560px, calc(100% - 48px));
                  text-align: left;
                }
                .logo {
                  width: 72px;
                  height: 72px;
                  display: block;
                  margin-bottom: 16px;
                }
                h1 {
                  margin: 0 0 8px;
                  font-size: 28px;
                  font-weight: 650;
                  letter-spacing: 0.02em;
                }
                p {
                  margin: 0;
                  color: #5e6c66;
                  font-size: 15px;
                  line-height: 1.7;
                }
              </style>
            </head>
            <body>
              {{backgroundTag}}
              <main>
                <section>
                  {{logoTag}}
                  <h1>优雅草豆芽浏览器</h1>
                  <p>在地址栏输入网址，或使用左侧快捷搜索。<br/>默认百度，也可切换必应。收藏夹栏可按文件夹打开书签。关掉窗口即完全退出。</p>
                </section>
              </main>
            </body>
            </html>
            """;
    }
}
