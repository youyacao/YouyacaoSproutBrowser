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

public sealed class SessionState
{
    public bool CleanExit { get; set; } = true;

    public bool HasSavedState { get; set; }

    public int SavedActiveIndex { get; set; }

    public int LiveActiveIndex { get; set; }

    public List<SessionTab> SavedTabs { get; set; } = [];

    public List<SessionTab> LiveTabs { get; set; } = [];
}
