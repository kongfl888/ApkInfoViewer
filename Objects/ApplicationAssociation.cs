/*
 *      Copyright (C) 2026-2027 ApkInfoViewer Team
 *      Copyright (C) 2026-2027 kongfl888
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 */

using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace ApkInfoViewer.Objects
{
    internal class ApplicationAssociation
    {
        private readonly string[] Extensions = new string[] { ".apk", ".aab", ".apks", ".xapk" };
        // 定义应用唯一 ID，用于 RegisteredApplications
        private const string AppId = "ApkInfoViewer";
        // 定义 Capabilities 在注册表中的相对路径
        private const string CapabilitiesRegPath = @"Software\ApkInfoViewer\Capabilities";

        private string GetExeFileName()
        {
            string exePath = Assembly.GetExecutingAssembly().Location;
            return Path.GetFileName(exePath);
        }

        private string GetExePatch()
        {
            return Assembly.GetExecutingAssembly().Location;
        }

        private string GetApplicationProgId()
        {
            return "Applications\\" + GetExeFileName();
        }

        private bool IsWindows7OrLower()
        {
            Version ver = Environment.OSVersion.Version;
            return ver.Major < 6 || (ver.Major == 6 && ver.Minor <= 1);
        }

        public bool IsAdmin()
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        /// <summary>
        /// 在 HKLM\SOFTWARE\Classes 下注册扩展名和 ProgID
        /// </summary>
        /// <param name="extensions">扩展名数组，如 [".apk", ".aab"]</param>
        /// <param name="appExePath">应用程序 exe 的完整路径</param>
        /// <param name="iconFolder">图标文件所在的文件夹路径（用于查找 .ico）</param>
        private void RegisterClassesHKLM(string[] extensions, string appExePath, string iconFolder)
        {
            if (string.IsNullOrEmpty(appExePath))
                appExePath = Process.GetCurrentProcess().MainModule.FileName;

            if (string.IsNullOrEmpty(iconFolder))
                iconFolder = Path.GetDirectoryName(appExePath);

            string defaultIcon = $"\"{appExePath}\",0";

            // 打开 HKLM\SOFTWARE\Classes
            using RegistryKey classesRoot = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Classes", true) ?? throw new UnauthorizedAccessException("Cannot Access HKLM\\SOFTWARE\\Classes，Need admin!");
            foreach (string ext in extensions)
            {
                if (string.IsNullOrEmpty(ext) || !ext.StartsWith(".")) continue;

                string cleanExt = ext.TrimStart('.');
                // 定义 ProgID，例如: apkinfoviewer.apk
                string progId = AppId.ToLower() + $".{cleanExt}";

                // 1. 注册扩展名键 (.apk) -> 指向 ProgID
                using (RegistryKey extKey = classesRoot.CreateSubKey(ext))
                {
                    extKey.SetValue("", progId, RegistryValueKind.String);
                }

                // 2. 注册 ProgID 键 (apkinfoviewer.apk)
                using RegistryKey progIdKey = classesRoot.CreateSubKey(progId);
                // 设置描述
                progIdKey.SetValue("", $"{cleanExt.ToUpper()} File", RegistryValueKind.String);

                // 2.1 设置默认图标 (DefaultIcon)
                string specificIconPath = Path.Combine(iconFolder, $"{cleanExt}.ico");
                string iconValue = File.Exists(specificIconPath)
                    ? $"\"{specificIconPath}\""
                    : defaultIcon;

                using (RegistryKey iconKey = progIdKey.CreateSubKey("DefaultIcon"))
                {
                    iconKey.SetValue("", iconValue, RegistryValueKind.String);
                }

                // 2.2 设置打开命令 (shell\open\command)
                using RegistryKey cmdKey = progIdKey.CreateSubKey(@"shell\open\command");
                // %1 代表文件路径，加引号防止路径含空格
                cmdKey.SetValue("", $"\"{appExePath}\" \"%1\"", RegistryValueKind.String);
            }
        }

        /// <summary>
        /// 从 HKLM\SOFTWARE\Classes 下删除扩展名和 ProgID
        /// </summary>
        /// <param name="extensions">需要删除的扩展名数组</param>
        private void UnregisterClassesHKLM(string[] extensions)
        {
            using RegistryKey classesRoot = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Classes", true);
            if (classesRoot == null) return;

            foreach (string ext in extensions)
            {
                if (string.IsNullOrEmpty(ext) || !ext.StartsWith(".")) continue;

                string cleanExt = ext.TrimStart('.');
                string progId = AppId.ToLower() + $".{cleanExt}";

                try
                {
                    // 1. 删除扩展名键 (.apk)
                    if (classesRoot.OpenSubKey(ext) != null)
                    {
                        classesRoot.DeleteSubKeyTree(ext);
                    }

                    // 2. 删除 ProgID 键 (apkinfoviewer.apk)
                    if (classesRoot.OpenSubKey(progId) != null)
                    {
                        classesRoot.DeleteSubKeyTree(progId);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Clean {ext} : {ex.Message}");
                }
            }
        }

        private void RegisterApplicationCapabilities(string appName, string appDesc, string[] extensions)
        {
            try
            {
                // 注册 AppId 指向 Capabilities 路径
                // HKLM\SOFTWARE\RegisteredApplications
                using (RegistryKey regApps = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\RegisteredApplications", true))
                {
                    regApps?.SetValue(AppId, CapabilitiesRegPath, RegistryValueKind.String);
                }

                // 写入 Capabilities 详细信息
                // HKLM\SOFTWARE\AppKInfoView\Capabilities
                using RegistryKey capKey = Registry.LocalMachine.CreateSubKey(CapabilitiesRegPath);
                capKey.SetValue("ApplicationName", appName, RegistryValueKind.String);
                capKey.SetValue("ApplicationDescription", appDesc, RegistryValueKind.String);

                using RegistryKey fileAssocKey = capKey.CreateSubKey("FileAssociations");
                foreach (string ext in extensions)
                {
                    if (ext.StartsWith("."))
                    {
                        string cleanExt = ext.TrimStart('.');
                        string progId = AppId.ToLower() + $".{cleanExt}";
                        // 将扩展名映射到 ProgID
                        fileAssocKey.SetValue(ext, progId, RegistryValueKind.String);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Reg HKLM: {ex.Message}");
            }
        }

        private void UnregisterApplicationCapabilities()
        {
            try
            {
                // 删除 RegisteredApplications 中的条目
                using (RegistryKey regApps = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\RegisteredApplications", true))
                {
                    if (regApps != null && regApps.GetValue(AppId) != null)
                    {
                        regApps.DeleteValue(AppId, false);
                    }
                }

                // 删除 Capabilities 整个树
                using RegistryKey software = Registry.LocalMachine.OpenSubKey(@"SOFTWARE", true);
                if (software != null)
                {
                    using var appKey = software.OpenSubKey(AppId, true);
                    if (appKey != null)
                    {
                        //appKey.DeleteSubKeyTree("Capabilities");
                        // ApKInfoViewer 下没有其他内容，考虑删除整个 ApKInfoViewer
                        software.DeleteSubKeyTree(AppId);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Clean HKLM: {ex.Message}");
            }
        }

        private bool RegisterFileAssociationsHKCU(string[] extensions, string applicationPath)
        {
            try
            {
                if (string.IsNullOrEmpty(applicationPath))
                {
                    applicationPath = Process.GetCurrentProcess().MainModule.FileName;
                }

                // 获取应用程序目录，用于查找同名 .ico 文件
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;

                // 获取应用程序本身的图标索引 (通常为 0)
                string defaultIconPath = $"\"{applicationPath}\",0";

                foreach (string ext in extensions)
                {
                    if (string.IsNullOrEmpty(ext) || !ext.StartsWith("."))
                        continue;

                    // 清理扩展名中的点，用于构建 ProgID 和文件名
                    string cleanExt = ext.TrimStart('.');

                    // 定义 ProgID，例如: appkinfoviewer.apk
                    string progId = AppId.ToLower() + $".{cleanExt}";

                    // 1. 创建扩展名键值，指向 ProgID
                    // HKCU\Software\Classes\.apk -> (Default) = "appkinfoviewer.apk"
                    using (RegistryKey extKey = Registry.CurrentUser.OpenSubKey(@"Software\Classes", true)?.CreateSubKey(ext, RegistryKeyPermissionCheck.ReadWriteSubTree))
                    {
                        extKey?.SetValue("", progId, RegistryValueKind.String);
                    }

                    // 2. 创建 ProgID 键值，定义图标和描述
                    // HKCU\Software\Classes\appkinfoviewer.apk
                    using RegistryKey progIdKey = Registry.CurrentUser.OpenSubKey(@"Software\Classes", true)?.CreateSubKey(progId, RegistryKeyPermissionCheck.ReadWriteSubTree);
                    if (progIdKey != null)
                    {
                        // 设置友好名称 (在资源管理器中显示的类型描述)
                        //string friendlyName = $"{cleanExt.ToUpper()} File";
                        //progIdKey.SetValue("", friendlyName, RegistryValueKind.String);

                        // 确定图标路径
                        string iconPath = defaultIconPath;
                        string specificIconFile = Path.Combine(appDirectory, $"icons\\{cleanExt}.ico");

                        if (File.Exists(specificIconFile))
                        {
                            // 如果存在对应的 .ico 文件，使用它
                            iconPath = $"\"{specificIconFile}\"";
                        }
                        else
                        {
                            // 否则使用 exe 图标
                            iconPath = defaultIconPath;
                        }

                        // 创建 DefaultIcon 子键
                        using (RegistryKey defaultIconKey = progIdKey.CreateSubKey("DefaultIcon", RegistryKeyPermissionCheck.ReadWriteSubTree))
                        {
                            defaultIconKey?.SetValue("", iconPath, RegistryValueKind.String);
                        }

                        // 创建 shell\open\command 子键，定义双击打开的行为
                        using RegistryKey commandKey = progIdKey.CreateSubKey(@"shell\open\command", RegistryKeyPermissionCheck.ReadWriteSubTree);
                        if (commandKey != null)
                        {
                            string command = $"\"{applicationPath}\" \"%1\"";
                            commandKey.SetValue("", command, RegistryValueKind.String);
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool RegisterApkOpenWith(string friendlyAppName)
        {
            try
            {
                string exePath = GetExePatch();
                string exeFileName = GetExeFileName();
                //string appProgId = GetApplicationProgId();
                string baseAppKey = string.Format(@"Software\Classes\Applications\{0}", exeFileName);

                string exeDir = Path.GetDirectoryName(exePath);
                if (string.IsNullOrEmpty(exeDir))
                    return false;

                // 注册 Applications\<exe>.exe
                using RegistryKey appKey = Registry.CurrentUser.CreateSubKey(baseAppKey, true);
                appKey.SetValue("FriendlyAppName", friendlyAppName);

                using (RegistryKey shellOpenCmd = appKey.CreateSubKey(@"shell\open\command", true))
                {
                    shellOpenCmd.SetValue("", string.Format("\"{0}\" \"%1\"", exePath));
                }

                using RegistryKey iconKey = appKey.CreateSubKey("SupportedTypes", true);
                foreach (var ext in Extensions)
                {
                    iconKey.SetValue(ext, "", RegistryValueKind.String);
                }
                //SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 注册文件关联到 HKLM (需要管理员权限)
        /// </summary>
        /// <param name="extensions">扩展名数组，如 new[] { ".apk", ".aab" }</param>
        /// <param name="applicationName">显示在系统中的应用名称</param>
        /// <param name="applicationDescription">应用描述</param>
        private bool RegisterHKLM(string[] extensions, string applicationName, string applicationDescription)
        {
            try
            {
                if (!IsAdmin())
                {
                    return false;
                }
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                string appDir = Path.GetDirectoryName(exePath);
                string iconFolder = Path.Combine(appDir, "icons");

                RegisterApplicationCapabilities(applicationName, applicationDescription, extensions);

                // 注册具体的文件扩展名关联
                RegisterClassesHKLM(extensions, exePath, iconFolder);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool RegisterApkAssoc(string friendlyAppName)
        {
            bool s1 = RegisterFileAssociationsHKCU(Extensions, GetExePatch());
            bool s2 = RegisterApkOpenWith(friendlyAppName);
            bool s3 = RegisterHKLM(Extensions, GetExeFileName(), friendlyAppName);

            SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
            return s1 || s2 || s3;
        }

        /// <summary>
        /// 卸载指定扩展名的文件关联
        /// </summary>
        /// <param name="extensions">需要清理的扩展名数组，如 ".apk"</param>
        private bool UnregisterFileAssociationsHKCU(string[] extensions)
        {
            // 基路径：HKCU\Software\Classes
            const string classesRoot = @"Software\Classes";

            using RegistryKey currentUser = Registry.CurrentUser;
            using RegistryKey classesKey = currentUser.OpenSubKey(classesRoot, true);
            if (classesKey == null)
            {
                Console.WriteLine("无法访问注册表 Classes 根键。");
                return false;
            }

            foreach (string ext in extensions)
            {
                if (string.IsNullOrEmpty(ext) || !ext.StartsWith("."))
                    continue;

                string cleanExt = ext.TrimStart('.');
                string progId = AppId.ToLower() + $".{cleanExt}";

                try
                {
                    // 1. 删除扩展名键 (例如: .apk)
                    // 如果该键不存在，DeleteSubKey 会抛出异常，所以先检查或使用 try-catch
                    if (classesKey.OpenSubKey(ext) != null)
                    {
                        // DeleteSubKey 只能删除没有子键的键。通常扩展名键下可能有 OpenWithList 等子键，
                        // 但如果是我们要清理的简单关联，通常可以直接删。
                        // 为了安全起见，如果里面还有我们没创建的子键，建议使用 DeleteSubKeyTree
                        // 或者只删除默认值。这里假设要完整移除这个扩展名的自定义关联。
                        // 注意：DeleteSubKeyTree 会删除该扩展名下所有用户自定义设置。
                        classesKey.DeleteSubKeyTree(ext);
                    }

                    // 2. 删除 ProgID 键 (例如: appkinfoviewER.apk)
                    // 这包含图标、描述、shell 命令等所有详细信息
                    if (classesKey.OpenSubKey(progId) != null)
                    {
                        classesKey.DeleteSubKeyTree(progId);
                    }

                    Console.WriteLine($"已清理关联: {ext} -> {progId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"清理 {ext} 时出错: {ex.Message}");
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 用户级没用，需要HKLM
        /// </summary>
        /// <returns></returns>
        private bool UnregisterApkOpenWith()
        {
            try
            {
                string exeFileName = GetExeFileName();
                //string appProgId = GetApplicationProgId();
                string baseAppKey = string.Format(@"Software\Classes\Applications\{0}", exeFileName);

                // 删除我们的应用注册项
                Registry.CurrentUser.DeleteSubKeyTree(baseAppKey, false);

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 反注册文件关联 (清理 HKLM)
        /// </summary>
        /// <param name="extensions">需要清理的扩展名数组</param>
        private bool UnregisterHKLM(string[] extensions)
        {
            try
            {
                if (!IsAdmin())
                {
                    return false;
                }
                // 1. 清理应用程序注册
                UnregisterApplicationCapabilities();
                // 2. 清理具体的文件扩展名关联
                UnregisterClassesHKLM(extensions);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UnRegisterApkAssoc()
        {
            bool s1= UnregisterFileAssociationsHKCU(Extensions);
            bool s2 = UnregisterApkOpenWith();
            bool s3 = UnregisterHKLM(Extensions);

            SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
            return s1 && s2 && s3;
        }

        /// <summary>
        /// 是否已经注册进 Applications
        /// </summary>
        public bool IsRegistered()
        {
            try
            {
                string exeFileName = GetExeFileName();
                string keyPath = string.Format(@"Software\Classes\Applications\{0}", exeFileName);
                using RegistryKey k = Registry.CurrentUser.OpenSubKey(keyPath);
                return k != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 判断 Classes 下 .apk 的默认是不是我们（传统关联）
        /// </summary>
        public bool IsClassesDefaultToUs()
        {
            try
            {
                string appProgId = GetApplicationProgId();
                using RegistryKey extKey = Registry.CurrentUser.OpenSubKey(@"Software\Classes\" + Extensions[0]);
                if (extKey == null)
                    return false;
                object val = extKey.GetValue("");
                if (val == null)
                    return false;
                return string.Equals(val.ToString(), appProgId, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 打开系统设置，让用户确认设置为真正默认
        /// </summary>
        public bool OpenFileAssocSettings()
        {
            string filename;
            string arg1;
            string arg2;
            bool isWin7OrLower = IsWindows7OrLower();
            if (isWin7OrLower)
            {
                filename = "control";
                arg1 = " /name Microsoft.DefaultPrograms";
                arg2 = " /page pageFileAssoc";
            }
            else
            {
                filename = "ms-settings:defaultapps";
                arg1 = "?fileext=.apk";
                arg2 = string.Empty;
            }
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = isWin7OrLower ? filename : (filename + arg1 + arg2),
                    Arguments = isWin7OrLower ? (arg1 + arg2) : string.Empty,
                    UseShellExecute = true
                });
                return true;
            }
            catch
            {
                // 降级
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filename,
                        Arguments = isWin7OrLower ? arg1 : string.Empty,
                        UseShellExecute = true
                    });
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        [DllImport("shell32.dll")]
        private static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
    }
}
