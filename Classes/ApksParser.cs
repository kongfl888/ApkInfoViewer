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
using System.IO.Compression;

namespace ApkInfoViewer
{
    internal class ApksParser
    {
        /// <summary>base.apk 大小上限：300MB，超过则视为无法在内存中处理。</summary>
        private const long MaxBaseApkBytes = 300L * 1024 * 1024;

        private const string XmlZipFileName = "AndroidManifest.xml.zip";

        public static int DensitiesCount { get; private set; }

          /// <summary>
        /// 从 apks / xapk 中读取 base.apk 到内存，抽出 AndroidManifest.xml，
        /// 写成临时 zip（同名存在则覆盖），返回 zip 的完整路径。
        /// 任何一步失败（文件不存在、无 base.apk、超过 300MB、压缩包损坏）都返回空字符串。
        /// </summary>
        public static string GetXmlZip(string apksPath)
        {
            if (string.IsNullOrWhiteSpace(apksPath) || !File.Exists(apksPath)) return string.Empty;

            byte[] manifestBytes = null;

            try
            {
                using ZipArchive outer = ZipFile.OpenRead(apksPath);
                ZipArchiveEntry baseApk = FindBaseApk(outer);
                if (baseApk == null) return string.Empty;

                // 先看索引里记录的大小，超限就不去读了
                if (baseApk.Length > MaxBaseApkBytes) return string.Empty;

                using Stream source = baseApk.Open();
                using MemoryStream apkBuffer = new MemoryStream();   // 不按 Length 预分配，避免一次性申请 300MB
                byte[] buffer = new byte[64 * 1024];
                long total = 0;
                int read;

                while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                {
                    total += read;
                    if (total > MaxBaseApkBytes) return string.Empty;   // entry.Length 不可信时再兜一次
                    apkBuffer.Write(buffer, 0, read);
                }

                if (total == 0) return string.Empty;
                apkBuffer.Position = 0;

                // 在内存中的 base.apk 里再开一层 zip
                using ZipArchive apk = new ZipArchive(apkBuffer, ZipArchiveMode.Read);
                ZipArchiveEntry axml = FindManifestEntry(apk);
                if (axml == null) return string.Empty;

                using Stream axmlStream = axml.Open();
                using MemoryStream axmlBuffer = new MemoryStream();
                axmlStream.CopyTo(axmlBuffer);
                manifestBytes = axmlBuffer.ToArray();
            }
            catch (Exception)
            {
                return string.Empty;   // 压缩包损坏 / 加密 / 嵌套结构异常
            }

            if (manifestBytes == null || manifestBytes.Length == 0) return string.Empty;

            string zipPath = Path.Combine(Path.GetTempPath(), XmlZipFileName);

            try
            {
                if (File.Exists(zipPath)) File.Delete(zipPath);   // 存在则覆盖

                using FileStream fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None);
                using ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create);
                ZipArchiveEntry entry = zip.CreateEntry("AndroidManifest.xml", CompressionLevel.Fastest);
                using Stream es = entry.Open();
                es.Write(manifestBytes, 0, manifestBytes.Length);
            }
            catch (Exception)
            {
                return string.Empty;   // 临时目录不可写 / 文件被占用
            }

