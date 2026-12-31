using System.Collections.ObjectModel;

namespace YouyacaoSproutBrowser.Models;

public sealed class BookmarkItem : ObservableObject
{
    private string _title = string.Empty;
    private string? _url;
    private bool _isExpanded = true;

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

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetField(ref _isExpanded, value);
    }

    public ObservableCollection<BookmarkItem> Children { get; set; } = [];
}
