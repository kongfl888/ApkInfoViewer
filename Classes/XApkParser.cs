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
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace ApkInfoViewer
{

    internal class XApkParser
    {
        // ================= 对外 API =================

        /// <summary>是否把加载失败的图标异常向上抛出（默认吞掉，只留 IconPaths 里的路径）。</summary>
        internal static bool ThrowOnIconError { get; set; }

        /// <summary>解析 JSON 文本。baseDir 为空时不读图标文件，仅把相对路径写进 IconPaths。</summary>
        internal static ApkInfo Parse(string json, string baseDir = null)
        {
            ApkInfo apkinfo = new ApkInfo();
            if (string.IsNullOrWhiteSpace(json)) return apkinfo;

            apkinfo.RawDump = json;

            JVal root;
            try
            {
                root = new JsonReader(json).Parse();
            }
            catch (FormatException)
            {
                return apkinfo;   // 档坏 / 不是合法 JSON：全部留空
            }

            if (root == null || root.Kind != JKind.Object) return apkinfo;

            Fill(apkinfo, root, baseDir);
            return apkinfo;
        }

        /// <summary>从 manifest.json 文件解析；baseDir 默认取该文件所在目录，用于定位 icon.png。</summary>
        internal ApkInfo ParseFile(string manifestJsonPath)
        {
            if (string.IsNullOrWhiteSpace(manifestJsonPath) || !File.Exists(manifestJsonPath))
                return new ApkInfo();

            string json = File.ReadAllText(manifestJsonPath, Encoding.UTF8);
            return Parse(json, Path.GetDirectoryName(Path.GetFullPath(manifestJsonPath)));
        }

        // ================= zip / xapk 读取 =================

        /// <summary>列出压缩包内的文件条目（跳过目录项），打不开返回空列表。</summary>
        public List<string> ListZipEntries(string zipPath)
        {
            List<string> names = new List<string>();
            if (string.IsNullOrWhiteSpace(zipPath) || !File.Exists(zipPath)) return names;

            try
            {
                using ZipArchive zip = ZipFile.OpenRead(zipPath);
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    if (entry.FullName.EndsWith("/", StringComparison.Ordinal)) continue;   // 目录项
                    names.Add(entry.FullName);
                }
            }
            catch (Exception) { }

            return names;
        }

        /// <summary>压缩包内是否存在该条目（匹配规则同 FindEntry），打不开返回 false。</summary>
        public bool ContainsEntry(string zipPath, string entryName)
        {
            if (string.IsNullOrWhiteSpace(zipPath) || string.IsNullOrWhiteSpace(entryName)) return false;
            if (!File.Exists(zipPath)) return false;

            try
            {
                using ZipArchive zip = ZipFile.OpenRead(zipPath);
                return FindEntry(zip, entryName) != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>读取一个条目的原始字节；找不到 / 读失败返回 null。</summary>
        public byte[] ReadEntryBytes(string zipPath, string entryName)
        {
            TryReadEntryBytes(zipPath, entryName, out byte[] data);
            return data;
        }

        /// <summary>同上，bool 返回是否成功，data 失败时为 null。</summary>
        public static bool TryReadEntryBytes(string zipPath, string entryName, out byte[] data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(zipPath) || string.IsNullOrWhiteSpace(entryName)) return false;
            if (!File.Exists(zipPath)) return false;

            try
            {
                using ZipArchive zip = ZipFile.OpenRead(zipPath);
                ZipArchiveEntry entry = FindEntry(zip, entryName);
                if (entry == null) return false;

                data = ReadEntryBytes(entry);
                return data != null;
            }
            catch (Exception)
            {
                data = null;   // 压缩包损坏 / 加密条目 / 读流失败
                return false;
            }
        }

        /// <summary>
        /// 一次打开压缩包读取多个文本条目，返回“请求名 → 内容”的字典。
        /// </summary>
        public Dictionary<string, string> ReadTextEntries(string zipPath, params string[] entryNames)
        {
            Dictionary<string, string> results = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(zipPath) || !File.Exists(zipPath)) return results;
            if (entryNames == null || entryNames.Length == 0) return results;

            try
            {
                using ZipArchive zip = ZipFile.OpenRead(zipPath);
                foreach (string name in entryNames)
                {
                    if (string.IsNullOrWhiteSpace(name) || results.ContainsKey(name)) continue;

                    ZipArchiveEntry entry = FindEntry(zip, name);
                    if (entry == null) continue;

                    string text = DecodeText(ReadEntryBytes(entry), null);
                    if (text != null) results[name] = text;
                }
            }
            catch (Exception) { }

            return results;
        }

        /// <summary>
        /// 从 zip/xapk/apk 中读取一个文本条目并返回其内容。
        /// entryName 可写全路径（assets/manifest.json）也可只写文件名（manifest.json）；
        /// 找不到、压缩包损坏、条目是目录时返回 null。
        /// </summary>
        public static string ReadTextEntryFromZip(string zipPath, string entryName = "manifest.json", Encoding encoding = null)
        {
            TryReadTextEntryFromZip(zipPath, entryName, encoding, out string content);
            return content;
        }

        /// <summary>同上，但用 bool 返回是否读取成功，content 失败时为 null。</summary>
        public static bool TryReadTextEntryFromZip(string zipPath, string entryName, out string content)
        {
            return TryReadTextEntryFromZip(zipPath, entryName, null, out content);
        }

        /// <summary>同上，可指定编码（默认 UTF-8，并按 BOM 自动纠正）。</summary>
        public static bool TryReadTextEntryFromZip(string zipPath, string entryName, Encoding encoding,
                                            out string content)
        {
            content = null;
            if (!TryReadEntryBytes(zipPath, entryName, out byte[] data)) return false;

            content = DecodeText(data, encoding);   // 默认 UTF-8，有 BOM 以 BOM 为准
            return content != null;
        }

        /// <summary>直接从 zip/xapk 读 manifest.json 并解析；图标从压缩包内取</summary>
        public static ApkInfo Parse(string json, bool liteinfo, string xapkPath)
        {
            ApkInfo apkinfo = new ApkInfo();

            if (json == null) return apkinfo;

            apkinfo = Parse(json, null);

            if (!string.IsNullOrWhiteSpace(xapkPath) && File.Exists(xapkPath))
            {
                apkinfo.FilePath = Path.GetFullPath(xapkPath);
            }

            if (!liteinfo && apkinfo.IconPaths.Count > 0)
            {
                try
                {
                    using ZipArchive zip = ZipFile.OpenRead(xapkPath);
                    LoadIconFromArchive(apkinfo, zip, apkinfo.IconPaths[0]);
                }
                catch (Exception)
                {
                    if (ThrowOnIconError) throw;
                }
            }

            return apkinfo;
        }

        /// <summary>
        /// 从内存中的 zip 字节解析（无需先存成文件）
        /// </summary>
        public ApkInfo ParseFromZipBytes(byte[] zipBytes)
        {
            ApkInfo apkinfo = new ApkInfo();
            if (zipBytes == null || zipBytes.Length == 0) return apkinfo;

            try
            {
                using MemoryStream ms = new MemoryStream(zipBytes, false);
                using ZipArchive zip = new ZipArchive(ms, ZipArchiveMode.Read);
                ZipArchiveEntry entry = FindEntry(zip, "manifest.json");
                if (entry == null) return apkinfo;

                string json = DecodeText(ReadEntryBytes(entry), null);
                if (json == null) return apkinfo;

                apkinfo = Parse(json, null);

                if (apkinfo.IconPaths.Count > 0)
                    LoadIconFromArchive(apkinfo, zip, apkinfo.IconPaths[0]);
            }
            catch (Exception) { }

            return apkinfo;
        }

        // 按优先级找条目：全路径完全匹配 → 忽略大小写全路径 → 任意目录下同名文件
        private static ZipArchiveEntry FindEntry(ZipArchive zip, string entryName)
        {
            string wanted = entryName.Replace('\\', '/').TrimStart('/');
            string wantedName = Path.GetFileName(wanted);

            ZipArchiveEntry exact = null;
            ZipArchiveEntry sameIgnoreCase = null;
            ZipArchiveEntry sameName = null;

            foreach (ZipArchiveEntry entry in zip.Entries)
            {
                if (entry.FullName.EndsWith("/", StringComparison.Ordinal)) continue;   // 目录项

                string full = entry.FullName.Replace('\\', '/');

                if (exact == null && full == wanted) exact = entry;
                if (sameIgnoreCase == null && string.Equals(full, wanted, StringComparison.OrdinalIgnoreCase))
                    sameIgnoreCase = entry;
                if (sameName == null && string.Equals(Path.GetFileName(full), wantedName, StringComparison.OrdinalIgnoreCase))
                    sameName = entry;
            }

            return exact ?? sameIgnoreCase ?? sameName;
        }

        private static void LoadIconFromArchive(ApkInfo apkinfo, ZipArchive zip, string iconName)
        {
            try
            {
                ZipArchiveEntry entry = FindEntry(zip, iconName);
                if (entry == null) return;

                byte[] data = ReadEntryBytes(entry);
                using MemoryStream ms = new MemoryStream(data, false);
                using Image img = Image.FromStream(ms);
                apkinfo.AppIcon = new Bitmap(img);
            }
            catch (Exception)
            {
                if (ThrowOnIconError) throw;   // 默认容忍坏图，字段留在 IconPaths 里
            }
        }

        private static byte[] ReadEntryBytes(ZipArchiveEntry entry)
        {
            using Stream raw = entry.Open();
            using MemoryStream ms = new MemoryStream();
            raw.CopyTo(ms);         // 按实际流长度读取，不信任 entry.Length
            return ms.ToArray();
        }

        private static string DecodeText(byte[] data, Encoding encoding)
        {
            if (data == null) return null;

            using MemoryStream ms = new MemoryStream(data, false);
            using StreamReader reader = new StreamReader(ms, encoding ?? Encoding.UTF8, true);
            return reader.ReadToEnd();
        }

        // ================= 字段映射 =================

        // xapk 里 ABI 名称用下划线，badging 里用连字符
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

        private static readonly HashSet<string> DensitySet =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ldpi", "mdpi", "tvdpi", "hdpi", "xhdpi", "xxhdpi", "xxxhdpi", "nodpi", "anydpi"
        };

        private static void Fill(ApkInfo apkinfo, JVal root, string baseDir)
        {
            // 基本信息
            apkinfo.PackageName = S(Prop(root, "package_name"));
            apkinfo.VersionCode = S(Prop(root, "version_code"));
            apkinfo.VersionName = S(Prop(root, "version_name"));
            apkinfo.MinSdkVersion = S(Prop(root, "min_sdk_version"));
            apkinfo.TargetSdkVersion = S(Prop(root, "target_sdk_version"));

            string appName = S(Prop(root, "name"));
            if (!string.IsNullOrEmpty(appName))
                apkinfo.DefaultLabel = appName;

            // 若导出多语言（{"labels":{"en":"Telegram","zh-CN":"Telegram"}}）则并入 Labels
            JVal labelsToken = Prop(root, "labels");
            if (labelsToken != null && labelsToken.Kind == JKind.Object)
            {
                foreach (KeyValuePair<string, JVal> kv in labelsToken.Props)
                {
                    string v = S(kv.Value);
                    if (!string.IsNullOrEmpty(v)) apkinfo.Labels[kv.Key] = v;
                }
            }

            if (!apkinfo.Labels.ContainsKey("默认"))
                apkinfo.Labels["默认"] = appName;

            // 权限
            foreach (string perm in StrList(Prop(root, "permissions")))
            {
                if (!apkinfo.Permissions.Contains(perm))
                    apkinfo.Permissions.Add(perm);
            }

            // split 配置：ABI / 密度
            List<string> configs = StrList(Prop(root, "split_configs")).ToList();

            JVal splitApks = Prop(root, "split_apks");
            if (configs.Count == 0 && splitApks != null && splitApks.Kind == JKind.Array)
            {
                // split_configs 缺失时从 split_apks 的 id 反推
                foreach (JVal apk in splitApks.Items)
                {
                    string id = S(Prop(apk, "id"));
                    if (!string.IsNullOrEmpty(id) && id.StartsWith("config.", StringComparison.OrdinalIgnoreCase))
                        configs.Add(id);
                }
            }

            List<string> abis = new List<string>();
            List<string> densities = new List<string>();

            foreach (string cfg in configs)
            {
                string id = cfg.StartsWith("config.", StringComparison.OrdinalIgnoreCase)
                            ? cfg.Substring(7)
                            : cfg;

                string abi = AbiMap.TryGetValue(id, out string mapped) ? mapped : null;
                if (abi != null)
                {
                    if (!abis.Contains(abi)) abis.Add(abi);
                }
                else if (DensitySet.Contains(id))
                {
                    if (!densities.Contains(id)) densities.Add(id);
                }
                else
                {
                    apkinfo.OtherInfo.Add(("split_config", cfg));   // 未知 config 不丢，留档
                }
            }

            if (abis.Count > 0) apkinfo.NativeCode = string.Join(", ", abis);
            if (densities.Count > 0)
            {
                apkinfo.Density = densities[0];
                apkinfo.Densities = string.Join(" ", densities);
            }

            // 图标：icon 是包内相对路径，不是 @mipmap 资源引用
            string icon = S(Prop(root, "icon"));
            if (!string.IsNullOrEmpty(icon))
                apkinfo.IconPaths.Add(icon);

            if (!string.IsNullOrEmpty(baseDir) && !string.IsNullOrEmpty(icon))
                LoadIcon(apkinfo, Path.Combine(baseDir, icon.Replace('/', Path.DirectorySeparatorChar)));

            // 其它导出字段
            string xapkVer = S(Prop(root, "xapk_version"));
            if (xapkVer != null) apkinfo.OtherInfo.Add(("Xapk版本", xapkVer));

            string totalSize = S(Prop(root, "total_size"));
            long.TryParse(totalSize, out long tsizelong);
            if (totalSize != null)
                apkinfo.OtherInfo.Add(("总大小", apkinfo.FormatFileSize(tsizelong)));

            if (splitApks != null && splitApks.Kind == JKind.Array)
            {
                foreach (JVal apk in splitApks.Items)
                {
                    string file = S(Prop(apk, "file"));
                    string id = S(Prop(apk, "id"));
                    if (string.IsNullOrEmpty(file)) continue;
                    apkinfo.OtherInfo.Add(("拆分APK",
                        string.IsNullOrEmpty(id) ? file : id + " = " + file));
                }
            }
        }

        // ================= 私有工具 =================

        private static void LoadIcon(ApkInfo apkinfo, string iconFile)
        {
            if (!File.Exists(iconFile)) return;

            if (!apkinfo.IconPaths.Contains(iconFile))
                apkinfo.IconPaths.Add(iconFile);

            try
            {
                using FileStream fs = new FileStream(iconFile, FileMode.Open, FileAccess.Read);
                using Image img = Image.FromStream(fs);
                apkinfo.AppIcon = new Bitmap(img);   // 复制一份，避免依赖已释放的流
            }
            catch (Exception)
            {
                if (ThrowOnIconError) throw;             // 默认容忍坏图，路径仍在 IconPaths 里
            }
        }

        private static string S(JVal v)
        {
            if (v == null) return null;

            switch (v.Kind)
            {
                case JKind.String:
                case JKind.Number:   // 保存原始写法：73031 不会变成 73031.0
                case JKind.Bool:
                    return v.Text;
                default:
                    return null;     // Null / 对象 / 数组不硬转字符串
            }
        }

        // 数组或单个字符串都当字符串列表处理
        private static IEnumerable<string> StrList(JVal v)
        {
            if (v == null) yield break;

            if (v.Kind == JKind.Array)
            {
                foreach (JVal item in v.Items)
                {
                    string s = S(item);
                    if (!string.IsNullOrEmpty(s)) yield return s;
                }
                yield break;
            }

            string single = S(v);
            if (!string.IsNullOrEmpty(single)) yield return single;
        }

        // 安全取子属性：父不是对象或键不存在都返回 null
        private static JVal Prop(JVal obj, string name)
        {
            if (obj == null || obj.Kind != JKind.Object || obj.Props == null) return null;

            return obj.Props.TryGetValue(name, out JVal v) ? v : null;
        }

    }
}