using System.IO;

namespace YouyacaoSproutBrowser.Services;

public static class NewTabPage
{
    public static string BuildHtml()
    {
        var logoTag = string.Empty;
        var logoPath = Path.Combine(AppPaths.AssetsDirectory, "logo.png");
        if (File.Exists(logoPath))
        {
            var base64 = Convert.ToBase64String(File.ReadAllBytes(logoPath));
            logoTag = $"<img class=\"logo\" src=\"data:image/png;base64,{base64}\" alt=\"优雅草豆芽浏览器\" />";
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
                  background: #f6f8f7;
                  color: #1b2420;
                  font-family: "Segoe UI", "Microsoft YaHei UI", sans-serif;
                }
                main {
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
              <main>
                <section>
                  {{logoTag}}
                  <h1>优雅草豆芽浏览器</h1>
                  <p>在上方地址栏输入网址或搜索内容，开始工作。<br/>页面干净，标签清楚，关掉窗口即完全退出。</p>
                </section>
              </main>
            </body>
            </html>
            """;
    }
}