            return zipPath;
        }

        /// <summary>只解析 dump（不猜 Labels / Density）。</summary>
        public static ApkInfo Parser(string dump)
        {
            return Parser(dump, null, null);
        }

        /// <summary>解析 dump，并按 apks 包内文件名猜 Labels 与 Density（AppIcon 不赋值）。</summary>
        public static ApkInfo Parser(string dump, string apksPath)
        {
            return Parser(dump, apksPath, null);
        }

        /// <summary>解析 dump 并写入既有 ApkInfo（AppIcon / IconPaths 不会被改动）。</summary>
        public static ApkInfo Parser(string dump, string apksPath, ApkInfo apkinfo)
        {
            apkinfo ??= new ApkInfo();

            if (!string.IsNullOrWhiteSpace(dump))
                new XmltreeParser().Fill(apkinfo, dump);

            if (!string.IsNullOrWhiteSpace(apksPath))
            {
                FillFromApksFileNames(apkinfo, apksPath);
            }

            apkinfo.FilePath = apksPath;
            if (string.IsNullOrEmpty(apkinfo.DefaultLabel))
                apkinfo.DefaultLabel = apkinfo.ApplicationName;

            return apkinfo;
        }

        /// <summary>
        /// 遍历 apks 包内的 apk 文件名猜配置：
        ///   splits/base-zh.apk        -> Labels["zh"]
        ///   splits/base-zh_CN.apk     -> Labels["zh-CN"]
        ///   splits/base-xxhdpi.apk    -> Density "xxhdpi"
        ///   standalones/standalone-arm64_v8a_xxhdpi.apk -> 同时拥有 ABI 与密度
        /// 找不到 / 包损坏时保持 ApkInfo 原样，不清空已有值。
        /// </summary>
        public static void FillFromApksFileNames(ApkInfo apkinfo, string apksPath)
        {
            if (apkinfo == null) return;
            if (string.IsNullOrWhiteSpace(apksPath) || !File.Exists(apksPath)) return;

            List<string> languages = new List<string>();
            List<string> densities = new List<string>();
            List<string> nativeCodes = new List<string>();

            try
            {
                using ZipArchive zip = ZipFile.OpenRead(apksPath);
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    if (entry.FullName.EndsWith("/", StringComparison.Ordinal)) continue;        // 目录项
                    if (!entry.FullName.EndsWith(".apk", StringComparison.OrdinalIgnoreCase)) continue;  // 只要 apk

                    string baseName = Path.GetFileNameWithoutExtension(entry.FullName);

                    if (baseName.ToLower().Contains("split_") || baseName.ToLower().Contains("config."))
                        apkinfo.OtherInfo.Add((I18N.T("拆分APK"), entry.FullName));

                    foreach (string config in ExtractConfigs(baseName))
                    {
                        string density = CanonicalDensity(config);
                        if (density != null)
                        {
                            if (!densities.Contains(density)) densities.Add(density);
                            continue;
                        }

                        string abi = CanonicalAbi(config);
                        if (abi != null)
                        {
                            if (!nativeCodes.Contains(abi)) nativeCodes.Add(abi);
                            continue;
                        }

                        string lang = CanonicalLanguage(config);
                        if (lang != null && !languages.Contains(lang))
                            languages.Add(lang);
                    }
                }
            }
            catch (Exception)
            {
                return;   // 压缩包损坏 / 不可读：不动 ApkInfo
            }

            // ---- Labels：只登记语言键 ----
            // dump 里 label 是 @string/app_name 这种资源引用，拿不到各语言的实际显示名，
            // 所以这里只猜“支持哪些语言”，值使用ApplicationName或留空；需要显示文本时自行从资源表补齐。
            string aname = apkinfo.ApplicationName ?? "";
            foreach (string lang in languages)
            {
                if (!apkinfo.Labels.ContainsKey(lang))
                    apkinfo.Labels[lang] = aname;
            }

            if (languages.Count > 0 && string.IsNullOrEmpty(apkinfo.Locales))
                apkinfo.Locales = string.Join(" ", languages);

            // ---- Density：按 dpi 从小到大，空格分隔 ----
            if (densities.Count > 0)
            {
                densities.Sort((a, b) => DensityRank(a).CompareTo(DensityRank(b)));

                string joined = string.Join(" ", densities);
                apkinfo.Density = joined;
                apkinfo.Densities = joined;
            }
            DensitiesCount = densities.Count;

            // ---- NativeCode：arm64-v8a armeabi-v7a …，空格分隔 ----
            if (nativeCodes.Count > 0)
            {
                nativeCodes.Sort((a, b) => AbiRank(a).CompareTo(AbiRank(b)));
                apkinfo.NativeCode = string.Join(" ", nativeCodes);
            }
        }

        // base-zh / base-xxhdpi / base-arm64_v8a / standalone-arm64_v8a_xxhdpi
        // 第一段永远是模块名（base、module_game…），跳过；其余段按 '-' 和 '_' 拆配置限定符。
        private static readonly System.Text.RegularExpressions.Regex RegionSeparator =
            new System.Text.RegularExpressions.Regex(@"-r(?=[A-Z]{2})",
                System.Text.RegularExpressions.RegexOptions.Compiled);

        private static IEnumerable<string> ExtractConfigs(string baseName)
        {
            // base-en-rUS 先并成 base-en_rUS，否则地区段会被 '-' 拆散、丢失
            string name = RegionSeparator.Replace(baseName, "_r");
            string[] parts = name.Split('-');
            if (parts.Length <= 1)
            {
                // 分割符号也可能是点
                parts = name.Split('.');
                if (parts.Length <= 1) yield break;
            }

            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i];
                if (string.IsNullOrEmpty(part)) continue;

                // 整段本身就是 ABI / 密度 / 语言（arm64_v8a、zh、xxhdpi、zh_CN）时先按整段判，
                // 避免把 zh_CN 拆成 zh + CN 后把 CN 误当语言
                if (CanonicalAbi(part) != null || CanonicalDensity(part) != null || CanonicalLanguage(part) != null)
                {
                    yield return part;
                    continue;
                }

                // 合并命名的 standalone-x86_64_xxhdpi：先切出最长 ABI 前缀，剩下的再当配置
                if (TrySplitAbi(part, out string abiToken, out string rest))
                {
                    yield return abiToken;

                    if (!string.IsNullOrEmpty(rest))
                    {
                        foreach (string sub in rest.Split('_'))
                        {
                            if (string.IsNullOrEmpty(sub) || sub.Length == 1) continue;
                            yield return sub;
                        }
                    }
                    continue;
                }

                foreach (string sub in part.Split('_'))
                {
                    if (string.IsNullOrEmpty(sub)) continue;
                    if (sub.Length == 1) continue;        // 末尾 _2 / _3 这类去重后缀
                    yield return sub;
                }
            }
        }

        // xapk 文件名里 ABI 用下划线，badging / NativeCode 用连字符
        private static readonly Dictionary<string, string> AbiMap =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
        { "armeabi", "armeabi" },
        { "armeabi_v7a", "armeabi-v7a" },
        { "arm64_v8a", "arm64-v8a" },
        { "x86", "x86" },
        { "x86_64", "x86_64" },
        { "mips", "mips" },
        { "mips64", "mips64" },
        { "riscv64", "riscv64" }
        };

        private static readonly string[] AbiOrder =
        {
            "armeabi", "armeabi-v7a", "arm64-v8a", "x86", "x86_64", "mips", "mips64", "riscv64"
         };

        private static string CanonicalAbi(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;

            return AbiMap.TryGetValue(token, out string normalized) ? normalized : null;
        }

        // 从合并配置段里剥出最长 ABI 前缀，例如 x86_64_xxhdpi -> x86_64 + xxhdpi
        private static bool TrySplitAbi(string part, out string abiToken, out string remainder)
        {
            abiToken = null;
            remainder = part;

            string best = null;
            foreach (string key in AbiMap.Keys)
            {
                if (part.Length < key.Length) continue;
                if (!string.Equals(part, key, StringComparison.OrdinalIgnoreCase) &&
                    !part.StartsWith(key + "_", StringComparison.OrdinalIgnoreCase)) continue;

                if (best == null || key.Length > best.Length) best = key;
            }

            if (best == null) return false;

            abiToken = best;
            remainder = part.Length == best.Length ? null : part.Substring(best.Length + 1);
            return true;
        }

        private static int AbiRank(string abi)
        {
            int index = Array.IndexOf(AbiOrder, abi);
            return index < 0 ? int.MaxValue : index;
        }

        private static readonly string[] DensityOrder =
        {
            "ldpi", "mdpi", "tvdpi", "hdpi", "xhdpi", "xxhdpi", "xxxhdpi", "nodpi", "anydpi"
        };

        private static int DensityRank(string density)
        {
            int index = Array.IndexOf(DensityOrder, density);
            return index < 0 ? int.MaxValue : index;
        }

        private static string CanonicalDensity(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;

            string lower = token.ToLowerInvariant();
            return Array.IndexOf(DensityOrder, lower) >= 0 ? lower : null;   // xxhdpi / mdpi …
        }

        // 语言限定符：zh、en、fil、zh_CN、zh-rCN…
        // 故意不做 IgnoreCase：CN / rCN 这类地区段必须保持大写，不能当成语言码
        private static readonly System.Text.RegularExpressions.Regex LanguagePattern =
            new System.Text.RegularExpressions.Regex(
                @"^[a-z]{2,3}(?:(?:_|-)(?:r)?[A-Za-z]{2,4})?$",
                System.Text.RegularExpressions.RegexOptions.Compiled);

        private static string CanonicalLanguage(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            if (token.IndexOf('+') >= 0) return null;   // b+zh+Hans 这种脚本变体不猜

            if (!LanguagePattern.IsMatch(token)) return null;

            return token.Replace('_', '-').Replace("-r", "-");   // zh_CN / zh-rCN -> zh-CN
        }

        // ================= 内部工具 =================

        // 优先 base.apk；.apks（bundletool）里通常叫 base-master.apk / base-xxx.apk；
        // 都没有时退化为体积最大的 .apk。
        private static ZipArchiveEntry FindBaseApk(ZipArchive zip)
        {
            ZipArchiveEntry exact = null;
            ZipArchiveEntry startsWithBase = null;
            ZipArchiveEntry largest = null;

            foreach (ZipArchiveEntry entry in zip.Entries)
            {
                if (entry.FullName.EndsWith("/", StringComparison.Ordinal)) continue;   // 目录项

                string name = Path.GetFileName(entry.FullName);
                if (!name.EndsWith(".apk", StringComparison.OrdinalIgnoreCase)) continue;

                if (exact == null && string.Equals(name, "base.apk", StringComparison.OrdinalIgnoreCase))
                    exact = entry;

                if (startsWithBase == null && name.StartsWith("base", StringComparison.OrdinalIgnoreCase))
                    startsWithBase = entry;

                if (largest == null || entry.Length > largest.Length)
                    largest = entry;
            }

            return exact ?? startsWithBase ?? largest;
        }

        private static ZipArchiveEntry FindManifestEntry(ZipArchive zip)
        {
            foreach (ZipArchiveEntry entry in zip.Entries)
            {
                if (string.Equals(entry.FullName, "AndroidManifest.xml", StringComparison.OrdinalIgnoreCase))
                    return entry;
            }
            return null;
        }
    }
}
