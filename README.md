# Apk Info Viewer

中文用户请查看：[中文文档](README_zh-CN.md)。

## Introduction

This is an open-source project, licensed under GPLv3, created on November 15, 2026 (server data from GitHub), and open sourced from [ApkInfoViewer team](https://github.com/kongfl888/ApkInfoViewer).

The main purpose is to visualize the internal information of Android installation packages on the Windows system.

Support file association with Android installation packages,users only need to double-click the installation package to view information, and can customize the file icon display in Windows Explorer.

The currently supported formats are apk/aab/apks/xapk.

The program file is very small and there are not many necessary components. This is also what this project wants.

## Function Description

- Support four file formats: APK, AAB, APKS, and XAPK
- Support displaying common and other detailed APK information
- Support viewing permission information
- Support viewing attribute information
- Support viewing functional dependencies
- Support viewing signatures (requires JDK)
- Support viewing activity entry information (You can get the name of the activity that needs to be launched externally here)
- Support displaying icons (png+webp, but vector icons will not be parsed)
- Support multi-language interface display (currently more than 20 languages)
- Support exporting report text documents to local disk (three types: original, simplified, and detailed)
- Support custom renaming and batch renaming
- Support optimization and batch optimization
- Support signature and batch signature (requires JDK)
- Support creating signature files (requires JDK)
- Support update check (manual check required)
- Support redirecting to store pages
- Support redirecting to virustotal page
- Support hash value check
- Support file association (manual; administrator mode optional)
- Support automatic detection of required core components

## Snapshots

![viewer-1.png](./imgs/viewer-1.png)

![viewer-3.png](./imgs/viewer-3.png)

## System requirements

- Windows 7/8/10/11 AnyCPU
- .NET Framework 4.8 or higher (please refer to [NET Framework and Windows OS versions](https://learn.microsoft.com/en-us/dotnet/framework/install/versions-and-dependencies?redirectedfrom=MSDN#net-framework-48) for the corresponding versions of Windows and Netfx)
- Aapt2.exe is required (included in Android SDK Build Tools)
- Apksigner is optional (if you require signature functionality, included in Android SDK Build Tools)
- JDK is optional (for signature functionality; keytool and apksigner both require it. You can get the JDK from [openjdk website](https://jdk.java.net/))

## Automatic identification method for core components

Auto Detect

In the menu "App - Configure Tool Paths"

Priority detection:

1. Prioritize tools in the `tools` directory of this application
2. Automatically read the system environment variables `JAVA_HOME` and `ANDROID_HOME`

## Aapt2 core components

You can get it from the Google page: [maven](https://maven.google.com/).

Or download from here: the 32-bit version uses [aapt2-8.0.2-9289358-win32_i386.jar](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/aapt2-8.0.2-9289358-win32_i386.jar), and the 64-bit version uses [aapt2-9.5.1-16666295-win32-amd64.jar](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/aapt2-9.5.1-16666295-win32-amd64.jar). The Arm64 version is not provided; please obtain it yourself.

Download the corresponding version, then extract the jar with decompression software to obtain the corresponding exe application file. Place it in the tools directory or manually specify the path (specified in the software configuration form).

*Note: This software does not support aapt.exe*

## WebP icon component

If you need to enable the display of WebP icons, you need to copy the `runtimes` folder to the folder where ApkInfoViewer.exe is located.

If the `runtimes` folder is not packaged together, you can download it here: [libwebp_all_1.6.1](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/libwebp_all_1.6.1.zip).

![viewer-5.png](./imgs/viewer-5.png)


## Multilingual Localization

If you need to add a new language, please add new data to both `alias.tsv` and `languages.xml`, and add it to the file `./Resources/permissions.[LanguageCode].csv`.

LanguageCode is specified in `languages.xml`, for example:

`<lang name="English" short="en">`

Regarding adding a var for each language item in `languages.xml`,

1. Make a copy of `alias.tsv` from the root directory and rename it to `alias_new.tsv`,
2. Fill in all translated aliases in `alias_new.tsv`,
3. Then run `./scripts/addvar.sh "新项目"`

Afterwards, you will receive a new languages.xml file. Please verify that the new file is correct before submitting.

*The default interface is Simplified Chinese.*

## Signature

Use apksigner to sign the APK. The apksigner used during software development can be obtained from here: [android-sdk37-apksigner](https://github.com/kongfl888/ApkInfoViewer/releases/download/v1.0/apksigner-zipalign-android_sdk37_0_0.zip). *But please note: all signature related features require JDK support, and you need to install it first.*

It supports V1, V2, V3, V4.

But the signature mainly depends on the judgment of the signing program itself, so you may find that your Arm64 APK may not be signed with V1.

Automatically align APK before signing.

## File association

When associating files, first use the `.ico` icon in the `icons` folder as the icon for file association.If not available, the icon for this application will be selected.

To customize the icon of a file, you need to put the corresponding ICO file of the file type into the `icons` folder, such as `apk.ico`.

Then start the software, find "Associate File Extensions" in the menu, and click on it to achieve file association.

I personally recommend using the 'administrator's way' to perform file association.

Cancel association by using "Disassociate File Extensions".

## Rename file
You need to set rules first. You can achieve custom renaming through the replacement variables provided by the application.

For example "{app}_{ver}_{verCode}-GooglePlay".

When a new file name has a duplicate name, a sequence number will be automatically added to the end of the file name.

## Compilation

### Method 1: Use Visual Studio

1. Open ApkInfoViewer.sln
2. Select 'Release' configuration
3. Click on "Generate Solution"

### Method 2: Use the MS-DOS command line

```cmd
cd ApkInfoViewer
msbuild ApkInfoViewer.csproj /p:Configuration=Release
```

## LICENSE

GNU GENERAL PUBLIC LICENSE Version 3

## Download

You can get it from here: [Releases](https://github.com/kongfl888/ApkInfoViewer/releases)

## NuGet packages

- System.IO.Compression.ZipFile.4.3.0 (MICROSOFT .NET LIBRARY, dotnet_library_license)

## Thanks (CRediT)

- [google aapt2](https://developer.android.google.cn/tools/aapt2#download_aapt2) (Main core components)
- [libwebp-net](https://github.com/imazen/libwebp-net) (WebP icon display support components)
