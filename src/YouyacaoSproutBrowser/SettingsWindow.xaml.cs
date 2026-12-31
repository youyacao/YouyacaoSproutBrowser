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
using YouyacaoSproutBrowser.Services;

namespace YouyacaoSproutBrowser;

public partial class SettingsWindow : Window
{
    public SettingsWindow(string homePage)
    {
        InitializeComponent();
        HomePageBox.Text = homePage ?? string.Empty;
    }

    public event EventHandler? SaveStateRequested;

    public string HomePage => HomePageBox.Text.Trim();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(HomePage) && !AddressResolver.LooksLikeUrl(HomePage) &&
            !HomePage.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !HomePage.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "请输入有效的主页地址，例如 https://www.youyacao.cn", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        DialogResult = true;
        Close();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        var about = new AboutWindow { Owner = this };
        about.ShowDialog();
    }

    private void SaveState_Click(object sender, RoutedEventArgs e)
    {
        SaveStateRequested?.Invoke(this, EventArgs.Empty);
    }
}
