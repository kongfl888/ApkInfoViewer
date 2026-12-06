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
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace ApkInfoViewer
{
    internal static class AaptHelper
    {
        private static string rerequiredSplitTypes = string.Empty;
        private static string splitTypes = string.Empty;

        public delegate void ProgressHandler(int progress, string status);
        public static event ProgressHandler OnProgress;

        /// <summary>
        /// 在运行程序进程ID
        /// </summary>
        public static int ProcessId { get; set; }
        public static string Aapt2FullVersion { get; private set; }
        /// <summary>
        /// 2.20
        /// </summary>
        public static string Aapt2MainVersion { get; private set; }
        public static string Aapt2BuildVersion { get; private set; }

        public static void GetAapt2Version()
        {
            string vstr = RunProcessCombined(ConfigHelper.GetAaptExe(), "version", Encoding.UTF8);
            // 正则从 Android Asset Packaging Tool (aapt) 2.20-13193326 提取
            string pattern = @"(\d+\.\d+)(?:-([\da-f]+))?";
            Match match = Regex.Match(vstr, pattern);
            if (match.Success)
            {
                Aapt2FullVersion = match.Value; // 结果: "2.20-1319332f"
                Aapt2MainVersion = match.Groups[1].Value; // 结果: "2.20"
                Aapt2BuildVersion = match.Groups[2].Success ? match.Groups[2].Value : null;
            }

            // 版本获取失败时使用 0.0 作为默认值，避免调用方 new Version(null) 抛异常
            if (string.IsNullOrEmpty(Aapt2MainVersion))
                Aapt2MainVersion = "0.0";
        }

        public static ApkInfo ParseApk(string apkPath, bool liteinfo = false, CancellationToken ct = default)
        {
            var info = new ApkInfo
            {
                FilePath = apkPath
            };

            // 为了解决 aapt 不支持中文/特殊字符路径导致的乱码 + Illegal byte sequence 问题，
            // 在 APK 所在目录用「日期时间到秒 + 随机后缀」重命名为纯 ASCII 文件名，交给 aapt 解析；
            // 无论解析成功或异常，都在 finally 中恢复为原始文件名（不复制文件，不占双倍空间）。
            // 例如：20230815123045_123.apk
            // 通过RenameTemp开关可以关闭此功能
            string renamedPath = null;
            string originalName = Path.GetFileName(apkPath);
            string originalDir = Path.GetDirectoryName(apkPath);
            string workPath = apkPath;
            try
            {
                if (ConfigHelper.RenameTemp && PathNeedsAscii(apkPath))
                {
                    string _ext = Path.GetExtension(apkPath) ?? ".apk";
                    string asciiName;
                    // 时间戳精确到秒 + 3位随机数，避免同一秒内多次解析冲突
                    Random rnd = new Random();
                    do
                    {
                        asciiName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + rnd.Next(100, 999) + _ext;
                        renamedPath = Path.Combine(originalDir, asciiName);
                    } while (File.Exists(renamedPath));
                    File.Move(apkPath, renamedPath);
                    workPath = renamedPath;
                    info.RenamedPath = renamedPath;
                }

                string ext = Path.GetExtension(workPath) ?? ".apk";

                ReportProgress(10, I18N.T("正在验证文件..."));
                if (!File.Exists(workPath))
                    throw new FileNotFoundException(I18N.T("APK文件不存在"), apkPath);
                if (!File.Exists(ConfigHelper.GetAaptExe()))
                    throw new FileNotFoundException(I18N.T("找不到aapt2.exe，请先在 软件→配置工具路径 中设置路径"));

                ReportProgress(20, I18N.T("正在读取包信息..."));
                string dump = string.Empty;
                if (ext == ".apk")
                {
                    dump = RunAapt($"dump badging \"{workPath}\"");
                }
                else if (ext == ".aab")
                {
                    string zippath = AabParser.ExtractManifestToTempZip(workPath);
                    dump = RunAapt($"dump xmltree --file AndroidManifest.xml \"{zippath}\"");
                    ZipAFile.ZipfileDelete(zippath);
                }
                else if (ext == ".xapk")
                {
                    dump = XApkParser.ReadTextEntryFromZip(workPath);
                }
                else if (ext == ".apks")
                {
                    string zippath = ApksParser.GetXmlZip(workPath);
                    dump = RunAapt($"dump xmltree --file AndroidManifest.xml \"{zippath}\"");
                    ZipAFile.ZipfileDelete(zippath);
                }
                info.RawDump = dump;

                ReportProgress(40, I18N.T("正在解析基础信息..."));
                if (ext == ".apk")
                {
                    ParseBadging(info, dump);
                    // 把 rerequiredSplitTypes plitTypes Activities 等只能通过xmltree的项 给补全了
                    string dumpXml = RunAapt($"dump xmltree --file AndroidManifest.xml \"{workPath}\"");
                    ApkInfo apkInfoTmp = new XmltreeParser().Parse(dumpXml);
                    rerequiredSplitTypes = apkInfoTmp.RequiredSplitTypes;
                    splitTypes = apkInfoTmp.SplitTypes;
                    info.RequiredSplitTypes = string.IsNullOrEmpty(info.RequiredSplitTypes) ? rerequiredSplitTypes : info.RequiredSplitTypes;
                    info.SplitTypes = string.IsNullOrEmpty(info.SplitTypes) ? splitTypes : info.SplitTypes;
                    info.Activities = apkInfoTmp.Activities;

                    info.ApplicationName = string.IsNullOrEmpty(info.ApplicationName) ? apkInfoTmp.ApplicationName : info.ApplicationName;
                }
                else if (ext == ".aab")
                    info = AabParser.Parse(dump, liteinfo, workPath);
                else if (ext == ".xapk")
                    info = XApkParser.Parse(dump, liteinfo, workPath);
                else if (ext == ".apks")
                {
                    info = ApksParser.Parser(dump, workPath);
                    // 补充屏幕密度，密度分包容量小，提取容易
                    if (ApksParser.DensitiesCount == 1 && !string.IsNullOrEmpty(info.Density))
                    {
                        string zippath = ZipAFile.ExtractApkContainKeyword(workPath, info.Density.Trim());
                        string newdump = RunAapt($"dump badging \"{zippath}\"");
                        ApkInfo apkinfotmp = new ApkInfo();
                        ParseBadging(apkinfotmp, newdump);
                        info.Density = apkinfotmp.Density;
                        info.Densities = apkinfotmp.Densities;
                        ZipAFile.ZipfileDelete(zippath);
                    }
                }

                AddOtherInfo(info);

                ReportProgress(60, I18N.T("正在提取图标..."));
                if (!liteinfo)
                {
                    if (ext == ".apk")
                        ExtractIcon(info, workPath);
                }

                ReportProgress(70, I18N.T("正在读取签名信息..."));
                if (!liteinfo)
                {
                    if (ext == ".apk")
                        info.Signatures = GetSignatureInfo(workPath);
                    else
                        info.Signatures = GetSignatureInfoFromKeytool(workPath);
                }

                ReportProgress(80, I18N.T("正在获取文件时间..."));
                if (!liteinfo)
                {
                    try
                    {
                        DateTime btime = ReadFileTimeFromZip(workPath);

                        if (btime == DateTime.MinValue)
                        {
                            // 如果无法从压缩包内读取时间，则使用文件本身的修改时间
                            FileInfo fi = new FileInfo(workPath);
                            btime = fi.LastWriteTime;
                        }
                        info.BuildTime = btime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    catch { }
                }

                ReportProgress(100, I18N.T("完成"));
            }
            catch (Exception ex)
            {
                throw new Exception(I18N.T("解析APK失败：") + ex.Message);
            }
            finally
            {
                // 无论成功还是异常，都把文件名恢复回原始名称
                if (renamedPath != null && File.Exists(renamedPath))
                {
                    string restorePath = Path.Combine(originalDir, originalName);
                    try
                    {
                        // 如果恢复目标路径已存在（极端并发情况），加 _restored 后缀避免覆盖
                        if (File.Exists(restorePath))
                        {
                            string noExt = Path.GetFileNameWithoutExtension(originalName);
                            string ext = Path.GetExtension(originalName);
                            restorePath = Path.Combine(originalDir, noExt + "_restored" + ext);
                        }
                        File.Move(renamedPath, restorePath);
                        info.RenamedPath = string.Empty;
                        // 非 .apk 分支的解析器会把 FilePath 记录为临时 ASCII 文件名，此处恢复为真实路径
                        info.FilePath = restorePath;
                    }
                    catch (Exception restoreEx)
                    {
                        // 恢复失败不吞异常信息，提示用户临时文件名
                        throw new Exception(
                            I18N.T("解析完成但无法恢复原始文件名（临时文件：") + renamedPath + "）：" + restoreEx.Message,
                            restoreEx);
                    }
                }
            }

            return info;
        }

        /// <summary>
        /// 读取压缩包内的所有非签名文件的修改时间，并将这些时间作为APK的构建时间返回。
        /// </summary>
        /// <param name="zipPath"></param>
        private static DateTime ReadFileTimeFromZip(string zipPath)
        {
            // 读取压缩包内的文件时间
            DateTime? latestTime = null;
            try
            {
                using var zip = ZipFile.OpenRead(zipPath);
                foreach (var entry in zip.Entries)
                {
                    // 不是签名文件类型则进行时间比较
                    if (!entry.FullName.EndsWith(".RSA", StringComparison.OrdinalIgnoreCase) &&
                        !entry.FullName.EndsWith(".EC", StringComparison.OrdinalIgnoreCase) &&
                        !entry.FullName.EndsWith(".DSA", StringComparison.OrdinalIgnoreCase) &&
                        !entry.FullName.EndsWith(".MF", StringComparison.OrdinalIgnoreCase) &&
                        !entry.FullName.EndsWith(".SF", StringComparison.OrdinalIgnoreCase) &&
                        !entry.FullName.StartsWith("META-INF/", StringComparison.OrdinalIgnoreCase)
                        )
                    {
                        if (!latestTime.HasValue || entry.LastWriteTime.DateTime > latestTime.Value)
                        {
                            latestTime = entry.LastWriteTime.DateTime;
                        }
                    }
                }
            }
            catch
            {
                // 忽略异常
            }
            return latestTime ?? DateTime.MinValue;
        }

        /// <summary>
        /// 调用 aapt2 优化 APK，生成一个新的优化后的 APK 文件并返回其路径。
        /// 注意：优化后的 APK 会移除所有签名信息。
        /// </summary>
        /// <param name="apkPath"></param>
        /// <exception cref="FileNotFoundException"></exception>
        /// <returns>输出优化文件名</returns>
        public static string AaptOptimize(string apkPath)
        {
            if (!File.Exists(apkPath))
                throw new FileNotFoundException(I18N.T("APK文件不存在"), apkPath);
            if (!File.Exists(ConfigHelper.GetAaptExe()))
                throw new FileNotFoundException(I18N.T("找不到aapt2.exe，请先在 软件→配置工具路径 中设置路径"));

            // 创建opt文件，文件名附加_opt后缀，避免覆盖原始apk
            string optPath = Path.Combine(Path.GetDirectoryName(apkPath), Path.GetFileNameWithoutExtension(apkPath) + "_opt.apk");
            ReportProgress(50, I18N.T("正在优化APK..."));
            // 使用 aapt2 对 apk 进行优化
            Version ver = new Version(Aapt2MainVersion);
            Version ver0 = new Version("2.20");
            string _compact = string.Empty;
            if (ver >= ver0)
            {
                _compact = " --enable-compact-entries";
            }
            RunAapt($"optimize  -o \"{optPath}\" --enable-sparse-encoding{_compact} \"{apkPath}\"");
            ReportProgress(100, I18N.T("完成"));
            return optPath;
        }

        /// <summary>
        /// 批量优化APK，v12345678是二进制位表示法，对应启用参数，其中1位等于配置文件
        /// </summary>
        /// <param name="apkPath"></param>
        /// <param name="v12345678"></param>
        /// <param name="configPath"></param>
        /// <param name="progress"></param>
        /// <returns></returns>
        public static bool AaptBatchOptimize(string apkPath, int v12345678, string configPath)
        {
            try
            {
                string aapt2 = ConfigHelper.GetAaptExe();
                if (!File.Exists(aapt2))
                    throw new FileNotFoundException(I18N.T("找不到aapt2.exe，请先在 软件→配置工具路径 中设置路径"));
                if (!File.Exists(apkPath))
                {
                    return false;
                }

                // 解析v12345678参数，生成 --enable-xxx 参数
                string v1Enabled = (v12345678 & 1) != 0 ? " --resources-config-path \"" + configPath + "\"" : string.Empty;
                string v2Enabled = (v12345678 & 2) != 0 ? " --enable-compact-entries" : string.Empty;
                string v3Enabled = (v12345678 & 4) != 0 ? " --shorten-resource-paths" : string.Empty;
                string v4Enabled = (v12345678 & 8) != 0 ? " --collapse-resource-names" : string.Empty;
                string v5Enabled = (v12345678 & 16) != 0 ? " --resource-path-shortening-map \"" + apkPath + ".map\"" : string.Empty;
                string v6Enabled = (v12345678 & 32) != 0 ? " --deduplicate-entry-values" : string.Empty;
                string v7Enabled = (v12345678 & 64) != 0 ? " -Othroughput" : string.Empty;
                string v8Enabled = (v12345678 & 128) != 0 ? " --enable-sparse-encoding" : string.Empty;

                if (!string.IsNullOrEmpty(v1Enabled) && !File.Exists(configPath))
                {
                    v1Enabled = string.Empty; // 如果配置文件不存在，则忽略该参数
                }

                // 创建opt文件，文件名附加_opt后缀
                string optPath = Path.Combine(Path.GetDirectoryName(apkPath), Path.GetFileNameWithoutExtension(apkPath) + "_opt.apk");
                string args = $"optimize{v1Enabled}{v2Enabled}{v3Enabled}{v4Enabled}{v5Enabled}{v6Enabled}{v7Enabled}{v8Enabled}"
                    + $" -o \"{optPath}\" \"{apkPath}\"";

                // 使用 aapt2 对 apk 进行优化
                RunAapt(args);
                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>路径中含有非 ASCII 字符（中文/特殊字符）时需要走临时 ASCII 副本</summary>
        private static bool PathNeedsAscii(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            foreach (char c in path)
            {
                if (c > 127) return true;
            }
            return false;
        }

        private static void ParseBadging(ApkInfo info, string dump)
        {
            var lines = dump.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                if (line.StartsWith("package:"))
                {
                    info.PackageName = ExtractValue(line, "name");
                    info.VersionName = ExtractValue(line, "versionName");
                    info.VersionCode = ExtractValue(line, "versionCode");
                    info.RequiredSplitTypes = ExtractValue(line, "requiredSplitTypes");
                    info.SplitTypes = ExtractValue(line, "splitTypes");
                    info.CompileSdkVersion = ExtractValue(line, "compileSdkVersion");
                    info.CompileSdkVersionCodename = ExtractValue(line, "compileSdkVersionCodename");
                    info.PlatformBuildVersionName = ExtractValue(line, "platformBuildVersionName");
                    info.PlatformBuildVersionCode = ExtractValue(line, "platformBuildVersionCode");
                }
                else if (line.StartsWith("application-label:"))
                {
                    var label = line.Substring("application-label:".Length).Trim().Trim('\'');
                    if (string.IsNullOrEmpty(info.DefaultLabel))
                        info.DefaultLabel = label;
                    if (!info.Labels.ContainsKey("默认"))
                        info.Labels["默认"] = label;
                }
                else if (line.StartsWith("application-label-"))
                {
                    var match = Regex.Match(line, @"application-label-([^:]+):\s*'([^']*)'");
                    if (match.Success)
                    {
                        string lang = match.Groups[1].Value.Trim();
                        string label = match.Groups[2].Value;
                        if (!string.IsNullOrEmpty(lang))
                            info.Labels[lang] = label;
                    }
                }
                else if (line.StartsWith("application-icon-"))
                {
                    var m = Regex.Match(line, @"application-icon-\d+:\s*'([^']+)'");
                    if (m.Success)
                        info.IconPaths.Add(m.Groups[1].Value);
                }
                else if (line.StartsWith("application:"))
                {
                    info.IconResource = ExtractValue(line, "icon");
                    string banner = ExtractValue(line, "banner");
                    if (!string.IsNullOrEmpty(banner))
                        info.Banner = banner;
                }
                else if (line.StartsWith("application-isGame"))
                {
                    info.IsGame = true;
                }
                else if (line.StartsWith("sdkVersion:"))
                {
                    info.MinSdkVersion = line.Substring("sdkVersion:".Length).Trim().Trim('\'');
                }
                else if (line.StartsWith("minSdkVersion:"))
                {
                    info.MinSdkVersion = line.Substring("minSdkVersion:".Length).Trim().Trim('\'');
                }
                else if (line.StartsWith("targetSdkVersion:"))
                {
                    info.TargetSdkVersion = line.Substring("targetSdkVersion:".Length).Trim().Trim('\'');
                }
                else if (line.StartsWith("native-code:"))
                {
                    info.NativeCode = line.Substring("native-code:".Length).Trim();
                    info.NativeCode = info.NativeCode.Trim('\'').Replace("'", "");
                    if (string.IsNullOrEmpty(info.NativeCode))
                        info.NativeCode = I18N.T("无");
                }
                else if (line.StartsWith("locales:"))
                {
                    var ms = Regex.Matches(line, @"'([^']+)'");
                    var list = new List<string>();
                    foreach (Match m in ms)
                    {
                        string v = m.Groups[1].Value.Trim();
                        if (v != "--_--" && !string.IsNullOrEmpty(v))
                            list.Add(v);
                    }
                    info.Locales = string.Join(", ", list);
                }
                else if (line.StartsWith("supports-any-density:"))
                {
                    info.SupportsAnyDensity = line.Substring("supports-any-density:".Length).Trim().Trim('\'').Trim();
                }
                else if (line.StartsWith("supports-screens:"))
                {
                    info.SupportsScreens = ParseSupportsScreens(line);
                }
                else if (line.StartsWith("densities:"))
                {
                    info.Densities = line.Substring("densities:".Length).Trim();
                    info.Densities = info.Densities.Trim('\'').Replace("'", "");
                    info.Density = ParseDensity(info.Densities);
                }
                else if (line.StartsWith("uses-permission:"))
                {
                    var perm = ExtractValue(line, "name");
                    if (!string.IsNullOrEmpty(perm) && !info.Permissions.Contains(perm))
                        info.Permissions.Add(perm);
                }
                else if (line.StartsWith("property:"))
                {
                    var pname = ExtractValue(line, "name");
                    if (!string.IsNullOrEmpty(pname) && !info.Properties.ContainsKey(pname))
                        info.Properties.Add(pname, ExtractValue(line, "value") ?? "");
                }
                else if (line.StartsWith("leanback-launchable-activity:"))
                {
                    info.LeanbackLaunchableActivity = ExtractValue(line, "name");
                }
                else if (line.StartsWith("launchable-activity:"))
                {
                    info.LaunchableActivity = ExtractValue(line, "name");
                }
                else if (line.StartsWith("uses-feature-not-required:"))
                {
                    string name = ExtractValue(line, "name");
                    if (string.IsNullOrEmpty(name))
                        name = line.Substring("uses-feature-not-required:".Length).Trim().Trim('\'');
                    name = name.Replace("\r", "").Replace("\n", "").Trim();
                    if (!string.IsNullOrEmpty(name))
                    {
                        info.Features.Add(("uses-feature-not-required", name));
                        CheckLeanback(info, name);
                    }
                }
                else if (line.StartsWith("uses-feature:"))
                {
                    string name = ExtractValue(line, "name");
                    if (string.IsNullOrEmpty(name))
                        name = line.Substring("uses-feature:".Length).Trim().Trim('\'');
                    name = name.Replace("\r", "").Replace("\n", "").Trim();
                    bool required = !line.Contains("required=false");
                    string attr = required ? "uses-feature" : "uses-feature-not-required";
                    if (!string.IsNullOrEmpty(name))
                    {
                        info.Features.Add((attr, name));
                        CheckLeanback(info, name);
                    }
                }
                else if (line.StartsWith("uses-gl-es:"))
                {
                    string verHex = line.Substring("uses-gl-es:".Length).Trim().Trim('\'');
                    info.GlEsVersion = DecodeGlVersion(verHex);
                }
            }

            foreach (var p in info.Permissions)
                CheckLeanback(info, p);
        }

        private static void AddOtherInfo(ApkInfo info)
        {
            info.OtherInfo.Add(("是否加固", info.IsProtected ? I18N.T("是") : I18N.T("未检出")));
            info.OtherInfo.Add(("多语言标签数", info.Labels.Count.ToString()));
            info.OtherInfo.Add(("权限数量", info.Permissions.Count.ToString()));
            info.OtherInfo.Add(("功能依赖数", info.Features.Count.ToString()));
            info.OtherInfo.Add(("属性数量", info.Properties.Count.ToString()));
        }

        private static void CheckLeanback(ApkInfo info, string name)
        {
            if (!string.IsNullOrEmpty(name) && name.IndexOf("android.software.leanback", StringComparison.OrdinalIgnoreCase) >= 0)
                info.SupportsTv = true;
        }

        private static string ExtractValue(string line, string key)
        {
            var match = Regex.Match(line, $@"{key}='([^']*)'");
            return match.Success ? match.Groups[1].Value : "";
        }

        private static string ParseSupportsScreens(string line)
        {
            var screens = new List<string>();
            if (line.Contains("'small'") || line.Contains(" small'") || line.Contains("small ")) screens.Add("small");
            if (line.Contains("'normal'") || line.Contains(" normal'") || line.Contains("normal ")) screens.Add("normal");
            if (line.Contains("'large'") || line.Contains(" large'") || line.Contains("large ")) screens.Add("large");
            if (line.Contains("'xlarge'") || line.Contains(" xlarge'") || line.Contains("xlarge ")) screens.Add("xlarge");
            return string.Join(", ", screens);
        }

        private static string ParseDensity(string densities)
        {
            if (string.IsNullOrEmpty(densities)) return "";
            var dens = densities.Split(new[] { ' ', '\'' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<string>();
            foreach (var d in dens)
            {
                if (int.TryParse(d, out int val))
                {
                    if (val == 120) list.Add("ldpi");
                    else if (val == 160) list.Add("mdpi");
                    else if (val == 213) list.Add("tvdpi");
                    else if (val == 240) list.Add("hdpi");
                    else if (val == 320) list.Add("xhdpi");
                    else if (val == 480) list.Add("xxhdpi");
                    else if (val == 640) list.Add("xxxhdpi");
                    else list.Add(val + "dpi");
                }
            }
            return string.Join(", ", list);
        }

        /// <summary>
        /// 算法解析 OpenGL ES 版本号：
        /// 前4位主版本号，后4位次版本号
        /// 所以 "00030002" → 主版本 0x0003=3，次版本 0x0002=2 → "3.2"。
        /// </summary>
        private static string DecodeGlVersion(string ver)
        {
            if (string.IsNullOrEmpty(ver)) return "";
            string s = ver.Trim().Trim('\'');
            if (s.Length > 6 && (s.StartsWith("0x") || s.StartsWith("0X")))
            {
                s = s.Substring(2);
                // 补足到 8 位（主版本4位+次版本4位）
                s = s.PadLeft(8, '0');
                if (s.Length >= 8)
                {
                    string majorPart = s.Substring(0, s.Length - 4); // 前 4 位
                    string minorPart = s.Substring(s.Length - 4);    // 后 4 位
                    if (TryParseHex(majorPart, out int major) && TryParseHex(minorPart, out int minor))
                    {
                        if (major == 0 && minor == 0) return ver;
                        return $"{major}.{minor}";
                    }
                }
            }
            return ver;
        }

        private static bool TryParseHex(string hex, out int value)
        {
            value = 0;
            if (string.IsNullOrEmpty(hex)) return false;
            return int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out value);
        }

        private static void ExtractIcon(ApkInfo info, string apkPath)
        {
            try
            {
                using var fs = new FileStream(apkPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var zip = new ZipArchive(fs, ZipArchiveMode.Read);
                // 1. 收集候选路径（来自 aapt badging / icon 资源）
                var candidates = new List<string>();
                foreach (var p in info.IconPaths) AddCandidate(candidates, p);
                AddCandidate(candidates, info.IconResource);

                // 2. 如果 icon 指向 XML（自适应图标 / vector drawable），解析 XML 拿到 foreground 路径
                string iconRes = NormalizePath(info.IconResource);
                List<string> extraFromXml = null;
                if (!string.IsNullOrEmpty(iconRes) && iconRes.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    extraFromXml = ResolveIconFromAdaptiveXml(zip, apkPath, iconRes);
                    if (extraFromXml != null && extraFromXml.Count > 0)
                        foreach (var p in extraFromXml) AddCandidate(candidates, p);
                }

                // 3. 优先取 PNG/WEBP（非 XML）图片，按密度优先级排序
                // 先反转一次，因为本身就是从小到大存储的
                candidates.Reverse();
                var imgCandidates = candidates
                    .Where(p => IsImagePath(p))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderByDescending(p => GetDensityPriority(p))
                    .ThenByDescending(p => p.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? 2 :
                                           p.EndsWith(".webp", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                    .ToList();

                foreach (var p in imgCandidates)
                {
                    var entry = FindEntry(zip, p);
                    if (entry == null) continue;
                    var img = LoadBitmapFromEntry(entry);
                    if (img != null) { info.AppIcon = img; return; }
                }

                // 4. 补充扫描 zip 中所有常见图标名
                string[] iconPriorityPatterns = new[]
                {
                        @"app_icon\.(png|webp)$",
                        @"ic_launcher\.(png|webp)$",
                        @"^icon\.(png|webp)$",
                        @"ic_launcher.*\.(png|webp)$",
                        @"^app\.(png|webp)$"
                    };
                foreach (var entry in zip.Entries)
                {
                    string name = Path.GetFileName(entry.FullName).ToLower();
                    foreach (var pattern in iconPriorityPatterns)
                    {
                        if (Regex.IsMatch(name, pattern, RegexOptions.IgnoreCase) && entry.Length > 512)
                        {
                            var img = LoadBitmapFromEntry(entry);
                            if (img != null) { info.AppIcon = img; return; }
                        }
                    }
                }
            }
            catch { }
        }

        /// <summary>解析自适应图标 XML（如 res/BW.xml），拿到 foreground 对应的图片路径</summary>
        private static List<string> ResolveIconFromAdaptiveXml(ZipArchive zip, string apkPath, string xmlResPath)
        {
            var result = new List<string>();
            try
            {
                // 方法1：直接把 XML 作为文本读取（部分 APK 的 XML 是文本格式；大部分 release APK 的 XML 是二进制AXML，
                //       此时 LoadStream/解压后是二进制，直接读取是乱码，需要借助 aapt dump xmltree）
                var xmlEntry = FindEntry(zip, xmlResPath);
                string xmlText = null;
                if (xmlEntry != null)
                {
                    using var ms = new MemoryStream();
                    using (var s = xmlEntry.Open()) s.CopyTo(ms);
                    ms.Position = 0;
                    byte[] head = new byte[Math.Min(8, ms.Length)];
                    ms.Read(head, 0, head.Length);
                    ms.Position = 0;
                    // AXML 二进制XML以 0x00080003 开头（little-endian 魔数），普通文本 XML 以 '<' (0x3C) 开头
                    if (head.Length > 0 && head[0] == 0x3C)
                    {
                        using var sr = new StreamReader(ms, Encoding.UTF8);
                        xmlText = sr.ReadToEnd();
                    }
                }

                // 方法2：用 aapt dump xmltree 获取 XML 结构（对二进制 XML 也有效）
                if (string.IsNullOrEmpty(xmlText))
                {
                    try
                    {
                        string resourceName = "@" + xmlResPath.Replace('\\', '/').Replace(".xml", "");
                        // aapt2 需要加上 --file
                        string dump = RunAapt($"dump xmltree \"{apkPath}\" --file {xmlResPath}");
                        xmlText = dump; // dump 文本里包含 drawable 引用路径
                        ExtractDrawableRefsFromDump(dump, xmlResPath, result);
                    }
                    catch { }
                }

                if (!string.IsNullOrEmpty(xmlText) && result.Count == 0)
                    ExtractDrawableRefsFromDump(xmlText, xmlResPath, result);
            }
            catch { }
            // 排除掉非图片路径，SVG/VectorDrawable XML 没必要解析，缺省就是了
            result = result.Where(p => IsImagePath(p)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            return result;
        }

        /// <summary>
        /// 从 XML 文本 / aapt xmltree dump 中提取 android:drawable / android:src 的资源引用，
        /// 并将其映射为 res/... 路径。
        /// </summary>
        /// <param name="xmlResText"></param>
        /// <param name="xmlResPath"></param>
        /// <param name="result"></param>
        private static void ExtractDrawableRefsFromDump(string xmlResText, string xmlResPath, List<string> result)
        {
            if (string.IsNullOrWhiteSpace(xmlResText))
                return;

            var collected = new HashSet<string>(StringComparer.Ordinal);

            // 抓取 drawable 属性 @0x...
            var ridMatches = Regex.Matches(xmlResText,
                @"(?:http://schemas\.android\.com/apk/res/android:|android:)" +
                @"drawable\s*\([^)]*\)\s*=\s*@(0x[0-9a-fA-F]+)",
                RegexOptions.IgnoreCase);

            var resourceIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in ridMatches)
                resourceIds.Add(m.Groups[1].Value);

            // 字面引用 @mipmap/xxx
            var namedMatches = Regex.Matches(xmlResText,
                @"(?:http://schemas\.android\.com/apk/res/android:|android:)" +
                @"drawable\s*=\s*""@(?:drawable|mipmap)/([^""]+)""",
                RegexOptions.IgnoreCase);

            ResourceFileMap rMap;
            try
            {
                string dump = RunAapt($"dump resources \"{_lastWorkPath}\"");
                rMap = ResourceFileMap.Parse(dump);
            }
            catch
            {
                result.AddRange(collected);
                return;
            }

            // 通过资源路径反查 resourceId
            bool bIdtrue = rMap.TryGetOwnerResourceId(xmlResPath, out string iconId);
            // 如果能查到，那就是这个就是图标资源所在其他作备选
            if (bIdtrue)
            {
                if (rMap.TryGetFilesByRid(iconId, out var files))
                {
                    foreach (var f in files)
                        collected.Add(f);
                }
            }
            else if (resourceIds.Count == 0)
            {
                foreach (Match m in namedMatches)
                {
                    var tmp = new List<string>();
                    TryAddDrawableByName(m.Groups[1].Value, tmp);
                    foreach (var s in tmp) collected.Add(s);
                }
            }
            else
            {
                foreach (var rid in resourceIds)
                {
                    if (rMap.TryGetFilesByRid(rid, out var files))
                    {
                        foreach (var f in files)
                            collected.Add(f);
                    }
                }
            }

            result.AddRange(collected);
        }



        // 临时路径，供 ExtractDrawableRefsFromDump 调用 aapt 时使用（因apkPath 参数在内部方法里）
        [ThreadStatic] private static string _lastWorkPath;

        private static void TryAddDrawableByName(string name, List<string> result)
        {
            // 只返回候选模式，真正查找由外层 FindEntry 在 zip 中做
            string[] dirs = { "mipmap-xxxhdpi-v4", "mipmap-xxhdpi-v4", "mipmap-xhdpi-v4", "mipmap-hdpi-v4",
                "mipmap-mdpi-v4", "mipmap-anydpi-v26", "drawable-xxxhdpi-v4", "drawable-xxhdpi-v4",
                "drawable-xhdpi", "drawable-hdpi", "drawable-mdpi", "mipmap-xxxhdpi", "mipmap-xxhdpi",
                "mipmap-xhdpi", "mipmap-hdpi", "mipmap-mdpi", "drawable-xxxhdpi", "drawable-xxhdpi" };
            string[] exts = { ".png", ".webp" };
            foreach (var dir in dirs)
            {
                foreach (var ext in exts)
                {
                    result.Add($"res/{dir}/{name}{ext}");
                }
            }
        }

        private static bool IsImagePath(string p)
        {
            if (string.IsNullOrEmpty(p)) return false;
            return p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                || p.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)
                || p.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                || p.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase);
        }

        private static string NormalizePath(string p)
        {
            if (string.IsNullOrWhiteSpace(p)) return null;
            p = p.Trim().Trim('\'').Trim();
            if (p.StartsWith("/")) p = p.Substring(1);
            return p;
        }

        private static void AddCandidate(List<string> list, string path)
        {
            string p = NormalizePath(path);
            if (string.IsNullOrEmpty(p)) return;
            if (!list.Contains(p, StringComparer.OrdinalIgnoreCase))
                list.Add(p);
        }

        private static ZipArchiveEntry FindEntry(ZipArchive zip, string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var e = zip.GetEntry(path);
            if (e != null) return e;
            foreach (var entry in zip.Entries)
            {
                if (string.Equals(entry.FullName, path, StringComparison.OrdinalIgnoreCase))
                    return entry;
            }
            return null;
        }

        private static int GetDensityPriority(string path)
        {
            if (path == null) return 0;
            string l = path.ToLowerInvariant();
            if (l.Contains("xxxhdpi")) return 9;
            if (l.Contains("xxhdpi")) return 8;
            if (l.Contains("xhdpi")) return 7;
            if (l.Contains("tvdpi")) return 6;
            if (l.Contains("hdpi")) return 5;
            if (l.Contains("mdpi")) return 4;
            if (l.Contains("ldpi")) return 3;
            if (l.Contains("anydpi")) return 2;
            if (l.Contains("nodpi")) return 1;
            return 0;
        }

        private static Image LoadBitmapFromEntry(ZipArchiveEntry entry)
        {
            try
            {
                using var stream = entry.Open();
                using var ms = new MemoryStream();
                stream.CopyTo(ms);
                // 如果图片文件过小，可能不是有效图片，直接返回 null
                if (ms.Length < 512) return null;
                ms.Position = 0;

                Image img = null;
                if (Path.GetExtension(entry.FullName).ToLower() == ".webp")
                {
                    bool dllExt = false;
                    if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
                    {
                        dllExt = File.Exists(Path.Combine(Environment.CurrentDirectory, "runtimes\\win-arm64\\native\\libwebp.dll"));
                    }
                    else if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
                    {
                        dllExt = File.Exists(Path.Combine(Environment.CurrentDirectory, "runtimes\\win-x64\\native\\libwebp.dll"));
                    }
                    else if (RuntimeInformation.ProcessArchitecture == Architecture.X86)
                    {
                        dllExt = File.Exists(Path.Combine(Environment.CurrentDirectory, "runtimes\\win-x86\\native\\libwebp.dll"));
                    }
                    if (dllExt)
                    {
                        Bitmap bitmap = new Imazen.WebP.SimpleDecoder().DecodeFromStream(ms);
                        img = bitmap;
                    }
                }

                if (img == null)
                {
                    try
                    {
                        ms.Position = 0;
                        img = Image.FromStream(ms, false, false);
                    }
                    catch { img = null; }
                    if (img == null)
                    {
                        ms.Position = 0;
                        try { img = new Bitmap(ms); } catch { img = null; }
                    }
                }
                if (img == null) return null;

                // 深拷贝，切断与 ms 的关联
                var result = new Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(result))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(img, 0, 0, img.Width, img.Height);
                }
                img.Dispose();
                return result;
            }
            catch { return null; }
        }

        private static string GetSignatureInfo(string apkPath)
        {
            try
            {
                string apksigner = ConfigHelper.GetApksignerExe();
                if (!string.IsNullOrEmpty(apksigner) && File.Exists(apksigner))
                {
                    string result = RunProcessCombined(apksigner, $"verify --print-certs -v \"{apkPath}\"", Encoding.Default);
                    if (string.IsNullOrWhiteSpace(result))
                        return I18N.T("未能获取签名信息（该APK可能未签名）");
                    return result;
                }
                return I18N.T("未找到 apksigner，请先在 软件→配置工具路径 中设置 apksigner（位于 Android SDK 的 build-tools 目录）。");
            }
            catch (Exception ex)
            {
                return I18N.T("读取签名失败：") + ex.Message;
            }
        }

        private static string GetSignatureInfoFromKeytool(string apkPath)
        {
            try
            {
                string keytool = ConfigHelper.GetKeyToolExe();
                if (!string.IsNullOrEmpty(keytool) && File.Exists(keytool))
                {
                    string result = RunProcessCombined(keytool, $"-printcert -jarfile \"{apkPath}\"", Encoding.Default);
                    if (string.IsNullOrWhiteSpace(result))
                        return I18N.T("未能获取签名信息（该APK可能未签名）");
                    return result;
                }
                return I18N.T("找不到keytool，请配置JDK路径");
            }
            catch (Exception ex)
            {
                return I18N.T("读取签名失败：") + ex.Message;
            }
        }

        /// <summary>
        /// 签名apk，支持 v1/v2/v3/v4 签名，v1/v2/v3/v4 签名可同时启用，v1/v2/v3/v4 签名的启用与否由 v1234 参数控制：
        /// 二进制位表示法：v1=1，v2=2，v3=4，v4=8，启用的签名类型对应的位为 1，未启用的签名类型对应的位为 0。
        /// =0为默认，交由程序判断。
        /// </summary>
        /// <param name="apkPath"></param>
        /// <param name="keystore"></param>
        /// <param name="alias"></param>
        /// <param name="keypassword"></param>
        /// <param name="kspassword"></param>
        /// <param name="v1234">二进制位表示法：v1=1，v2=2，v3=4，v4=8，启用的签名类型对应的位为 1，未启用的签名类型对应的位为 0。</param>
        /// <param name="progress"></param>
        /// <returns></returns>
        public static bool SignApk(string apkPath, string keystore, string alias, string keypassword, string kspassword, int v1234 = 0, IProgress<string> progress = null)
        {
            try
            {
                // string jarsigner = ConfigHelper.GetJarSignerExe();
                string apksigner = ConfigHelper.GetApksignerExe();
                if (!File.Exists(apksigner))
                    throw new FileNotFoundException(I18N.T("找不到 apksigner，请配置路径"));
                if (!File.Exists(keystore))
                    throw new FileNotFoundException(I18N.T("签名文件不存在"));

                // 对齐，把zipalign认为是aapt2或者apksigner的附属，在这俩路径下查找
                string zipalignDir;
                if (!string.IsNullOrEmpty(ConfigHelper.GetAaptExe()))
                {
                    zipalignDir = Path.GetDirectoryName(ConfigHelper.GetAaptExe()) ?? "";
                }
                else if (!string.IsNullOrEmpty(ConfigHelper.GetApksignerExe()))
                {
                    zipalignDir = Path.GetDirectoryName(ConfigHelper.GetApksignerExe()) ?? "";
                }
                else
                {
                    zipalignDir = string.Empty;
                }

                if (!string.IsNullOrEmpty(zipalignDir))
                {
                    string zipalign = Path.Combine(zipalignDir, "zipalign.exe");
                    if (File.Exists(zipalign))
                    {
                        string signedApk = apkPath + ".signed";
                        progress?.Report(I18N.T("正在对齐优化..."));
                        RunProcess(zipalign, $"-f 4 \"{apkPath}\" \"{signedApk}\"");
                        if (File.Exists(signedApk))
                        {
                            File.Delete(apkPath);
                            File.Move(signedApk, apkPath);
                        }
                    }
                }

                // 解析v1234参数，生成 --v1-signing-enabled/--v2-signing-enabled/--v3-signing-enabled/--v4-signing-enabled 参数
                string v1Enabled = (v1234 & 1) != 0 ? "--v1-signing-enabled true" : "--v1-signing-enabled false";
                string v2Enabled = (v1234 & 2) != 0 ? "--v2-signing-enabled true" : "--v2-signing-enabled false";
                string v3Enabled = (v1234 & 4) != 0 ? "--v3-signing-enabled true" : "--v3-signing-enabled false";
                string v4Enabled = (v1234 & 8) != 0 ? "--v4-signing-enabled true" : "--v4-signing-enabled false";

                string args1234 = v1234 == 0 ? string.Empty : $"{v1Enabled} {v2Enabled} {v3Enabled} {v4Enabled}";

                progress?.Report(I18N.T("正在签名 ") + Path.GetFileName(apkPath) + I18N.T(" 请稍候..."));
                // string args = $"-verbose -sigalg SHA1withRSA -digestalg SHA1 -keystore \"{keystore}\" -storepass \"{password}\" \"{apkPath}\" {alias}";
                string args = $"sign --ks \"{keystore}\" --ks-pass pass:\"{kspassword}\" --key-pass pass:\"{keypassword}\" --ks-key-alias {alias} {args1234} --out \"{apkPath}\" \"{apkPath}\"";

                var psi = new ProcessStartInfo
                {
                    FileName = apksigner,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                    CreateNoWindow = true
                };

                StringBuilder sbOutput = new StringBuilder();
                StringBuilder sbError = new StringBuilder();

                using (var proc = Process.Start(psi))
                {
                    proc.OutputDataReceived += (s, e) =>
                    {
                        if (e.Data != null)
                        {
                            sbOutput.AppendLine(e.Data);
                        }
                    };
                    proc.ErrorDataReceived += (s, e) =>
                    {
                        if (e.Data != null)
                        {
                            sbError.AppendLine(e.Data);
                        }
                    };
                    proc.BeginOutputReadLine();
                    proc.BeginErrorReadLine();
                    ProcessId = proc.Id;
                    if (!proc.WaitForExit(60000))
                    {
                        ProcessId = -1;
                        try { proc.Kill(); } catch { }
                        throw new Exception(I18N.T("签名超时"));
                    }
                    proc.WaitForExit();
                    if (proc.ExitCode != 0)
                    {
                        ProcessId = -1;
                        throw new Exception(I18N.T("签名失败：") + (string.IsNullOrEmpty(sbError.ToString()) ? sbOutput.ToString() : sbError.ToString()));
                    }
                }

                progress?.Report(Path.GetFileName(apkPath) + I18N.T(" 签名完成"));
                ProcessId = -1;
                return true;
            }
            catch (Exception ex)
            {
                progress?.Report(I18N.T("签名失败：") + ex.Message);
                ProcessId = -1;
                return false;
            }
        }

        public static bool CreateKeystore(string keystorePath, string alias, string password,
            string validity, string dname, IProgress<string> progress = null)
        {
            try
            {
                string keytool = ConfigHelper.GetKeyToolExe();
                if (!File.Exists(keytool))
                    throw new FileNotFoundException(I18N.T("找不到keytool，请配置JDK路径"));

                progress?.Report(I18N.T("正在创建签名文件..."));
                string args = $"-genkey -v -keystore \"{keystorePath}\" -alias {alias} " +
                    $"-keyalg RSA -keysize 2048 -validity {validity} " +
                    $"-storepass \"{password}\" -keypass \"{password}\" " +
                    $"-dname \"{dname}\"";

                var psi = new ProcessStartInfo
                {
                    FileName = keytool,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.Default,
                    StandardErrorEncoding = Encoding.Default,
                    CreateNoWindow = true
                };
                StringBuilder sbError = new StringBuilder();
                StringBuilder sbOutput = new StringBuilder();
                using (var proc = Process.Start(psi))
                {
                    proc.OutputDataReceived += (s, e) =>
                    {
                        if (e.Data != null) sbOutput.AppendLine(e.Data);
                    };
                    proc.ErrorDataReceived += (s, e) =>
                    {
                        if (e.Data != null) sbError.AppendLine(e.Data);
                    };
                    proc.BeginOutputReadLine();
                    proc.BeginErrorReadLine();
                    ProcessId = proc.Id;
                    if (!proc.WaitForExit(30000))
                    {
                        ProcessId = -1;
                        try { proc.Kill(); } catch { }
                        throw new Exception(I18N.T("创建签名文件超时"));
                    }
                    proc.WaitForExit();
                    if (proc.ExitCode != 0)
                    {
                        ProcessId = -1;
                        throw new Exception(I18N.T("创建失败：") + (string.IsNullOrEmpty(sbError.ToString()) ? sbOutput.ToString() : sbError.ToString()));
                    }
                }

                progress?.Report(I18N.T("签名文件创建成功"));
                ProcessId = -1;
                return true;
            }
            catch (Exception ex)
            {
                progress?.Report(I18N.T("创建失败：") + ex.Message);
                ProcessId = -1;
                return false;
            }
        }

        private static string RunAapt(string arguments, bool createNoWin = true)
        {
            if (string.IsNullOrEmpty(Aapt2FullVersion)) GetAapt2Version();
            // 记录最后一次 aapt 工作路径，供 dump xmltree/resources 时使用
            var m = Regex.Match(arguments, @"""([^""]+\.apk)""");
            if (m.Success) _lastWorkPath = m.Groups[1].Value;
            // aapt 在中文 Windows 下输出 UTF-8（aapt 自己内部用 UTF-8 写 stdout）
            return RunProcess(ConfigHelper.GetAaptExe(), arguments, new UTF8Encoding(false), createNoWin);
        }

        private static string RunProcess(string fileName, string arguments)
        {
            return RunProcess(fileName, arguments, Encoding.Default);
        }

        private static string RunProcess(string fileName, string arguments, Encoding encoding, bool createNoWin = true)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = encoding,
                StandardErrorEncoding = encoding,
                CreateNoWindow = createNoWin
            };

            StringBuilder sbOut = new StringBuilder();
            StringBuilder sbErr = new StringBuilder();

            using var proc = Process.Start(psi) ?? throw new Exception(I18N.T("无法启动进程：") + fileName);

            // 订阅异步输出，后台自动消费管道，避免堵塞
            proc.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null) sbOut.AppendLine(e.Data);
            };
            proc.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null) sbErr.AppendLine(e.Data);
            };

            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            ProcessId = proc.Id;
            proc.WaitForExit();

            string output = sbOut.ToString();
            string error = sbErr.ToString();

            if (!string.IsNullOrWhiteSpace(error) && string.IsNullOrWhiteSpace(output))
            {
                ProcessId = -1;
                Console.WriteLine(error);
                throw new Exception(error);
            }
            ProcessId = -1;
            return output;
        }

        /// <summary>
        /// 运行外部程序，并使输出信息和错误信息合并后返回，不会把Error当异常抛出
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="arguments"></param>
        /// <param name="encoding"></param>
        /// <param name="timeoutMs"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="TimeoutException"></exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0270:使用 COALESCE 表达式", Justification = "<挂起>")]
        private static string RunProcessCombined(string fileName, string arguments, Encoding encoding, int timeoutMs = 120000)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = encoding,
                StandardErrorEncoding = encoding,
                CreateNoWindow = true
            };

            StringBuilder sbCombined = new StringBuilder();

            using var proc = Process.Start(psi);
            if (proc == null)
                throw new Exception(I18N.T("无法启动进程：") + fileName);

            proc.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    sbCombined.AppendLine(e.Data);
                }
            };
            proc.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    sbCombined.AppendLine(e.Data);
                }
            };

            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            ProcessId = proc.Id;
            bool exited = proc.WaitForExit(timeoutMs);
            if (!exited)
            {
                try { proc.Kill(); } catch { }
                ProcessId = -1;
                throw new TimeoutException(I18N.T("进程执行超时：") + fileName);
            }

            ProcessId = -1;
            return sbCombined.ToString();
        }

        private static void ReportProgress(int progress, string status)
        {
            OnProgress?.Invoke(progress, status);
        }
    }
}
