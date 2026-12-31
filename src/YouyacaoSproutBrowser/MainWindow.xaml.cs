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
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using YouyacaoSproutBrowser.Models;
using YouyacaoSproutBrowser.Services;

namespace YouyacaoSproutBrowser;

public partial class MainWindow : Window
{
    private const int MaxLiveViews = 10;
    private const int MaxClosedTabs = 25;
    private readonly ObservableCollection<BrowserTab> _tabs = [];
    private readonly Stack<ClosedTabRecord> _closedTabs = [];
    private readonly BookmarkStore _bookmarks = new();
    private readonly AppSettings _settings;
    private readonly DispatcherTimer _suspendTimer;
    private CoreWebView2Environment? _environment;
    private BrowserTab? _activeTab;
    private BookmarkManagerWindow? _bookmarkManager;
    private AppearanceWindow? _appearanceWindow;
    private SettingsWindow? _settingsWindow;
    private SessionState _session = new();
    private readonly DispatcherTimer _sessionTimer;
    private bool _syncingSelection;
    private bool _ready;
    private bool _restoringSession;

    public MainWindow()
    {
        _settings = SettingsStore.Load();
        _bookmarks.Load();
        _bookmarks.Changed += (_, _) => Dispatcher.Invoke(RefreshBookmarkBar);
        InitializeComponent();
        RestoreWindowPlacement();
        TabList.ItemsSource = _tabs;
        ApplyTabDock(_settings.TabDock, persist: false);
        ApplySearchEngine(_settings.SearchEngine, persist: false);
        RefreshBookmarkBar();
        UpdateRestoreButton();
        ApplyThemeBackground();

        _suspendTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(20) };
        _suspendTimer.Tick += async (_, _) => await SuspendIdleTabsAsync();
        _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _sessionTimer.Tick += (_, _) => PersistLiveSession(cleanExit: false);
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_ready)
        {
            return;
        }

        try
        {
            AppPaths.EnsureCreated();
            _environment = await CoreWebView2Environment.CreateAsync(userDataFolder: AppPaths.WebViewUserData);
            _ready = true;
            _suspendTimer.Start();
            _session = SessionStore.Load();
            var crashed = !_session.CleanExit && _session.LiveTabs.Count > 0;
            _session.CleanExit = false;
            SessionStore.Save(_session);
            await RestoreStartupTabsAsync(crashed);
            _sessionTimer.Start();
            PersistLiveSession(cleanExit: false);
            AddressBox.Focus();
            AddressBox.SelectAll();
        }
        catch (WebView2RuntimeNotFoundException)
        {
            MessageBox.Show(
                this,
                "未检测到 Microsoft Edge WebView2 运行时。请先安装后再打开优雅草豆芽浏览器。",
                "优雅草豆芽浏览器",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "浏览器启动失败：\n" + ex.Message, "优雅草豆芽浏览器", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _suspendTimer.Stop();
        _sessionTimer.Stop();
        CaptureWindowPlacement();
        SettingsStore.Save(_settings);
        PersistLiveSession(cleanExit: true);
        DisposeAllTabs();
    }

    private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        var ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        var alt = Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);

        if (ctrl && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) && e.Key == Key.T)
        {
            e.Handled = true;
            await CreateTabAsync(activate: true);
            AddressBox.Focus();
            AddressBox.SelectAll();
        }
        else if (ctrl && e.Key == Key.W)
        {
            e.Handled = true;
            if (_activeTab is not null)
            {
                await CloseTabAsync(_activeTab);
            }
        }
        else if (ctrl && Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) && e.Key == Key.T)
        {
            e.Handled = true;
            await RestoreClosedTabAsync();
        }
        else if (ctrl && e.Key == Key.D)
        {
            e.Handled = true;
            ToggleCurrentBookmark();
        }
        else if (ctrl && Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) && e.Key is Key.O or Key.B)
        {
            e.Handled = true;
            OpenBookmarkManager();
        }
        else if (e.Key == Key.F12 || (ctrl && Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) && e.Key == Key.I))
        {
            e.Handled = true;
            OpenDevTools();
        }
        else if (ctrl && e.Key == Key.L)
        {
            e.Handled = true;
            AddressBox.Focus();
            AddressBox.SelectAll();
        }
        else if (ctrl && e.Key == Key.K)
        {
            e.Handled = true;
            FocusSearchBox();
        }
        else if (ctrl && e.Key == Key.Tab)
        {
            e.Handled = true;
            ActivateRelativeTab(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1);
        }
        else if (e.Key == Key.F5 || (ctrl && e.Key == Key.R))
        {
            e.Handled = true;
            ReloadActiveTab();
        }
        else if (alt && e.Key == Key.Left)
        {
            e.Handled = true;
            GoBack();
        }
        else if (alt && e.Key == Key.Right)
        {
            e.Handled = true;
            GoForward();
        }
        else if (e.Key == Key.Escape && _activeTab?.IsLoading == true)
        {
            _activeTab.View?.CoreWebView2?.Stop();
        }
    }

    private async void NewTabButton_Click(object sender, RoutedEventArgs e)
    {
        await CreateTabAsync(activate: true);
        AddressBox.Focus();
        AddressBox.SelectAll();
    }

    private async void CloseTabButton_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is Button { Tag: BrowserTab tab })
        {
            await CloseTabAsync(tab);
        }
    }

    private async void TabItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Middle && sender is ListBoxItem { DataContext: BrowserTab tab })
        {
            e.Handled = true;
            await CloseTabAsync(tab);
        }
    }

    private async void TabList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_syncingSelection || TabList.SelectedItem is not BrowserTab tab)
        {
            return;
        }

        await ActivateTabAsync(tab);
    }

    private void AddressBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateAddressPlaceholder();
    }

    private async void AddressBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || _activeTab is null)
        {
            return;
        }

        e.Handled = true;
        await NavigateActiveAsync(AddressBox.Text);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateSearchPlaceholder();
    }

    private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;
        await SearchActiveAsync(SearchBox.Text);
    }

    private async void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        await SearchActiveAsync(SearchBox.Text);
    }

    private void BaiduEngineButton_Click(object sender, RoutedEventArgs e) => ApplySearchEngine(SearchEngine.Baidu, persist: true);

    private void BingEngineButton_Click(object sender, RoutedEventArgs e) => ApplySearchEngine(SearchEngine.Bing, persist: true);

    private void BackButton_Click(object sender, RoutedEventArgs e) => GoBack();

    private void ForwardButton_Click(object sender, RoutedEventArgs e) => GoForward();

    private void ReloadButton_Click(object sender, RoutedEventArgs e) => ReloadActiveTab();

    private async void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        if (_activeTab is null)
        {
            return;
        }

        await EnsureTabViewAsync(_activeTab);
        if (!string.IsNullOrWhiteSpace(_settings.HomePage))
        {
            await NavigateActiveAsync(_settings.HomePage);
            return;
        }

        ShowNewTab(_activeTab);
        UpdateChrome();
    }

    private void DockLeft_Click(object sender, RoutedEventArgs e) => ApplyTabDock(TabDock.Left, persist: true);

    private void DockRight_Click(object sender, RoutedEventArgs e) => ApplyTabDock(TabDock.Right, persist: true);

    private void DockTop_Click(object sender, RoutedEventArgs e) => ApplyTabDock(TabDock.Top, persist: true);

    private void DockBottom_Click(object sender, RoutedEventArgs e) => ApplyTabDock(TabDock.Bottom, persist: true);

    private void RailSplitter_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
    {
        if (_settings.TabDock is TabDock.Left or TabDock.Right)
        {
            _settings.RailSize = Math.Clamp(TabRail.ActualWidth, 200, 420);
            SettingsStore.Save(_settings);
        }
    }

    private async Task<BrowserTab> CreateTabAsync(bool activate, string? url = null)
    {
        var tab = new BrowserTab();
        _tabs.Add(tab);
        await EnsureTabViewAsync(tab);

        if (string.IsNullOrWhiteSpace(url))
        {
            ShowNewTab(tab);
        }
        else
        {
            tab.Url = url;
            tab.View?.CoreWebView2?.Navigate(url);
        }

        if (activate)
        {
            await ActivateTabAsync(tab);
        }
        else
        {
            HideTabView(tab);
        }

        await TrimLiveViewsAsync();
        return tab;
    }

    private async Task EnsureTabViewAsync(BrowserTab tab)
    {
        if (_environment is null)
        {
            return;
        }

        if (tab.View is not null && tab.View.CoreWebView2 is not null)
        {
            tab.IsDiscarded = false;
            return;
        }

        var view = new WebView2
        {
            DefaultBackgroundColor = System.Drawing.Color.Transparent
        };
        tab.View = view;
        tab.IsDiscarded = false;
        PageHost.Children.Add(view);
        view.Visibility = Visibility.Hidden;

        await view.EnsureCoreWebView2Async(_environment);
        ConfigureView(tab, view);

        if (!tab.IsNewTab && !string.IsNullOrWhiteSpace(tab.Url))
        {
            view.CoreWebView2.Navigate(tab.Url);
        }
        else
        {
            ShowNewTab(tab);
        }
    }

    private void ConfigureView(BrowserTab tab, WebView2 view)
    {
        var core = view.CoreWebView2;
        try
        {
            core.SetVirtualHostNameToFolderMapping(
                AppPaths.AssetHostName,
                AppPaths.AssetsDirectory,
                CoreWebView2HostResourceAccessKind.Allow);
        }
        catch (ArgumentException)
        {
            // Mapping is applied once per WebView.
        }

        core.Settings.AreDefaultContextMenusEnabled = true;
        core.Settings.AreDevToolsEnabled = true;
        core.Settings.IsStatusBarEnabled = false;
        core.Settings.AreBrowserAcceleratorKeysEnabled = true;
        core.Settings.IsZoomControlEnabled = true;

        core.DocumentTitleChanged += (_, _) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.Title = string.IsNullOrWhiteSpace(core.DocumentTitle) ? tab.DisplayUrl : core.DocumentTitle;
                if (tab.IsActive)
                {
                    UpdateWindowTitle();
                }
            });
        };

        core.FaviconChanged += async (_, _) =>
        {
            try
            {
                await using var stream = await core.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png);
                if (stream is null)
                {
                    return;
                }

                await using var memory = new MemoryStream();
                await stream.CopyToAsync(memory);
                memory.Position = 0;
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = memory;
                image.EndInit();
                image.Freeze();
                await Dispatcher.InvokeAsync(() => tab.Favicon = image);
            }
            catch
            {
                // Favicon is optional.
            }
        };

        core.NavigationStarting += (_, args) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.IsLoading = true;
                if (!string.IsNullOrWhiteSpace(args.Uri) && !args.Uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    tab.Url = args.Uri;
                }

                if (tab.IsActive)
                {
                    UpdateChrome();
                }
            });
        };

        core.NavigationCompleted += (_, _) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.IsLoading = false;
                tab.CanGoBack = core.CanGoBack;
                tab.CanGoForward = core.CanGoForward;
                if (!string.IsNullOrWhiteSpace(core.Source) && !core.Source.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    tab.Url = core.Source;
                }

                if (tab.IsActive)
                {
                    UpdateChrome();
                }
            });
        };

        core.HistoryChanged += (_, _) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.CanGoBack = core.CanGoBack;
                tab.CanGoForward = core.CanGoForward;
                if (tab.IsActive)
                {
                    UpdateChrome();
                }
            });
        };

        core.NewWindowRequested += async (_, args) =>
        {
            var deferral = args.GetDeferral();
            try
            {
                if (IsPopupRequest(args))
                {
                    var popup = new PopupWindow(_environment!) { Owner = this };
                    popup.Show();
                    await popup.AttachAsync();
                    args.NewWindow = popup.Core;
                }
                else
                {
                    args.Handled = true;
                    await CreateTabAsync(activate: true, url: args.Uri);
                }
            }
            finally
            {
                deferral.Complete();
            }
        };

        core.PermissionRequested += (_, args) =>
        {
            if (args.PermissionKind is CoreWebView2PermissionKind.Camera or CoreWebView2PermissionKind.Microphone)
            {
                var kind = args.PermissionKind == CoreWebView2PermissionKind.Camera ? "摄像头" : "麦克风";
                var result = MessageBox.Show(
                    this,
                    $"页面请求使用{kind}，是否允许？",
                    "优雅草豆芽浏览器",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                args.State = result == MessageBoxResult.Yes
                    ? CoreWebView2PermissionState.Allow
                    : CoreWebView2PermissionState.Deny;
                args.Handled = true;
            }
        };

        core.ProcessFailed += (_, _) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.Title = "页面已停止";
                tab.IsLoading = false;
            });
        };
    }

    private static bool IsPopupRequest(CoreWebView2NewWindowRequestedEventArgs args)
    {
        return args.WindowFeatures.HasPosition || args.WindowFeatures.HasSize;
    }

    private void ShowNewTab(BrowserTab tab)
    {
        tab.Url = string.Empty;
        tab.Title = "新标签页";
        tab.Favicon = null;
        if (tab.View?.CoreWebView2 is null)
        {
            return;
        }

        try
        {
            tab.View.NavigateToString(NewTabPage.BuildHtml(ThemeService.Current, _settings.BackgroundOpacity));
        }
        catch (ArgumentException)
        {
            // New tab HTML should stay small; ignore a rejected navigation instead of closing the browser.
        }
    }

    private async Task ActivateTabAsync(BrowserTab tab)
    {
        if (_activeTab == tab && tab.View?.Visibility == Visibility.Visible)
        {
            UpdateChrome();
            return;
        }

        if (_activeTab is not null && _activeTab != tab)
        {
            _activeTab.IsActive = false;
            HideTabView(_activeTab);
            await TrySuspendTabAsync(_activeTab);
        }

        await EnsureTabViewAsync(tab);
        ResumeTab(tab);

        _activeTab = tab;
        tab.IsActive = true;
        tab.LastActiveUtc = DateTime.UtcNow;
        if (tab.View is not null)
        {
            tab.View.Visibility = Visibility.Visible;
            tab.View.Focus();
        }

        _syncingSelection = true;
        TabList.SelectedItem = tab;
        _syncingSelection = false;
        UpdateChrome();
    }

    private async Task CloseTabAsync(BrowserTab tab)
    {
        var index = _tabs.IndexOf(tab);
        if (index < 0)
        {
            return;
        }

        RememberClosedTab(tab);
        _tabs.Remove(tab);
        DisposeTab(tab);
        UpdateRestoreButton();

        if (_tabs.Count == 0)
        {
            await CreateTabAsync(activate: true);
            return;
        }

        if (_activeTab == tab)
        {
            var next = _tabs[Math.Clamp(index, 0, _tabs.Count - 1)];
            await ActivateTabAsync(next);
        }
    }

    private async Task NavigateActiveAsync(string input)
    {
        if (_activeTab is null)
        {
            return;
        }

        var target = AddressResolver.Resolve(input, _settings.SearchEngine);
        if (string.IsNullOrWhiteSpace(target))
        {
            return;
        }

        await EnsureTabViewAsync(_activeTab);
        ResumeTab(_activeTab);
        _activeTab.Url = target;
        _activeTab.View?.CoreWebView2?.Navigate(target);
        PageHost.Focus();
    }

    private async Task SearchActiveAsync(string query)
    {
        var target = AddressResolver.BuildSearchUrl(query, _settings.SearchEngine);
        if (string.IsNullOrWhiteSpace(target) || _activeTab is null)
        {
            return;
        }

        await EnsureTabViewAsync(_activeTab);
        ResumeTab(_activeTab);
        _activeTab.Url = target;
        _activeTab.View?.CoreWebView2?.Navigate(target);
        PageHost.Focus();
    }

    private void ApplySearchEngine(SearchEngine engine, bool persist)
    {
        engine = AddressResolver.Normalize(engine);
        _settings.SearchEngine = engine;
        BaiduEngineButton.Background = engine == SearchEngine.Baidu
            ? (Brush)FindResource("AccentSoftBrush")
            : Brushes.Transparent;
        BingEngineButton.Background = engine == SearchEngine.Bing
            ? (Brush)FindResource("AccentSoftBrush")
            : Brushes.Transparent;
        SearchBox.ToolTip = engine == SearchEngine.Bing
            ? "使用必应快捷搜索，回车开始 (Ctrl+K)"
            : "使用百度快捷搜索，回车开始 (Ctrl+K)";
        if (persist)
        {
            SettingsStore.Save(_settings);
        }
    }

    private void FocusSearchBox()
    {
        SearchBox.Focus();
        SearchBox.SelectAll();
    }

    private void GoBack()
    {
        if (_activeTab?.View?.CoreWebView2?.CanGoBack == true)
        {
            _activeTab.View.CoreWebView2.GoBack();
        }
    }

    private void GoForward()
    {
        if (_activeTab?.View?.CoreWebView2?.CanGoForward == true)
        {
            _activeTab.View.CoreWebView2.GoForward();
        }
    }

    private void ReloadActiveTab()
    {
        if (_activeTab is null)
        {
            return;
        }

        if (_activeTab.IsNewTab)
        {
            ShowNewTab(_activeTab);
            return;
        }

        _activeTab.View?.CoreWebView2?.Reload();
    }

    private void ActivateRelativeTab(int offset)
    {
        if (_tabs.Count == 0 || _activeTab is null)
        {
            return;
        }

        var index = _tabs.IndexOf(_activeTab);
        var next = (index + offset + _tabs.Count) % _tabs.Count;
        TabList.SelectedItem = _tabs[next];
    }

    private void HideTabView(BrowserTab tab)
    {
        if (tab.View is not null)
        {
            tab.View.Visibility = Visibility.Hidden;
        }
    }

    private async Task TrySuspendTabAsync(BrowserTab tab)
    {
        var core = tab.View?.CoreWebView2;
        if (core is null || tab.IsActive)
        {
            return;
        }

        try
        {
            core.MemoryUsageTargetLevel = CoreWebView2MemoryUsageTargetLevel.Low;
            await core.TrySuspendAsync();
        }
        catch
        {
            // Suspend is best-effort; the tab remains usable either way.
        }
    }

    private static void ResumeTab(BrowserTab tab)
    {
        var core = tab.View?.CoreWebView2;
        if (core is null)
        {
            return;
        }

        try
        {
            if (core.IsSuspended)
            {
                core.Resume();
            }

            core.MemoryUsageTargetLevel = CoreWebView2MemoryUsageTargetLevel.Normal;
        }
        catch
        {
            // Resume is best-effort.
        }
    }

    private async Task SuspendIdleTabsAsync()
    {
        foreach (var tab in _tabs.Where(t => !t.IsActive))
        {
            await TrySuspendTabAsync(tab);
        }

        await TrimLiveViewsAsync();
    }

    private async Task TrimLiveViewsAsync()
    {
        var live = _tabs.Where(t => t.View is not null).OrderBy(t => t.LastActiveUtc).ToList();
        while (live.Count > MaxLiveViews)
        {
            var victim = live.FirstOrDefault(t => !t.IsActive);
            if (victim is null)
            {
                break;
            }

            DiscardTabView(victim);
            live.Remove(victim);
        }

        await Task.CompletedTask;
    }

    private void DiscardTabView(BrowserTab tab)
    {
        if (tab.View is null || tab.IsActive)
        {
            return;
        }

        PageHost.Children.Remove(tab.View);
        tab.View.Dispose();
        tab.View = null;
        tab.IsDiscarded = true;
        tab.IsLoading = false;
    }

    private void DisposeTab(BrowserTab tab)
    {
        if (tab.View is null)
        {
            return;
        }

        PageHost.Children.Remove(tab.View);
        tab.View.Dispose();
        tab.View = null;
    }

    private void DisposeAllTabs()
    {
        foreach (var tab in _tabs.ToList())
        {
            DisposeTab(tab);
        }
    }

    private void ApplyTabDock(TabDock dock, bool persist)
    {
        _settings.TabDock = dock;
        var vertical = dock is TabDock.Left or TabDock.Right;
        var railSize = Math.Clamp(_settings.RailSize, 200, 420);

        Grid.SetRow(TabRail, 0);
        Grid.SetColumn(TabRail, 0);
        Grid.SetRowSpan(TabRail, 1);
        Grid.SetColumnSpan(TabRail, 1);
        Grid.SetRow(RailSplitter, 0);
        Grid.SetColumn(RailSplitter, 0);
        Grid.SetRowSpan(RailSplitter, 1);
        Grid.SetColumnSpan(RailSplitter, 1);
        Grid.SetRow(MainPane, 0);
        Grid.SetColumn(MainPane, 0);
        Grid.SetRowSpan(MainPane, 1);
        Grid.SetColumnSpan(MainPane, 1);

        TabRail.Width = double.NaN;
        TabRail.Height = double.NaN;
        TabRail.BorderThickness = new Thickness(0);
        RailSplitter.Visibility = Visibility.Visible;

        if (vertical)
        {
            TabList.ItemTemplate = (DataTemplate)FindResource("VerticalTabTemplate");
            TabList.ItemsPanel = CreateVerticalPanel();
            ScrollViewer.SetHorizontalScrollBarVisibility(TabList, ScrollBarVisibility.Disabled);
            ScrollViewer.SetVerticalScrollBarVisibility(TabList, ScrollBarVisibility.Auto);
            DockPanel.SetDock(BrandHeader, Dock.Top);
            BrandHeader.Visibility = Visibility.Visible;
            BrandHeader.Orientation = Orientation.Horizontal;
            DockPanel.SetDock(NewTabButton, Dock.Top);
            NewTabButton.Margin = new Thickness(10, 8, 10, 6);
            NewTabButton.HorizontalAlignment = HorizontalAlignment.Stretch;
            TabRail.Width = railSize;
            RailSplitter.Width = 4;
            RailSplitter.Height = double.NaN;
            RailSplitter.ResizeDirection = GridResizeDirection.Columns;
        }
        else
        {
            TabList.ItemTemplate = (DataTemplate)FindResource("HorizontalTabTemplate");
            TabList.ItemsPanel = CreateHorizontalPanel();
            ScrollViewer.SetHorizontalScrollBarVisibility(TabList, ScrollBarVisibility.Auto);
            ScrollViewer.SetVerticalScrollBarVisibility(TabList, ScrollBarVisibility.Disabled);
            BrandHeader.Visibility = Visibility.Collapsed;
            DockPanel.SetDock(NewTabButton, Dock.Left);
            NewTabButton.Margin = new Thickness(10, 8, 8, 8);
            NewTabButton.HorizontalAlignment = HorizontalAlignment.Left;
            TabRail.Height = 52;
            RailSplitter.Visibility = Visibility.Collapsed;
        }

        switch (dock)
        {
            case TabDock.Left:
                Grid.SetRow(TabRail, 0);
                Grid.SetColumn(TabRail, 0);
                Grid.SetRowSpan(TabRail, 3);
                Grid.SetRow(RailSplitter, 0);
                Grid.SetColumn(RailSplitter, 0);
                Grid.SetRowSpan(RailSplitter, 3);
                Grid.SetRow(MainPane, 0);
                Grid.SetColumn(MainPane, 1);
                Grid.SetRowSpan(MainPane, 3);
                Grid.SetColumnSpan(MainPane, 2);
                TabRail.BorderThickness = new Thickness(0, 0, 1, 0);
                RailSplitter.HorizontalAlignment = HorizontalAlignment.Right;
                break;
            case TabDock.Right:
                Grid.SetRow(MainPane, 0);
                Grid.SetColumn(MainPane, 0);
                Grid.SetRowSpan(MainPane, 3);
                Grid.SetColumnSpan(MainPane, 2);
                Grid.SetRow(RailSplitter, 0);
                Grid.SetColumn(RailSplitter, 2);
                Grid.SetRowSpan(RailSplitter, 3);
                Grid.SetRow(TabRail, 0);
                Grid.SetColumn(TabRail, 2);
                Grid.SetRowSpan(TabRail, 3);
                TabRail.BorderThickness = new Thickness(1, 0, 0, 0);
                RailSplitter.HorizontalAlignment = HorizontalAlignment.Left;
                break;
            case TabDock.Top:
                Grid.SetRow(TabRail, 0);
                Grid.SetColumn(TabRail, 0);
                Grid.SetColumnSpan(TabRail, 3);
                Grid.SetRow(MainPane, 1);
                Grid.SetColumn(MainPane, 0);
                Grid.SetRowSpan(MainPane, 2);
                Grid.SetColumnSpan(MainPane, 3);
                TabRail.BorderThickness = new Thickness(0, 0, 0, 1);
                break;
            case TabDock.Bottom:
                Grid.SetRow(MainPane, 0);
                Grid.SetColumn(MainPane, 0);
                Grid.SetRowSpan(MainPane, 2);
                Grid.SetColumnSpan(MainPane, 3);
                Grid.SetRow(TabRail, 2);
                Grid.SetColumn(TabRail, 0);
                Grid.SetColumnSpan(TabRail, 3);
                TabRail.BorderThickness = new Thickness(0, 1, 0, 0);
                break;
        }

        HighlightDockButtons(dock);
        if (persist)
        {
            SettingsStore.Save(_settings);
        }
    }

    private static ItemsPanelTemplate CreateVerticalPanel()
    {
        var factory = new FrameworkElementFactory(typeof(VirtualizingStackPanel));
        factory.SetValue(VirtualizingStackPanel.OrientationProperty, Orientation.Vertical);
        return new ItemsPanelTemplate(factory);
    }

    private static ItemsPanelTemplate CreateHorizontalPanel()
    {
        var factory = new FrameworkElementFactory(typeof(VirtualizingStackPanel));
        factory.SetValue(VirtualizingStackPanel.OrientationProperty, Orientation.Horizontal);
        return new ItemsPanelTemplate(factory);
    }

    private void HighlightDockButtons(TabDock dock)
    {
        SetDockButtonState(DockLeftButton, dock == TabDock.Left);
        SetDockButtonState(DockRightButton, dock == TabDock.Right);
        SetDockButtonState(DockTopButton, dock == TabDock.Top);
        SetDockButtonState(DockBottomButton, dock == TabDock.Bottom);
    }

    private void SetDockButtonState(Button button, bool active)
    {
        button.Background = active ? (Brush)FindResource("AccentBrush") : Brushes.Transparent;
        button.Foreground = active ? Brushes.White : (Brush)FindResource("TextSecondaryBrush");
        button.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
    }

    private void UpdateChrome()
    {
        if (_activeTab is null)
        {
            return;
        }

        AddressBox.Text = _activeTab.IsNewTab ? string.Empty : _activeTab.Url;
        UpdateAddressPlaceholder();
        BackButton.IsEnabled = _activeTab.CanGoBack;
        ForwardButton.IsEnabled = _activeTab.CanGoForward;
        LoadBar.Visibility = _activeTab.IsLoading ? Visibility.Visible : Visibility.Collapsed;
        UpdateBookmarkButton();
        UpdateRestoreButton();
        UpdateWindowTitle();
    }

    private void UpdateAddressPlaceholder()
    {
        AddressPlaceholder.Visibility = string.IsNullOrWhiteSpace(AddressBox.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void UpdateSearchPlaceholder()
    {
        SearchPlaceholder.Visibility = string.IsNullOrWhiteSpace(SearchBox.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void UpdateWindowTitle()
    {
        Title = _activeTab is null || _activeTab.IsNewTab
            ? "优雅草豆芽浏览器"
            : $"{_activeTab.Title} - 优雅草豆芽浏览器";
    }

    private void RestoreWindowPlacement()
    {
        Width = _settings.WindowWidth > 0 ? _settings.WindowWidth : 1280;
        Height = _settings.WindowHeight > 0 ? _settings.WindowHeight : 800;
        if (!double.IsNaN(_settings.WindowLeft) && !double.IsNaN(_settings.WindowTop))
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = _settings.WindowLeft;
            Top = _settings.WindowTop;
        }
        else
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        WindowState = _settings.WindowMaximized ? WindowState.Maximized : WindowState.Normal;
    }

    private async void RestoreTabButton_Click(object sender, RoutedEventArgs e) => await RestoreClosedTabAsync();

    private void BookmarkButton_Click(object sender, RoutedEventArgs e) => ToggleCurrentBookmark();

    private void BookmarkManagerButton_Click(object sender, RoutedEventArgs e) => OpenBookmarkManager();

    private void AppearanceButton_Click(object sender, RoutedEventArgs e) => OpenAppearance();

    private void SettingsButton_Click(object sender, RoutedEventArgs e) => OpenSettings();

    private void SaveStateButton_Click(object sender, RoutedEventArgs e) => SaveCurrentState();

    private void DevToolsButton_Click(object sender, RoutedEventArgs e) => OpenDevTools();

    private void BookmarkBar_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is ScrollViewer viewer)
        {
            viewer.ScrollToHorizontalOffset(viewer.HorizontalOffset - e.Delta);
            e.Handled = true;
        }
    }

    private void BookmarkBarItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: BookmarkItem item })
        {
            return;
        }

        if (item.IsFolder)
        {
            var owner = (Button)sender;
            Dispatcher.BeginInvoke(() => ShowBookmarkFolderMenu(owner, item));
            return;
        }

        if (!string.IsNullOrWhiteSpace(item.Url))
        {
            _ = NavigateActiveAsync(item.Url);
        }
    }

    private async void Footer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        await CreateTabAsync(activate: true, url: "https://www.youyacao.cn");
    }

    private void RememberClosedTab(BrowserTab tab)
    {
        _closedTabs.Push(new ClosedTabRecord
        {
            Title = tab.Title,
            Url = tab.IsNewTab ? string.Empty : tab.Url
        });

        while (_closedTabs.Count > MaxClosedTabs)
        {
            var items = _closedTabs.Reverse().Take(MaxClosedTabs).Reverse().ToArray();
            _closedTabs.Clear();
            foreach (var item in items)
            {
                _closedTabs.Push(item);
            }
        }
    }

    private async Task RestoreClosedTabAsync()
    {
        if (_closedTabs.Count == 0)
        {
            return;
        }

        var record = _closedTabs.Pop();
        UpdateRestoreButton();
        if (string.IsNullOrWhiteSpace(record.Url))
        {
            await CreateTabAsync(activate: true);
            return;
        }

        await CreateTabAsync(activate: true, url: record.Url);
    }

    private void UpdateRestoreButton()
    {
        RestoreTabButton.IsEnabled = _closedTabs.Count > 0;
        RestoreTabButton.Content = _closedTabs.Count > 0 ? $"撤回标签 ({_closedTabs.Count})" : "撤回标签";
    }

    private void ToggleCurrentBookmark()
    {
        if (_activeTab is null || _activeTab.IsNewTab || string.IsNullOrWhiteSpace(_activeTab.Url))
        {
            MessageBox.Show(this, "当前页面还不能收藏。", "收藏夹", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var existing = _bookmarks.FindByUrl(_activeTab.Url);
        if (existing is not null)
        {
            _bookmarks.Remove(existing);
        }
        else
        {
            _bookmarks.AddBookmark(_activeTab.Title, _activeTab.Url);
        }

        UpdateBookmarkButton();
        RefreshBookmarkBar();
    }

    private void UpdateBookmarkButton()
    {
        var bookmarked = _activeTab is not null &&
                         !_activeTab.IsNewTab &&
                         _bookmarks.FindByUrl(_activeTab.Url) is not null;
        BookmarkButton.Content = bookmarked ? "★ 已收藏" : "☆ 收藏";
    }

    private void OpenBookmarkManager()
    {
        if (_bookmarkManager is { IsVisible: true })
        {
            _bookmarkManager.Activate();
            return;
        }

        _bookmarkManager = new BookmarkManagerWindow(_bookmarks) { Owner = this };
        _bookmarkManager.OpenRequested += async (_, url) => await CreateTabAsync(activate: true, url: url);
        _bookmarkManager.Closed += (_, _) =>
        {
            _bookmarkManager = null;
            UpdateBookmarkButton();
            RefreshBookmarkBar();
        };
        _bookmarkManager.Show();
    }

    private void OpenAppearance()
    {
        if (_appearanceWindow is { IsVisible: true })
        {
            _appearanceWindow.Activate();
            return;
        }

        _appearanceWindow = new AppearanceWindow(_settings.BackgroundOpacity) { Owner = this };
        _appearanceWindow.ThemeSelected += (_, theme) => ApplyTheme(theme);
        _appearanceWindow.OpacityChanged += (_, opacity) => ApplyBackgroundOpacity(opacity);
        _appearanceWindow.Closed += (_, _) => _appearanceWindow = null;
        _appearanceWindow.Show();
    }

    private void OpenSettings()
    {
        if (_settingsWindow is { IsVisible: true })
        {
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(_settings.HomePage) { Owner = this };
        _settingsWindow.SaveStateRequested += (_, _) => SaveCurrentState();
        if (_settingsWindow.ShowDialog() == true)
        {
            var home = _settingsWindow.HomePage;
            _settings.HomePage = string.IsNullOrWhiteSpace(home) ? string.Empty : AddressResolver.Resolve(home, _settings.SearchEngine);
            SettingsStore.Save(_settings);
        }

        _settingsWindow = null;
    }

    private void ApplyTheme(AppTheme theme)
    {
        _settings.Theme = ThemeService.Normalize(theme);
        ThemeService.Apply(_settings.Theme);
        SettingsStore.Save(_settings);
        ApplyThemeBackground();
        ApplySearchEngine(_settings.SearchEngine, persist: false);
        HighlightDockButtons(_settings.TabDock);
        foreach (var tab in _tabs.Where(t => t.IsNewTab))
        {
            ShowNewTab(tab);
        }
    }

    private void ApplyBackgroundOpacity(double opacity)
    {
        _settings.BackgroundOpacity = ThemeService.NormalizeOpacity(opacity);
        SettingsStore.Save(_settings);
        ApplyThemeBackground();
        foreach (var tab in _tabs.Where(t => t.IsNewTab))
        {
            ShowNewTab(tab);
        }
    }

    private void ApplyThemeBackground()
    {
        ThemeBackgroundImage.Source = new BitmapImage(new Uri(ThemeService.GetBackgroundPackUri(_settings.Theme), UriKind.Absolute));
        ThemeBackgroundImage.Opacity = ThemeService.NormalizeOpacity(_settings.BackgroundOpacity);
        SetChromeOpacity(0.82);
    }

    private void SetChromeOpacity(double opacity)
    {
        SetBrushOpacity("RailGradientBrush", opacity);
        SetBrushOpacity("ToolbarGradientBrush", opacity);
        SetBrushOpacity("BarGradientBrush", opacity);
        SetBrushOpacity("WindowGradientBrush", 0.55);
    }

    private static void SetBrushOpacity(string key, double opacity)
    {
        if (Application.Current.TryFindResource(key) is not Brush brush)
        {
            return;
        }

        if (brush.IsFrozen)
        {
            brush = brush switch
            {
                LinearGradientBrush gradient => new LinearGradientBrush
                {
                    StartPoint = gradient.StartPoint,
                    EndPoint = gradient.EndPoint,
                    GradientStops = new GradientStopCollection(gradient.GradientStops.Select(stop => new GradientStop(stop.Color, stop.Offset)))
                },
                SolidColorBrush solid => new SolidColorBrush(solid.Color),
                _ => brush.CloneCurrentValue()
            };
            Application.Current.Resources[key] = brush;
        }

        if (!brush.IsFrozen)
        {
            brush.Opacity = opacity;
        }
    }

    private async Task RestoreStartupTabsAsync(bool crashed)
    {
        if (crashed)
        {
            var restore = MessageBox.Show(
                this,
                "检测上次异常关闭，是否恢复当时关闭的所有标签",
                "优雅草豆芽浏览器",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (restore)
            {
                await RestoreTabsAsync(_session.LiveTabs, _session.LiveActiveIndex);
                return;
            }
        }
        else if (_session.HasSavedState && _session.SavedTabs.Count > 0)
        {
            await RestoreTabsAsync(_session.SavedTabs, _session.SavedActiveIndex);
            return;
        }

        await CreateTabAsync(activate: true);
    }

    private async Task RestoreTabsAsync(IReadOnlyList<SessionTab> tabs, int activeIndex)
    {
        _restoringSession = true;
        try
        {
            if (tabs.Count == 0)
            {
                await CreateTabAsync(activate: true);
                return;
            }

            BrowserTab? active = null;
            for (var i = 0; i < tabs.Count; i++)
            {
                var record = tabs[i];
                var tab = await CreateTabAsync(activate: false, url: string.IsNullOrWhiteSpace(record.Url) ? null : record.Url);
                if (!string.IsNullOrWhiteSpace(record.Title))
                {
                    tab.Title = record.Title;
                }

                if (i == Math.Clamp(activeIndex, 0, tabs.Count - 1))
                {
                    active = tab;
                }
            }

            await ActivateTabAsync(active ?? _tabs[0]);
        }
        finally
        {
            _restoringSession = false;
            PersistLiveSession(cleanExit: false);
        }
    }

    private void SaveCurrentState()
    {
        _session.SavedTabs = CaptureTabs();
        _session.SavedActiveIndex = Math.Max(0, _tabs.IndexOf(_activeTab ?? _tabs.FirstOrDefault()!));
        _session.HasSavedState = _session.SavedTabs.Count > 0;
        PersistLiveSession(cleanExit: false);
        MessageBox.Show(this, "当前打开的标签已保存，下次启动浏览器时会自动恢复。", "保存状态", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void PersistLiveSession(bool cleanExit)
    {
        if ((!_ready && !cleanExit) || _restoringSession)
        {
            return;
        }

        _session.LiveTabs = CaptureTabs();
        _session.LiveActiveIndex = Math.Max(0, _tabs.IndexOf(_activeTab ?? _tabs.FirstOrDefault()!));
        _session.CleanExit = cleanExit;
        SessionStore.Save(_session);
    }

    private List<SessionTab> CaptureTabs()
    {
        return _tabs.Select(tab => new SessionTab
        {
            Title = tab.Title,
            Url = tab.IsNewTab ? string.Empty : tab.Url
        }).ToList();
    }

    private void RefreshBookmarkBar()
    {
        var items = _bookmarks.GetBarItems();
        BookmarkBarList.ItemsSource = null;
        BookmarkBarList.ItemsSource = items;
        BookmarkBarEmpty.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        BookmarkBarList.Visibility = items.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ShowBookmarkFolderMenu(Button owner, BookmarkItem folder)
    {
        var menu = new ContextMenu();
        FillBookmarkMenu(menu.Items, folder);
        if (menu.Items.Count == 0)
        {
            menu.Items.Add(new MenuItem { Header = "空文件夹", IsEnabled = false });
        }

        menu.PlacementTarget = owner;
        menu.IsOpen = true;
    }

    private void FillBookmarkMenu(ItemCollection items, BookmarkItem folder)
    {
        foreach (var child in folder.Children)
        {
            if (child.IsFolder)
            {
                var nested = new MenuItem { Header = child.Title };
                FillBookmarkMenu(nested.Items, child);
                if (nested.Items.Count == 0)
                {
                    nested.Items.Add(new MenuItem { Header = "空文件夹", IsEnabled = false });
                }

                items.Add(nested);
                continue;
            }

            var entry = new MenuItem { Header = child.Title, Tag = child.Url, ToolTip = child.Url };
            entry.Click += async (_, _) =>
            {
                if (entry.Tag is string url && !string.IsNullOrWhiteSpace(url))
                {
                    await NavigateActiveAsync(url);
                }
            };
            items.Add(entry);
        }
    }

    private void OpenDevTools()
    {
        var core = _activeTab?.View?.CoreWebView2;
        if (core is null)
        {
            return;
        }

        core.OpenDevToolsWindow();
    }

    private void CaptureWindowPlacement()
    {
        _settings.WindowMaximized = WindowState == WindowState.Maximized;
        var bounds = WindowState == WindowState.Normal ? new Rect(Left, Top, Width, Height) : RestoreBounds;
        _settings.WindowLeft = bounds.Left;
        _settings.WindowTop = bounds.Top;
        _settings.WindowWidth = bounds.Width;
        _settings.WindowHeight = bounds.Height;
        if (_settings.TabDock is TabDock.Left or TabDock.Right && TabRail.ActualWidth > 0)
        {
            _settings.RailSize = Math.Clamp(TabRail.ActualWidth, 200, 420);
        }
    }
}
