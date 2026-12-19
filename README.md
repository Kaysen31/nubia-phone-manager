# 努比亚手机管理器 2.3 · 非官方

Windows x64 上通过 ADB 浏览手机相册和常用文档，按需把文件复制或移动到电脑。项目独立开发，与努比亚及其关联公司无隶属或授权关系。品牌名仅用于说明适配对象。

## 程序预览

**原版启动画面**

下图展示原版界面。开源版启动画面使用自制相机图标。

![原版程序启动画面](preview/opening-preview.png)

**文件管理界面**

界面中的文件名、大小和日期均为虚构的演示数据。

![文件管理界面，使用虚构文件](preview/manager-preview.png)

## 开发机型与兼容范围

本项目最初针对 **努比亚 Z60 Ultra 摄影师版** 开发。通过 ADB 核对的开发机配置如下。

| 项目 | 开发机配置 |
| --- | --- |
| 型号代码 | `NX721J` |
| 系统版本 | MyOS 14.5，完整版本 `MyOS14.5.6MR9_NX721J_PRO` |
| Android 版本 | Android 14（API 34） |

上述配置是原版的开发基准。公开版已通过构建和开场自测，尚未完成真机传输复测。其他努比亚机型、其他 MyOS 或 Android 版本的兼容性均未确认。构建所用 API 级别仅说明构建配置，不构成设备兼容承诺。

## 功能与边界

- 镜头开场动画播放后点击「开始使用」，也可以按 Esc 跳过。WebView2 不可用时回到主界面。
- 在后台读取相机目录及其「视频」子目录，生成图片与 MP4 缩略图。下载、文档等常用目录按扩展名筛选，完整规则见 Album.java 和 Album.cs。部分系统目录受 Android 权限限制。
- 支持筛选、搜索、复制到电脑和拖放到资源管理器。重名文件自动加序号。仅打开可信文件。
- **移动会永久删除手机原件**。确认后逐个复制，检查长度和 SHA-256，一致后才尝试删除；中断时已完成的项目不会回滚。请先备份，不要在移动期间编辑文件。首次使用建议只测试复制。
- 可选助手轮询指定设备，接入时打开或刷新管理器。不会注册计划任务、修改启动项或自动移动文件。

## 从源码构建

在 Windows 10/11 x64 安装 .NET Framework 4.8、[JDK 17](https://adoptium.net/temurin/releases/?version=17)、[Android SDK](https://developer.android.com/tools/sdkmanager) 的 platforms;android-35、build-tools;35.0.0 和 [platform-tools](https://developer.android.com/tools/releases/platform-tools)。开场需要 [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)。

设置 JAVA_HOME 指向 JDK 根目录，ANDROID_HOME 指向 SDK 根目录。将源码放入独立目录，使用 PowerShell 7 在仓库根目录运行：

```powershell
.\build.ps1
```

首次构建从 [NuGet](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2535.41) 下载固定版本的 WebView2 SDK 并检查 SHA-256。构建脚本依次编译 Android 端 DEX、WinForms 管理器、开场程序和助手，再运行 Tests.cs。输出在 build 目录。无需从其他电脑提取 DLL、图标或 EXE。若项目路径含逗号，建议移至不含逗号的目录再编译。

## 连接与使用

1. 仅在自己的可信电脑上启用 USB 调试并授权手机。Android 端按 API 27 及以上构建，厂商限制可能影响兼容性。应用通过 ADB 在 /data/local/tmp 临时运行 DEX，正常退出尝试清除，断线或异常退出可能留下临时文件。打开文件会在电脑临时目录产生副本。
2. 默认用 ANDROID_HOME 下的 platform-tools。也可设置 NPM_ADB 为可信 adb.exe 的绝对路径。先运行下列命令，检查设备状态为 device。

```powershell
$env:NPM_ADB = Join-Path $env:ANDROID_HOME 'platform-tools\adb.exe'
& $env:NPM_ADB devices
```

3. 只接入一台已授权手机时可直接启动。多台设备时必须指定序列号。程序拒绝常见模拟器和网络地址格式，无法仅凭序列号保证物理连接类型，请断开无线调试及无关设备。首次连接后锁定目标，切换请重启。别把真实序列号提交到仓库。

```powershell
# 多设备或使用助手时，把下一行示例替换为自己的设备编号
$env:NPM_SERIAL = 'YOUR_DEVICE_SERIAL'
.\build\NubiaPhoneManager.exe
```

4. 需要自动接入时，在同一环境单独启动 .\build\UsbHelper.exe。它要求明确设置 NPM_SERIAL，并检查相机目录可读。退出助手可在任务管理器中结束 UsbHelper.exe。使用完可关闭 USB 调试并撤销授权。

## 验证与反馈

构建自测覆盖设备选择、文件过滤和内嵌资源。运行 .\build\NubiaPhoneManager.exe --intro-check 可在禁用手机连接的情况下自测开场，结果写入 build/verify.log。自动测试不覆盖真机传输。建议用可丢弃的副本测试拖放、重名处理、断连和移动校验。

本项目源码采用 [MIT](LICENSE)。第三方依赖按各自许可使用，分发编译产物前请检查 WebView2 SDK 随附的 LICENSE.txt 和 NOTICE.txt。权利人可通过 [Issues](https://github.com/Kaysen31/nubia-phone-manager/issues) 指明涉及的文件及权利依据，便于核查、替换或下架。请勿提交个人照片、设备编号、凭据或私人联系方式。
