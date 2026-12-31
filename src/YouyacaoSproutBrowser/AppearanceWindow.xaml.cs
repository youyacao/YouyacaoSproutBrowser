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
using YouyacaoSproutBrowser.Models;
using YouyacaoSproutBrowser.Services;

namespace YouyacaoSproutBrowser;

public partial class AppearanceWindow : Window
{
    private bool _ready;

    public AppearanceWindow(double opacity)
    {
        InitializeComponent();
        OpacitySlider.Value = ThemeService.NormalizeOpacity(opacity);
        UpdateOpacityText();
        _ready = true;
    }

    public event EventHandler<AppTheme>? ThemeSelected;

    public event EventHandler<double>? OpacityChanged;

    private void Blue_Click(object sender, RoutedEventArgs e) => ThemeSelected?.Invoke(this, AppTheme.Blue);

    private void Yellow_Click(object sender, RoutedEventArgs e) => ThemeSelected?.Invoke(this, AppTheme.Yellow);

    private void Green_Click(object sender, RoutedEventArgs e) => ThemeSelected?.Invoke(this, AppTheme.Green);

    private void Red_Click(object sender, RoutedEventArgs e) => ThemeSelected?.Invoke(this, AppTheme.Red);

    private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateOpacityText();
        if (_ready)
        {
            OpacityChanged?.Invoke(this, ThemeService.NormalizeOpacity(OpacitySlider.Value));
        }
    }

    private void UpdateOpacityText()
    {
        if (OpacityValueText is not null)
        {
            OpacityValueText.Text = Math.Round(OpacitySlider.Value * 100) + "%";
        }
    }
}
