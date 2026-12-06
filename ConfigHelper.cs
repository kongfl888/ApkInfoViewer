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

using ApkInfoViewer.Objects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    /// <summary>
    /// 应用配置。
    /// - 配置文件位置：程序目录\config.conf
    /// - 存储内容：Base64 编码的 key=value 行（每行一对键值）
    /// - 保存时机：任一配置被修改后立即 Save()
    /// - 保存项：工具路径、界面语言、命名规则、签名文件/别名/密码
    /// </summary>
    internal static class ConfigHelper
    {
        private static readonly string ConfigFile =
            Path.Combine(Application.StartupPath, "config.conf");

        // ============ 配置项（静态属性，set 时自动保存）============
        private static string _aaptPath;
        private static string _jdkPath;
        private static string _apksignerPath;
        private static bool _renameTemp = false;
        private static string _namingTemplate = "{app}_{ver}_{verCode}";
        private static string _language = "简体中文";
        private static string _signKeystore = "";
        private static string _signAlias = "";
        private static string _signKeyPassword = "";
        private static string _signKsPassword = "";
        private static int _width = 975;
        private static int _height = 719;

        public static string AaptPath
        {
            get => _aaptPath;
            set { _aaptPath = value ?? ""; Save(); }
        }
        public static string JdkPath
        {
            get => _jdkPath;
            set { _jdkPath = value ?? ""; Save(); }
        }
        public static string ApksignerPath
        {
            get => _apksignerPath;
            set { _apksignerPath = value ?? ""; Save(); }
        }
        public static bool RenameTemp
        {
            get => _renameTemp;
            set { _renameTemp = value; Save(); }
        }
        public static string NamingTemplate
        {
            get => _namingTemplate;
            set { _namingTemplate = string.IsNullOrEmpty(value) ? "{app}_{ver}_{verCode}" : value; Save(); }
        }
        public static string Language
        {
            get => _language;
            set { _language = string.IsNullOrEmpty(value) ? "简体中文" : value; Save(); }
        }
        public static string SignKeystore
        {
            get => _signKeystore;
            set { _signKeystore = value ?? ""; Save(); }
        }
        public static string SignAlias
        {
            get => _signAlias;
            set { _signAlias = value ?? ""; Save(); }
        }
        public static string SignKeyPassword
        {
            get => _signKeyPassword;
            set { _signKeyPassword = value ?? ""; Save(); }
        }
        public static string SignKsPassword
        {
            get => _signKsPassword;
            set { _signKsPassword = value ?? ""; Save(); }
        }

        public static int Width
        {
            get => _width;
            set { _width = value; Save(); }
        }

        public static int Height
        {
            get => _height;
            set { _height = value; Save(); }
        }

        // ============ 加载/保存 ============
        private static bool _loaded = false;
        private static readonly object _lock = new object();

        public static void LoadConfig()
        {
            lock (_lock)
            {
                if (_loaded) return;
                _loaded = true;

                var dict = new Dictionary<string, string>();
                if (File.Exists(ConfigFile))
                {
                    try
                    {
                        dict = DecodeConfig(File.ReadAllText(ConfigFile, Encoding.UTF8));
                    }
                    catch { }
                }

                if (dict.TryGetValue("AaptPath", out var v1)) _aaptPath = v1;
                if (dict.TryGetValue("JdkPath", out var v2)) _jdkPath = v2;
                if (dict.TryGetValue("ApksignerPath", out var v3)) _apksignerPath = v3;
                if (dict.TryGetValue("NamingTemplate", out var v4) && !string.IsNullOrEmpty(v4))
                    _namingTemplate = v4;
                if (dict.TryGetValue("Language", out var v5) && !string.IsNullOrEmpty(v5))
                    _language = v5;
                if (dict.TryGetValue("SignKeystore", out var v6)) _signKeystore = v6;
                if (dict.TryGetValue("SignAlias", out var v7)) _signAlias = v7;
                if (dict.TryGetValue("SignKeyPassword", out var v8)) _signKeyPassword = v8;
                if (dict.TryGetValue("SignKsPassword", out var v9)) _signKsPassword = v9;
                if (dict.TryGetValue("RenameTemp", out var v10) && bool.TryParse(v10, out var renameTemp))
                    _renameTemp = renameTemp;
                if (dict.TryGetValue("Width", out var v11) && int.TryParse(v11, out var w)) _width = w;
                if (dict.TryGetValue("Height", out var v12) && int.TryParse(v12, out var h)) _height = h;

                // 自动检测工具路径（未配置时才探测）
                if (string.IsNullOrEmpty(_aaptPath)) _aaptPath = FindToolPath("aapt2.exe");
                if (string.IsNullOrEmpty(_jdkPath)) _jdkPath = FindToolPath("jarsigner.exe");
                if (string.IsNullOrEmpty(_apksignerPath)) _apksignerPath = FindToolPath("apksigner.bat");
            }
        }

        public static void SaveConfig()
        {
            Save();
        }

        private static void Save()
        {
            try
            {
                // 初始化前不保存（避免构造期反复写盘）
                if (!_loaded) return;

                var dict = new Dictionary<string, string>
                {
                    ["AaptPath"] = _aaptPath ?? "",
                    ["JdkPath"] = _jdkPath ?? "",
                    ["ApksignerPath"] = _apksignerPath ?? "",
                    ["NamingTemplate"] = _namingTemplate ?? "",
                    ["Language"] = _language ?? "简体中文",
                    ["SignKeystore"] = _signKeystore ?? "",
                    ["SignAlias"] = _signAlias ?? "",
                    ["SignKeyPassword"] = _signKeyPassword ?? "",
                    ["SignKsPassword"] = _signKsPassword ?? "",
                    ["RenameTemp"] = _renameTemp.ToString(),
                    ["Width"] = _width.ToString(),
                    ["Height"] = _height.ToString()
                };
                string content = EncodeConfig(dict);
                File.WriteAllText(ConfigFile, content, Encoding.UTF8);
            }
            catch { /* 配置保存失败静默处理，避免影响主流程 */ }
        }

        /// <summary>将字典编码为 Base64 配置文本（单行一个 Base64(key=value)）</summary>
        private static string EncodeConfig(Dictionary<string, string> dict)
        {
            var sb = new StringBuilder();
            foreach (var kv in dict)
            {
                string line = kv.Key + "=" + kv.Value;
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(line));
                sb.AppendLine(b64);
            }
            return sb.ToString();
        }

        /// <summary>将 Base64 配置文本解码为字典</summary>
        private static Dictionary<string, string> DecodeConfig(string content)
        {
            var dict = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(content)) return dict;

            var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                try
                {
                    string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(line.Trim()));
                    int idx = decoded.IndexOf('=');
                    if (idx > 0)
                        dict[decoded.Substring(0, idx)] = decoded.Substring(idx + 1);
                }
                catch { /* 忽略损坏的行 */ }
            }
            return dict;
        }

        // ============ 工具路径自动探测 ============
        private static string FindToolPath(string toolName)
        {
            // 1. 程序目录下 tools 文件夹
            string localTools = Path.Combine(Application.StartupPath, "tools", toolName);
            if (File.Exists(localTools))
                return Path.Combine(Application.StartupPath, "tools");

            // 2. JAVA_HOME
            string javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
            if (!string.IsNullOrEmpty(javaHome))
            {
                string jdkBin = Path.Combine(javaHome, "bin", toolName);
                if (File.Exists(jdkBin))
                    return Path.Combine(javaHome, "bin");
            }

            // 3. Android SDK
            string androidHome = Environment.GetEnvironmentVariable("ANDROID_HOME");
            if (string.IsNullOrEmpty(androidHome))
                androidHome = Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT");
            if (!string.IsNullOrEmpty(androidHome))
            {
                string buildTools = Path.Combine(androidHome, "build-tools");
                if (Directory.Exists(buildTools))
                {
                    var versions = Directory.GetDirectories(buildTools);
                    Array.Sort(versions);
                    Array.Reverse(versions);
                    foreach (var v in versions)
                    {
                        string toolPath = Path.Combine(v, toolName);
                        if (File.Exists(toolPath))
                            return v;
                    }
                }
            }

            // 4. PATH 环境变量
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                foreach (var p in pathEnv.Split(';'))
                {
                    try
                    {
                        string full = Path.Combine(p, toolName);
                        if (File.Exists(full))
                            return p;
                    }
                    catch { }
                }
            }
            return "";
        }

        // ============ 工具 exe 完整路径 ============
        public static string GetAaptExe()
        {
            if (string.IsNullOrEmpty(AaptPath)) return "";
            string direct = AaptPath;
            if (File.Exists(direct) && direct.EndsWith("aapt2.exe", StringComparison.OrdinalIgnoreCase))
                return direct;
            string inDir = Path.Combine(AaptPath, "aapt2.exe");
            if (File.Exists(inDir)) return inDir;
            return "";
        }

        public static string GetJarSignerExe()
        {
            if (string.IsNullOrEmpty(JdkPath)) return "";
            string direct = JdkPath;
            if (File.Exists(direct) && direct.EndsWith("jarsigner.exe", StringComparison.OrdinalIgnoreCase))
                return direct;
            string inDir = Path.Combine(JdkPath, "jarsigner.exe");
            if (File.Exists(inDir)) return inDir;
            return "";
        }

        public static string GetKeyToolExe()
        {
            if (string.IsNullOrEmpty(JdkPath)) return "";
            string direct = JdkPath;
            if (File.Exists(direct) && direct.EndsWith("keytool.exe", StringComparison.OrdinalIgnoreCase))
                return direct;
            string inDir = Path.Combine(JdkPath, "keytool.exe");
            if (File.Exists(inDir)) return inDir;
            return "";
        }

        public static string GetApksignerExe()
        {
            if (string.IsNullOrEmpty(ApksignerPath)) return "";
            if (File.Exists(ApksignerPath) &&
                (ApksignerPath.EndsWith(".bat", StringComparison.OrdinalIgnoreCase)
                 || ApksignerPath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)))
                return ApksignerPath;

            string bat = Path.Combine(ApksignerPath, "apksigner.bat");
            if (File.Exists(bat)) return bat;
            string exe = Path.Combine(ApksignerPath, "apksigner.exe");
            if (File.Exists(exe)) return exe;
            return "";
        }

        // ============ 辅助方法 ============

        /// <summary>按命名规则模板生成文件名（不含扩展名）</summary>
        public static string BuildNameFromTemplate(ApkInfo info, string template)
        {
            if (string.IsNullOrEmpty(template)) return "";
            string now = DateTime.Now.ToString("yyyyMMdd");
            string time = DateTime.Now.ToString("HHmmss");

            string result = template
                .Replace("{app}", info?.DefaultLabel ?? "")
                .Replace("{ver}", info?.VersionName ?? "")
                .Replace("{verCode}", info?.VersionCode ?? "")
                .Replace("{package}", info?.PackageName ?? "")
                .Replace("{minsdk}", info?.MinSdkVersion ?? "")
                .Replace("{t-sdk}", info?.TargetSdkVersion ?? "")
                .Replace("{date}", now)
                .Replace("{time}", time);

            return SanitizeFileName(result);
        }

        public static string SanitizeFileName(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            // Windows 额外清理
            foreach (var c in new[] { '\\', '/', ':', '*', '?', '"', '<', '>', '|' })
                name = name.Replace(c, '_');
            return name.Trim().TrimEnd('.');
        }

        /// <summary>保存签名信息（keystore路径/别名/密钥密码/证书密码），立即写入配置文件</summary>
        public static void SaveSignConfig(string keystore, string alias, string keypassword, string kspassword)
        {
            SignKeystore = keystore ?? "";
            SignAlias = alias ?? "";
            SignKeyPassword = keypassword ?? "";
            SignKsPassword = string.IsNullOrWhiteSpace(kspassword) ? keypassword ?? "" : kspassword ?? "";
            Save();
        }

        public static (string keystore, string alias, string keypassword, string kspassword) LoadSignConfig()
        {
            return (SignKeystore ?? "", SignAlias ?? "", SignKeyPassword ?? "", SignKsPassword ?? "");
        }
    }
}
