<!--
  优雅草豆芽浏览器（Youyacao Sprout Browser）
  产品来自成都市一颗优雅草科技有限公司
  优雅草软件大全
  www.youyacao.cn
  主程序：卓伊凡
  抖音号：zhuoivan
  微信号：yikeyouyacao
  QQ号：422108995
  优雅草科技官网：www.youyacao.com
  本产品是优雅草科技2026年12月31日年末发出的重磅产品之一
  世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力
-->

# 优雅草豆芽浏览器（Youyacao Sprout Browser）

**发布日期：2026年12月31日**  
**出品：成都市一颗优雅草科技有限公司**  
**优雅草软件大全：[www.youyacao.cn](https://www.youyacao.cn)**  
**官网：[www.youyacao.com](https://www.youyacao.com)**  
**主程序：卓伊凡**  
**抖音号：zhuoivan　微信号：yikeyouyacao　QQ号：422108995**

世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力。

优雅草豆芽浏览器，是优雅草科技 2026 年末推出的一款重磅收尾产品。我们自己长期使用浏览器办公，反复遇到推荐流、弹窗、后台常驻、标签难看清、关错页找不回这些问题，因此决定做一款真正给工作用的轻量浏览器。

它没有花哨的推荐流，没有弹窗广告，也没有一堆永远用不上的附加功能。打开就是干净的页面，把注意力留给文档、表格和会议。

本产品免费、无广告、纯净。窗口底部保留优雅草科技标识与官网入口，便于用户认识优雅草软件产品，也便于公司持续服务个人用户与企业客户。

## 产品定位

- 只在 Windows PC 桌面运行
- 默认全屏打开，标签默认在左侧，可切换到右侧、顶部、底部
- 左右侧栏同时显示页面标题和地址，方便当工作台使用
- 安装包走正规安装步骤，可自定义目录
- 关闭窗口即完全退出，不后台常驻

## 当前能力

- 多标签浏览，启动后默认最大化
- 收藏夹：收藏当前页、整理文件夹、上移下移、重命名、删除
- 导入 / 导出收藏夹，兼容 Chrome、Edge 常用的 HTML 书签文件
- 明显的“撤回标签”按钮，可恢复最近关闭的页面
- 右上角提供 **F12 审查**，方便开发者打开开发者工具
- 地址栏支持网址和搜索
- 后退、前进、刷新、新建 / 关闭标签
- 闲置标签会尽量挂起，标签过多时回收不活跃页面以降低内存
- 产品 Logo 使用 `logo.svg`，底部展示公司标识 `youyacao.png`

## 技术栈

- **操作系统**：Windows 10 / 11，仅 PC 桌面端
- **开发语言**：C#
- **界面框架**：WPF（Windows Presentation Foundation）
- **运行时**：.NET 8（`net8.0-windows`）
- **浏览内核**：Microsoft Edge WebView2 `1.0.4443.33`，使用系统 Chromium 内核，不捆绑整份浏览器引擎
- **开发者工具**：WebView2 DevTools，支持 `F12` 审查
- **本地数据**：JSON 保存设置与收藏夹；收藏夹支持 Netscape HTML 导入 / 导出
- **安装打包**：Inno Setup 6；正式包为 win-x64 自包含发布，最终用户不必单独安装 .NET
- **资源与标识**：产品 Logo 使用 `logo.svg`，公司标识使用 `youyacao.png`

## 安装

正式安装请运行安装包：

`installer\output\YouyacaoSproutBrowser-Setup-1.0.0.exe`

安装步骤符合常见 Windows 软件习惯：

1. 阅读产品说明
2. 自定义安装目录
3. 选择是否创建桌面快捷方式
4. 选择是否加入快捷任务栏
5. 选择是否设为默认浏览器
6. 安装完成后可选择是否立即运行

说明：

- Windows 10 / 11 不允许软件在未经确认时自行成为默认浏览器。勾选该项后，安装结束会打开系统“默认应用”设置，由使用者本人确认或拒绝。
- “加入快捷任务栏”会创建快捷方式并尝试固定到任务栏。若系统拦截自动固定，可从开始菜单手动固定。
- 运行需要 Microsoft Edge WebView2 Runtime。Windows 10 / 11 通常已自带；若未安装，安装程序会提示前往官方页面下载。

自行编译安装包：

```powershell
powershell -ExecutionPolicy Bypass -File tools\build-installer.ps1
```

开发调试：

```powershell
dotnet run --project src\YouyacaoSproutBrowser\YouyacaoSproutBrowser.csproj
```

需要 Windows 10 或更高版本。开发调试还需要 .NET 8 桌面运行时。正式安装包为 win-x64 自包含发布，最终用户不必单独安装 .NET。

## 快捷键

- `Ctrl+T` 新建标签页
- `Ctrl+W` 关闭当前标签页
- `Ctrl+Shift+T` 撤回上一个关闭的标签
- `Ctrl+D` 收藏 / 取消收藏当前页
- `Ctrl+Shift+O` 或 `Ctrl+Shift+B` 打开收藏夹
- `Ctrl+L` 聚焦地址栏
- `Ctrl+Tab` / `Ctrl+Shift+Tab` 切换标签
- `F5` 或 `Ctrl+R` 刷新
- `Alt+←` / `Alt+→` 后退 / 前进
- `F12` 或 `Ctrl+Shift+I` 打开审查工具

## 公司与支持

成都市一颗优雅草科技有限公司  
优雅草软件大全 · 优雅草科技软件产品  
无广告 · 纯净 · 免费  
软件大全：[www.youyacao.cn](https://www.youyacao.cn)  
官网：[www.youyacao.com](https://www.youyacao.com)  
主程序：卓伊凡  
抖音号：zhuoivan　微信号：yikeyouyacao　QQ号：422108995

本产品是优雅草科技 2026年12月31日年末发出的重磅产品之一。  
世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力。

底部保留公司标识，是为了让使用者知道产品来源，也便于优雅草科技继续开展企业服务，从而把个人版做得更稳、更长久。
