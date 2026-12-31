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

using System.Collections.ObjectModel;

namespace YouyacaoSproutBrowser.Models;

public sealed class BookmarkItem : ObservableObject
{
    private string _title = string.Empty;
    private string? _url;
    private bool _isExpanded;
    private bool _isSelected;

    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Title
    {
        get => _title;
        set => SetField(ref _title, value ?? string.Empty);
    }

    public string? Url
    {
        get => _url;
        set
        {
            if (SetField(ref _url, value))
            {
                Raise(nameof(IsFolder));
                Raise(nameof(DisplaySubtitle));
            }
        }
    }

    public bool IsFolder => string.IsNullOrWhiteSpace(Url);

    public string DisplaySubtitle => IsFolder ? "文件夹" : Url ?? string.Empty;

    public string BarTitle => IsFolder ? Title + " ▾" : Title;

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetField(ref _isExpanded, value);
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsSelected
    {
        get => _isSelected;
        set => SetField(ref _isSelected, value);
    }

    public ObservableCollection<BookmarkItem> Children { get; set; } = [];
}
