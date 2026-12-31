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
using System.Windows.Input;
using Microsoft.Win32;
using YouyacaoSproutBrowser.Models;
using YouyacaoSproutBrowser.Services;

namespace YouyacaoSproutBrowser;

public partial class BookmarkManagerWindow : Window
{
    private readonly BookmarkStore _store;

    public BookmarkManagerWindow(BookmarkStore store)
    {
        _store = store;
        InitializeComponent();
        Reload();
    }

    public event EventHandler<string>? OpenRequested;

    private BookmarkItem? Selected => BookmarkTree.SelectedItem as BookmarkItem;

    private void Reload()
    {
        BookmarkTree.ItemsSource = null;
        BookmarkTree.ItemsSource = _store.Root.Children;
    }

    private void Open_Click(object sender, RoutedEventArgs e) => OpenSelected();

    private void BookmarkTree_MouseDoubleClick(object sender, MouseButtonEventArgs e) => OpenSelected();

    private void OpenSelected()
    {
        if (Selected is { IsFolder: false, Url: { Length: > 0 } url })
        {
            OpenRequested?.Invoke(this, url);
        }
    }

    private void AddFolder_Click(object sender, RoutedEventArgs e)
    {
        var prompt = new PromptWindow("新建文件夹", "文件夹名称", "新建文件夹") { Owner = this };
        if (prompt.ShowDialog() != true || string.IsNullOrWhiteSpace(prompt.Value))
        {
            return;
        }

        var parent = Selected is { IsFolder: true } folder ? folder : _store.Root;
        _store.AddFolder(prompt.Value, parent);
        Reload();
    }

    private void Rename_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is null)
        {
            return;
        }

        var prompt = new PromptWindow("重命名", "新的名称", Selected.Title) { Owner = this };
        if (prompt.ShowDialog() != true || string.IsNullOrWhiteSpace(prompt.Value))
        {
            return;
        }

        Selected.Title = prompt.Value;
        _store.Save();
        Reload();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is null)
        {
            return;
        }

        if (MessageBox.Show(this, $"确定删除“{Selected.Title}”吗？", "收藏夹", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        _store.Remove(Selected);
        Reload();
    }

    private void MoveUp_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not null && _store.Move(Selected, -1))
        {
            Reload();
        }
    }

    private void MoveDown_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not null && _store.Move(Selected, 1))
        {
            Reload();
        }
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "导入收藏夹",
            Filter = "HTML 收藏夹 (*.html;*.htm)|*.html;*.htm|所有文件 (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            var imported = BookmarkHtml.Import(dialog.FileName);
            var replace = MessageBox.Show(
                this,
                "选择“是”将替换当前收藏夹，选择“否”将合并到现有收藏夹。",
                "导入收藏夹",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);
            if (replace == MessageBoxResult.Cancel)
            {
                return;
            }

            if (replace == MessageBoxResult.Yes)
            {
                _store.ReplaceAll(imported);
            }
            else
            {
                _store.Merge(imported);
            }

            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "导入失败：\n" + ex.Message, "收藏夹", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "导出收藏夹",
            Filter = "HTML 收藏夹 (*.html)|*.html",
            FileName = "youyacao-sprout-bookmarks.html"
        };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            BookmarkHtml.Export(_store.Root, dialog.FileName);
            MessageBox.Show(this, "收藏夹已导出。", "收藏夹", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "导出失败：\n" + ex.Message, "收藏夹", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
