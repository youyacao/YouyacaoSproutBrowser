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
using System.IO;
using System.Text.Json;
using YouyacaoSproutBrowser.Models;

namespace YouyacaoSproutBrowser.Services;

public sealed class BookmarkStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public BookmarkItem Root { get; private set; } = CreateRoot();

    public event EventHandler? Changed;

    public void Load()
    {
        try
        {
            AppPaths.EnsureCreated();
            if (!File.Exists(AppPaths.BookmarksFile))
            {
                Root = CreateRoot();
                Save();
                return;
            }

            var json = File.ReadAllText(AppPaths.BookmarksFile);
            Root = JsonSerializer.Deserialize<BookmarkItem>(json, JsonOptions) ?? CreateRoot();
            if (!Root.IsFolder)
            {
                Root = CreateRoot();
            }
        }
        catch
        {
            Root = CreateRoot();
        }
    }

    public void Save()
    {
        try
        {
            AppPaths.EnsureCreated();
            File.WriteAllText(AppPaths.BookmarksFile, JsonSerializer.Serialize(Root, JsonOptions));
            Changed?.Invoke(this, EventArgs.Empty);
        }
        catch
        {
            // Bookmark persistence should not crash the browser.
        }
    }

    public BookmarkItem? FindByUrl(string url)
    {
        return Walk(Root).FirstOrDefault(item =>
            !item.IsFolder && string.Equals(item.Url, url, StringComparison.OrdinalIgnoreCase));
    }

    public BookmarkItem AddBookmark(string title, string url, BookmarkItem? folder = null)
    {
        var parent = folder is { IsFolder: true } ? folder : Root;
        var item = new BookmarkItem
        {
            Title = string.IsNullOrWhiteSpace(title) ? url : title.Trim(),
            Url = url
        };
        parent.Children.Add(item);
        Save();
        return item;
    }

    public BookmarkItem AddFolder(string title, BookmarkItem? folder = null)
    {
        var parent = folder is { IsFolder: true } ? folder : Root;
        var item = new BookmarkItem
        {
            Title = string.IsNullOrWhiteSpace(title) ? "新建文件夹" : title.Trim(),
            Url = null
        };
        parent.Children.Add(item);
        Save();
        return item;
    }

    public bool Remove(BookmarkItem item)
    {
        if (item == Root)
        {
            return false;
        }

        var parent = FindParent(Root, item);
        if (parent is null)
        {
            return false;
        }

        parent.Children.Remove(item);
        Save();
        return true;
    }

    public bool Move(BookmarkItem item, int offset)
    {
        var parent = FindParent(Root, item);
        if (parent is null)
        {
            return false;
        }

        var index = parent.Children.IndexOf(item);
        var next = index + offset;
        if (index < 0 || next < 0 || next >= parent.Children.Count)
        {
            return false;
        }

        parent.Children.Move(index, next);
        Save();
        return true;
    }

    public void ReplaceAll(BookmarkItem root)
    {
        Root = root.IsFolder ? root : CreateRoot();
        Save();
    }

    public void Merge(BookmarkItem imported)
    {
        foreach (var child in imported.Children)
        {
            Root.Children.Add(child);
        }

        Save();
    }

    public static BookmarkItem CreateRoot()
    {
        return new BookmarkItem
        {
            Title = "收藏夹",
            Url = null,
            Children = new ObservableCollection<BookmarkItem>()
        };
    }

    private static BookmarkItem? FindParent(BookmarkItem current, BookmarkItem target)
    {
        foreach (var child in current.Children)
        {
            if (child == target)
            {
                return current;
            }

            var nested = FindParent(child, target);
            if (nested is not null)
            {
                return nested;
            }
        }

        return null;
    }

    private static IEnumerable<BookmarkItem> Walk(BookmarkItem item)
    {
        yield return item;
        foreach (var child in item.Children)
        {
            foreach (var nested in Walk(child))
            {
                yield return nested;
            }
        }
    }
}
