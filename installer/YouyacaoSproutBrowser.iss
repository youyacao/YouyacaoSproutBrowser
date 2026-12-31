; ============================================================================
; 优雅草豆芽浏览器（Youyacao Sprout Browser）
; 产品来自成都市一颗优雅草科技有限公司
; 优雅草软件大全
; www.youyacao.cn
; 主程序：卓伊凡
; 抖音号：zhuoivan
; 微信号：yikeyouyacao
; QQ号：422108995
; 优雅草科技官网：www.youyacao.com
; 本产品是优雅草科技2026年12月31日年末发出的重磅产品之一
; 世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力
; ============================================================================

#define MyAppName "优雅草豆芽浏览器"
#define MyAppNameEn "Youyacao Sprout Browser"
#define MyAppVersion "1.0.3"
#define MyAppPublisher "优雅草科技"
#define MyAppURL "https://www.youyacao.cn"
#define MyAppExeName "YouyacaoSproutBrowser.exe"

[Setup]
AppId={{8F3C2A71-6B14-4E9A-9C55-2D7B8E1A4F20}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\Youyacao\SproutBrowser
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
LicenseFile=NOTICE.txt
OutputDir=output
OutputBaseFilename=YouyacaoSproutBrowser-Setup-1.0.3
SetupIconFile=..\src\YouyacaoSproutBrowser\Assets\app.ico
WizardImageFile=wizard.bmp
WizardSmallImageFile=wizard-small.bmp
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
VersionInfoCompany={#MyAppPublisher}
VersionInfoProductName={#MyAppName}
VersionInfoVersion={#MyAppVersion}
VersionInfoCopyright=Copyright (C) 2026 优雅草科技
MinVersion=10.0
ShowLanguageDialog=no

[Languages]
Name: "chinesesimp"; MessagesFile: "compiler:Default.isl"

[Messages]
SetupAppTitle=安装
SetupWindowTitle=安装 - {#MyAppName}
WelcomeLabel1=欢迎安装 [name]
WelcomeLabel2=这将在您的计算机上安装 [name/ver]。%n%n本产品由优雅草科技于 2026 年 12 月 31 日发布，免费、无广告、纯净。建议在继续之前关闭其他应用程序。
LicenseLabel=请阅读以下说明，然后继续安装。
LicenseLabel3=请阅读以下合规说明。继续安装即表示您已了解这些内容。
LicenseAccepted=我已阅读并同意(&A)
LicenseNotAccepted=我不同意(&D)
WizardSelectDir=选择安装目录
SelectDirDesc=您希望将 [name] 安装在哪里？
SelectDirLabel3=安装程序将把 [name] 安装到下列文件夹。若要安装到其他文件夹，请单击“浏览”。
SelectDirBrowseLabel=若要继续，请单击“下一步”。若要选择其他文件夹，请单击“浏览”。
DiskSpaceGBLabel=至少需要 [gb] GB 可用磁盘空间。
DiskSpaceMBLabel=至少需要 [mb] MB 可用磁盘空间。
WizardSelectTasks=选择附加任务
SelectTasksDesc=您希望安装程序执行哪些附加任务？
SelectTasksLabel2=请选择安装 [name] 时希望执行的附加任务，然后单击“下一步”。
WizardReady=准备安装
ReadyLabel1=安装程序已准备好开始安装 [name]。
ReadyLabel2a=单击“安装”继续。若要复查或更改设置，请单击“上一步”。
WizardInstalling=正在安装
InstallingLabel=请稍候，安装程序正在安装 [name]。
FinishedHeadingLabel=正在完成 [name] 安装向导
FinishedLabel=安装程序已在您的计算机上安装了 [name]。
ClickFinish=单击“完成”退出安装程序。
ButtonBack=< 上一步(&B)
ButtonNext=下一步(&N) >
ButtonInstall=安装(&I)
ButtonFinish=完成(&F)
ButtonCancel=取消
ButtonBrowse=浏览(&B)...
ConfirmUninstall=您确认要完全移除 %1 及其所有组件吗？

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "快捷方式："; Flags: checkedonce
Name: "taskbaricon"; Description: "加入快捷任务栏"; GroupDescription: "快捷方式："; Flags: checkedonce
Name: "defaultbrowser"; Description: "设为默认浏览器（安装后由 Windows 设置页确认）"; GroupDescription: "浏览器选项："; Flags: checkedonce

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "pin-taskbar.ps1"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\卸载 {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser"; ValueType: string; ValueName: ""; ValueData: "{#MyAppName}"; Flags: uninsdeletekey
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities"; ValueType: string; ValueName: "ApplicationName"; ValueData: "{#MyAppName}"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "优雅草科技出品的免费纯净工作浏览器"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities"; ValueType: string; ValueName: "ApplicationIcon"; ValueData: "{app}\{#MyAppExeName},0"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities\Startmenu"; ValueType: string; ValueName: "StartMenuInternet"; ValueData: "YouyacaoSproutBrowser"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities\URLAssociations"; ValueType: string; ValueName: "http"; ValueData: "YouyacaoSproutBrowser.Url"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities\URLAssociations"; ValueType: string; ValueName: "https"; ValueData: "YouyacaoSproutBrowser.Url"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities\FileAssociations"; ValueType: string; ValueName: ".htm"; ValueData: "YouyacaoSproutBrowser.Html"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities\FileAssociations"; ValueType: string; ValueName: ".html"; ValueData: "YouyacaoSproutBrowser.Html"
Root: HKLM; Subkey: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"""
Root: HKLM; Subkey: "Software\RegisteredApplications"; ValueType: string; ValueName: "YouyacaoSproutBrowser"; ValueData: "Software\Clients\StartMenuInternet\YouyacaoSproutBrowser\Capabilities"; Flags: uninsdeletevalue
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Url"; ValueType: string; ValueName: ""; ValueData: "优雅草豆芽浏览器网页"; Flags: uninsdeletekey
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Url"; ValueType: string; ValueName: "URL Protocol"; ValueData: ""
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Url\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Url\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Html"; ValueType: string; ValueName: ""; ValueData: "优雅草豆芽浏览器 HTML 文档"; Flags: uninsdeletekey
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Html\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKLM; Subkey: "Software\Classes\YouyacaoSproutBrowser.Html\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""

[Run]
Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\pin-taskbar.ps1"" -ExePath ""{app}\{#MyAppExeName}"""; Tasks: taskbaricon; Flags: runhidden
Filename: "{cmd}"; Parameters: "/C start ms-settings:defaultapps"; Description: "打开 Windows 默认应用设置，确认是否设为默认浏览器"; Tasks: defaultbrowser; Flags: postinstall shellexec skipifsilent
Filename: "{app}\{#MyAppExeName}"; Description: "立即运行优雅草豆芽浏览器"; Flags: nowait postinstall skipifsilent unchecked

[Code]
function InitializeSetup(): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;
  if not RegKeyExists(HKLM, 'SOFTWARE\WOW6432Node\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}') and
     not RegKeyExists(HKCU, 'SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}') then
  begin
    if MsgBox('未检测到 Microsoft Edge WebView2 运行时。优雅草豆芽浏览器需要它才能打开网页。' + #13#10 + #13#10 +
              '是否现在打开官方下载页面？安装运行时后，请重新运行本安装程序。', mbConfirmation, MB_YESNO) = IDYES then
    begin
      ShellExec('open', 'https://developer.microsoft.com/microsoft-edge/webview2/', '', '', SW_SHOWNORMAL, ewNoWait, ResultCode);
    end;
  end;
end;
