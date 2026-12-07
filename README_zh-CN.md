# APK信息查看器 Apk Info Viewer

For non Chinese users, please refer to [README.md](README.md)

## 简介

这是一个开源项目，开源协议采用GPLv3，创建时间为：2026-11-15（来自GitHub的服务器数据），开源于：[ApkInfoViewer](https://github.com/kongfl888/ApkInfoViewer)。

主要用途是为了在 Windows 系统下能可视化查看安卓安装包的内部信息。
支持关联安卓安装包，使用者只需要双击安装包就能查看信息，可在 Windows 资源管理器下自定义文件图标显示，当前支持的格式有apk/aab/apks/xapk。

程序文件很小，必需的组件也不多。这也是我想要的。

## 功能说明

- 支持 APK、AAB、APKS、XAPK 四种文件格式
- 支持显示常见和其他详细的APK信息
- 支持查看权限信息
- 支持查看属性信息
- 支持查看功能依赖
- 支持查看签名（需要 JDK）
- 支持查看活动入口信息（需要外部启动 Activity 名的可以在这里得到）
- 支持显示图标（png+webp，但矢量图标不会被解析）
- 支持界面多语言显示（当前有20+）
- 支持导出报告文本文档到本地磁盘（原始、精简、详细三种类型）
- 支持自定义重命名和批量重命名
- 支持优化以及批量优化
- 支持签名和批量签名（需要 JDK）
- 支持创建签名文件（需要 JDK）
- 支持更新检查（需要手动）
- 支持跳转商店页面
- 支持跳转在线查毒页面
- 支持哈希值检查
- 支持文件关联（需要手动，可选是否使用管理员的方式）
- 支持自动检测所需核心组件

## 预览截图

![viewer-2.png](./imgs/viewer-2.png)

![viewer-4.png](./imgs/viewer-4.png)

## 系统要求

- Windows 7/8/10/11 AnyCPU
- .NET Framework 4.8 或更高版本（与 Windows 版本对应请参考：[NET Framework and Windows OS versions](https://learn.microsoft.com/en-us/dotnet/framework/install/versions-and-dependencies?redirectedfrom=MSDN#net-framework-48)）
- 需要 aapt2.exe（必需，Android SDK Build Tools 中包含）
- 需要 apksigner（可选，用于签名功能，Android SDK Build Tools 中包含）
- 需要 JDK（可选，用于签名功能，包含 keytool，以及 apksigner 的运行依赖。你可以从 [OpenJDK](https://jdk.java.net/) 下载得到）

## 核心组件自动识别方法

自动检测

在菜单栏 “软件 - 配置工具路径”

检测优先级：

1. 优先使用本应用程序的 `tools` 目录下的工具
2. 自动读取系统环境变量 `JAVA_HOME` 和 `ANDROID_HOME`

## aapt2 核心组件

你可以从谷歌页面那里得到：[maven](https://maven.google.com/)。

或者从这里下载：[aapt2-8.0.2-9289358-win32_i386.jar](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/aapt2-8.0.2-9289358-win32_i386.jar)（32位），[aapt2-9.5.1-16666295-win32-amd64.jar](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/aapt2-9.5.1-16666295-win32-amd64.jar)（64位）。Arm64版请自行解决。

下载对应的版本，再使用解压软件解压该 jar，可得到对应的 exe 应用程序文件，将其放到 tools 目录下或者手动指定路径（在软件配置窗体中指定）。

*注意: 本软件不支持 aapt.exe*

## WebP 图标组件

如果你需要启用显示 WebP 图标的功能，你需要将 `runtimes` 文件夹拷贝到 ApkInfoViewer.exe 所在的文件夹中。

该 `runtimes` 文件夹如果没有一同被打包，那么你可以在这里下载：[libwebp_all_1.6.1](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/libwebp_all_1.6.1.zip)

![viewer-5.png](./imgs/viewer-5.png)

## 多语言本地化

如需新增语言，请在 `alias.tsv` 和 `languages.xml` 中同时新增数据，并加入一份 `./Resources/permissions.[LanguageCode].csv`。

LanguageCode 在 `languages.xml` 中指定，比如：

`<lang name="English" short="en">`

关于为 `languages.xml` 的每个语言项新增一条 var，

1. 在根目录，拷贝一份 `alias.tsv` 并重命名为 `alias_new.tsv`，
2. 将所有已翻译的 `alias` 填入 `alias_new.tsv`，
3. 然后运行 `./scripts/addvar.sh "新项目"`

之后会得到新的 `languages.xml`，请核实新文件无误后再提交。

*默认是简体中文界面。*

## 签名

使用 apksigner 对 APK 进行签名，软件制作时所使用的 apksigner，你可以从这里得到：[android-sdk37-apksigner](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/apksigner-zipalign-android_sdk37_0_0.zip)。*但请注意：所有和签名相关的功能都需要 JDK 的支持，你需要先安装它。*

签名支持 V1、V2、V3、V4。

但签名主要还是靠签名程序自己的判断，所以你会发现你的 Arm64 APK 可能不签 V1。

签名前会自动对 APK 进行对齐。

## 文件关联

首选 `icons` 文件夹下的 `.ico` 图标，次选本应用程序的图标。

自定义文件图标，你需要把对应的文件类型的 ico 文件放入到 `icons` 文件夹，然后启动软件，在菜单里找到“关联扩展名”，点击它就可实现文件关联。

我个人推荐使用“管理员的方式”来执行文件关联。

取消关联清使用“取消关联”。

## 重命名文件

你需要先设定规则。

你可以通过应用程序提供的替换变量来实现自定义重命名。比如 “{app}_{ver}_{verCode}-GooglePlay”。

新文件名重名时会自动添加序号到文件名末尾。

## 编译方法

### 方法1：使用 Visual Studio

1. 打开 ApkInfoViewer.sln
2. 选择 Release 配置
3. 点击 "生成解决方案"

### 方法2：使用 MSBuild 命令行

```cmd
cd ApkInfoViewer
msbuild ApkInfoViewer.csproj /p:Configuration=Release
```

## 开源协议

GNU GENERAL PUBLIC LICENSE Version 3

## 下载

请移步至：[Releases](https://github.com/kongfl888/ApkInfoViewer/releases)

## NuGet 包

- System.IO.Compression.ZipFile.4.3.0（MICROSOFT .NET LIBRARY, dotnet_library_license）

## 致谢（CRediT）

- [google aapt2](https://developer.android.google.cn/tools/aapt2#download_aapt2) （主要核心组件）
- [libwebp-net](https://github.com/imazen/libwebp-net) （WebP图标显示支持组件）
