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

namespace YouyacaoSproutBrowser.Models;

public sealed class AppSettings
{
    public int Schema { get; set; }
    public TabDock TabDock { get; set; } = TabDock.Left;
    public double RailSize { get; set; } = 292;
    public double WindowWidth { get; set; } = 1280;
    public double WindowHeight { get; set; } = 800;
    public double WindowLeft { get; set; } = double.NaN;
    public double WindowTop { get; set; } = double.NaN;
    public bool WindowMaximized { get; set; } = true;
    public SearchEngine SearchEngine { get; set; } = SearchEngine.Baidu;
    public AppTheme Theme { get; set; } = AppTheme.Green;
    public string HomePage { get; set; } = string.Empty;
    public double BackgroundOpacity { get; set; } = 0.42;
}
