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
using System.Text.RegularExpressions;

namespace ApkInfoViewer
{
    internal static class AabParser
    {
        private sealed class XNode
        {
            public string Name;
            public int Indent;
            public readonly Dictionary<string, string> Attrs = new Dictionary<string, string>(StringComparer.Ordinal);
            public readonly List<XNode> Children = new List<XNode>();
        }

        private static string Unquote(string s)
        {
            if (s == null) return null;
            s = s.Trim();
            if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"')
            {
                s = s.Substring(1, s.Length - 2);
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == '\\' && i + 1 < s.Length)
                    {
                        char c = s[++i];
                        sb.Append(c == 'n' ? '\n' : c == 't' ? '\t' : c);
                    }
                    else sb.Append(s[i]);
                }
                return sb.ToString();
            }
            return s;
        }

        // 把 aapt2 dump xmltree 的缩进文本还原成节点树
        private static XNode ParseXmlTreeNodes(string dumpContent)
        {
            var root = new XNode { Name = "#root", Indent = -1 };
            var stack = new List<XNode> { root };
            XNode last = null;

            foreach (var raw in dumpContent.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                int indent = 0;
                while (indent < raw.Length && raw[indent] == ' ') indent++;
                string t = raw.Substring(indent).TrimEnd('\r');

                if (t.StartsWith("E: "))
                {
                    string name = t.Substring(3);
                    int p = name.IndexOf(" (line=", StringComparison.Ordinal);
                    if (p > 0) name = name.Substring(0, p);

                    // 同层或更深层先出栈，不依赖 indent/2
                    while (stack.Count > 1 && stack[stack.Count - 1].Indent >= indent)
                        stack.RemoveAt(stack.Count - 1);

                    var node = new XNode { Name = name.Trim(), Indent = indent };
                    stack[stack.Count - 1].Children.Add(node);
                    stack.Add(node);
                    last = node;
                }
                else if (t.StartsWith("A: ") && last != null)
                {
                    string body = t.Substring(3);
                    string rawValue = null;

                    // 剥掉行尾 (Raw: "...")，优先用 Raw（protectionLevel 之类才有可读值）
                    int rawIdx = body.LastIndexOf(" (Raw: ", StringComparison.Ordinal);
                    if (rawIdx >= 0)
                    {
                        string rawPart = body.Substring(rawIdx + 6).TrimEnd();
                        if (rawPart.EndsWith(")")) rawPart = rawPart.Substring(0, rawPart.Length - 1);
                        rawValue = Unquote(rawPart);
                        body = body.Substring(0, rawIdx);
                    }

                    int eq = body.IndexOf('=');
                    if (eq <= 0) continue;

                    string key = body.Substring(0, eq);
                    string value = rawValue ?? Unquote(body.Substring(eq + 1));

                    key = Regex.Replace(key, @"\(0x[0-9a-fA-F]+\)$", "").Trim(); // 去资源 ID
                    int colon = key.LastIndexOf(':');
                    if (colon >= 0) key = key.Substring(colon + 1);              // 去命名空间

                    if (!last.Attrs.ContainsKey(key)) last.Attrs[key] = value;
                }
                // 以 T: / N: 开头的情况直接跳过
            }
            return root;
        }

        private static XNode First(XNode n, string name)
        {
            return n.Children.FirstOrDefault(c => c.Name == name);
        }
        private static IEnumerable<XNode> Kids(XNode n, string name)
        {
            return n.Children.Where(c => c.Name == name);
        }
        private static string A(XNode n, string key)
        {
            if (n == null) return null;
            return n.Attrs.TryGetValue(key, out string v) ? v : null;
        }
        private static string Digits(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            var m = Regex.Match(v, @"\d+");
            return m.Success ? m.Value : null;
        }

        public static void ParseManifestDump(string dumpContent, ApkInfo apkinfo)
        {
            var root = ParseXmlTreeNodes(dumpContent);
            var man = First(root, "manifest");
            if (man == null) return;

            // manifest
            apkinfo.PackageName = A(man, "package");
            apkinfo.VersionName = A(man, "versionName");
            apkinfo.VersionCode = Digits(A(man, "versionCode"));
            apkinfo.CompileSdkVersion = Digits(A(man, "compileSdkVersion"));
            apkinfo.CompileSdkVersionCodename = A(man, "compileSdkVersionCodename");
            apkinfo.PlatformBuildVersionName = A(man, "platformBuildVersionName");
            apkinfo.PlatformBuildVersionCode = Digits(A(man, "platformBuildVersionCode"));

            // uses-sdk（缺失时回落到 manifest 上的属性，老包会这么写）
            var sdk = First(man, "uses-sdk");
            apkinfo.MinSdkVersion = Digits(A(sdk ?? man, "minSdkVersion"));
            apkinfo.TargetSdkVersion = Digits(A(sdk ?? man, "targetSdkVersion"));

            // uses-feature
            foreach (var f in Kids(man, "uses-feature"))
            {
                string feName = A(f, "name");
                string gl = A(f, "glEsVersion");

                if (gl != null)
                {
                    if (gl.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
                        uint.TryParse(gl.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out uint glVer))
                        apkinfo.GlEsVersion = (glVer >> 16) + "." + (glVer & 0xFFFF); // 3.2，不是 >>8
                    else apkinfo.GlEsVersion = gl;
                    continue;
                }

                if (string.IsNullOrEmpty(feName)) continue;
                string attr = (A(f, "required") == "false") ? "uses-feature-not-required" : "uses-feature";
                if (!apkinfo.Features.Any(x => x.Name == feName))
                    apkinfo.Features.Add((attr, feName));
            }

            // uses-permission / permission 定义
            foreach (var p in man.Children.Where(c => c.Name == "uses-permission" || c.Name == "permission"))
            {
                string pn = A(p, "name");
                if (!string.IsNullOrWhiteSpace(pn) && !apkinfo.Permissions.Contains(pn))
                    apkinfo.Permissions.Add(pn);
            }

            // application
            var app = First(man, "application");
            if (app != null)
            {
                string appLabel = A(app, "label");
                apkinfo.DefaultLabel = (appLabel != null && appLabel.StartsWith("@")) ? A(app, "name") : appLabel;
                if (!apkinfo.Labels.ContainsKey("默认"))
                    apkinfo.Labels["默认"] = apkinfo.DefaultLabel;
                apkinfo.IconResource = A(app, "icon");
                apkinfo.Banner = A(app, "banner");
                apkinfo.IsGame = string.Equals(A(app, "isGame"), "true", StringComparison.OrdinalIgnoreCase);
                apkinfo.SupportsTv = string.Equals(A(app, "supportsTv"), "true", StringComparison.OrdinalIgnoreCase);

                // 其余 application 属性全部进 Properties（排除 name / label，与原逻辑一致）
                foreach (var kv in app.Attrs)
                {
                    if (kv.Key == "name" || kv.Key == "label") continue;
                    if (!apkinfo.Properties.ContainsKey(kv.Key))
                        apkinfo.Properties[kv.Key] = kv.Value;
                }
            }

            // launchable activity：必须 action=MAIN + category=LAUNCHER（在同一个 intent-filter 内）
            string mainActivity = null;
            foreach (var act in app == null ? Enumerable.Empty<XNode>()
                                            : app.Children.Where(c => c.Name == "activity" || c.Name == "activity-alias"))
            {
                string actName = A(act, "name");
                if (string.IsNullOrEmpty(actName)) continue;
                bool.TryParse(A(act, "exported"), out bool exported);
                // 存入 Activities
                if (!apkinfo.Activities.ContainsKey(actName))
                {
                    apkinfo.Activities.Add(actName, exported.ToString());
                }
                foreach (var filter in Kids(act, "intent-filter"))
                {
                    bool hasMain = false, hasLauncher = false, hasLeanback = false;
                    foreach (var ch in filter.Children)
                    {
                        string n = A(ch, "name");
                        if (ch.Name == "action" && n == "android.intent.action.MAIN") hasMain = true;
                        if (ch.Name == "category" && n == "android.intent.category.LAUNCHER") hasLauncher = true;
                        if (ch.Name == "category" && n == "android.intent.category.LEANBACK_LAUNCHER") hasLeanback = true;
                    }

                    if (hasMain && hasLauncher && apkinfo.LaunchableActivity == null)
                        apkinfo.LaunchableActivity = actName;
                    if (hasMain) mainActivity ??= actName;
                    if (hasLeanback && apkinfo.LeanbackLaunchableActivity == null)
                        apkinfo.LeanbackLaunchableActivity = actName;
                }
            }
            apkinfo.LaunchableActivity ??= mainActivity;

            // manifest 上的杂项
            foreach (var kv in man.Attrs)
            {
                if (new[] { "package", "versionName", "versionCode", "compileSdkVersion",
                    "compileSdkVersionCodename", "platformBuildVersionName",
                    "platformBuildVersionCode", "minSdkVersion", "targetSdkVersion",
                    "sharedUserId", "sharedUserLabel" }.Contains(kv.Key)) continue;
                if (!apkinfo.OtherInfo.Any(o => o.Key == kv.Key))
                    apkinfo.OtherInfo.Add((kv.Key, kv.Value));
            }
        }


        // 原有dump文本解析逻辑
        public static ApkInfo Parse(string dumpContent, bool liteinfo, string apkFilePath = null)
        {
            var apkinfo = new ApkInfo
            {
                RawDump = dumpContent
            };

            if (!string.IsNullOrWhiteSpace(apkFilePath) && File.Exists(apkFilePath))
            {
                apkinfo.FilePath = Path.GetFullPath(apkFilePath);
                ParseApkZip(apkinfo, apkFilePath, liteinfo);
            }

            ParseManifestDump(dumpContent, apkinfo);

            if (!string.IsNullOrWhiteSpace(apkinfo.IconResource) && apkinfo.IconPaths.Count == 0)
            {
                if (apkinfo.IconResource.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                    apkinfo.IconResource.EndsWith(".webp", StringComparison.OrdinalIgnoreCase))
                {
                    apkinfo.IconPaths.Add(apkinfo.IconResource);
                }
            }

            return apkinfo;
        }

        public static ApkInfo ParseFromFile(string dumpFilePath, bool liteinfo, string apkFilePath = null)
        {
            string content = File.ReadAllText(dumpFilePath);
            return Parse(content, liteinfo, apkFilePath);
        }

        /// <summary>
        /// 从 aab 中提取 base\manifest\AndroidManifest.xml(null时默认)，打包成 日期+随机.xml.zip 放到临时目录
        /// </summary>
        /// <param name="aabPath">aab 完整路径</param>
        /// <returns>日期+随机.xml.zip 的完整路径</returns>
        public static string ExtractManifestToTempZip(string aabPath, string xmlpath = null)
        {
            string targetEntryName = xmlpath ?? "base/manifest/AndroidManifest.xml";

            return ZipAFile.ExtractFileToTempZip(aabPath, targetEntryName, "AndroidManifest.xml");
        }

        // 解析APK(ZIP)包内信息，自动填充NativeCode/BuildTime/AppIcon
        private static void ParseApkZip(ApkInfo apkinfo, string apkPath, bool liteinfo)
        {
            try
            {
                using var zip = ZipFile.OpenRead(apkPath);
                var abiSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var densitySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string foundIconPath = null;

                // 图标匹配优先级规则
                string[] iconPriorityPatterns = new[]
                {
                        @"app_icon\.(png|webp)$",
                        @"ic_launcher\.(png|webp)$",
                        @"^icon\.(png|webp)$",
                        @"ic_launcher.*\.(png|webp)$",
                        @"^app\.(png|webp)$"
                    };

                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    if (string.IsNullOrWhiteSpace(entry.Name)) continue;

                    // 统一路径分隔符
                    string fullPath = entry.FullName.Replace('\\', '/');
                    string fileName = Path.GetFileName(fullPath).ToLowerInvariant();
                    string extension = Path.GetExtension(fileName).ToLowerInvariant();

                    // ========== 1. 提取NativeCode(ABI架构) ==========
                    if (extension == ".so")
                    {
                        var pathParts = fullPath.Split('/');
                        for (int i = 0; i < pathParts.Length - 1; i++)
                        {
                            if (pathParts[i].Equals("lib", StringComparison.OrdinalIgnoreCase) && i + 1 < pathParts.Length)
                            {
                                string abi = pathParts[i + 1];
                                if (!string.IsNullOrWhiteSpace(abi) && !abi.Contains('.'))
                                {
                                    abiSet.Add(abi);
                                }
                                break;
                            }
                        }
                    }

                    // ========== 2. 匹配屏幕密度 ==========
                    if (fullPath.Contains("anydpi"))
                    {
                        apkinfo.SupportsAnyDensity = "true";
                    }

                    if (fullPath.Contains("mdpi") && !densitySet.Contains("mdpi"))
                    {
                        densitySet.Add("mdpi");
                    }
                    if (fullPath.Contains("hdpi") && !densitySet.Contains("hdpi"))
                    {
                        densitySet.Add("hdpi");
                    }
                    if (fullPath.Contains("xhdpi") && !densitySet.Contains("xhdpi"))
                    {
                        densitySet.Add("xhdpi");
                    }
                    if (fullPath.Contains("xxhdpi") && !densitySet.Contains("xxhdpi"))
                    {
                        densitySet.Add("xxhdpi");
                    }
                    if (fullPath.Contains("xxxhdpi") && !densitySet.Contains("xxxhdpi"))
                    {
                        densitySet.Add("xxxhdpi");
                    }

                    // ========== 3. 匹配图标文件 ==========
                    if (!liteinfo && foundIconPath == null && (extension == ".png" || extension == ".webp"))
                    {
                        // 如果IconResource已经是资源路径，优先匹配同名文件
                        if (!string.IsNullOrWhiteSpace(apkinfo.IconResource) && apkinfo.IconResource.StartsWith("@"))
                        {
                            string resName = apkinfo.IconResource.Split('/').Last().ToLowerInvariant();
                            if (fileName.StartsWith(resName))
                            {
                                foundIconPath = entry.FullName;
                            }
                        }

                        // 按优先级匹配通用图标文件名
                        if (foundIconPath == null)
                        {
                            foreach (var pattern in iconPriorityPatterns)
                            {
                                if (Regex.IsMatch(fileName, pattern, RegexOptions.IgnoreCase))
                                {
                                    foundIconPath = entry.FullName;
                                    break;
                                }
                            }
                        }

                        // 存入图标组
                        if (foundIconPath != null)
                        {
                            try
                            {
                                if (apkinfo.AppIcon == null)
                                {
                                    // 将图标流读入内存，避免Zip释放后流失效
                                    using (var stream = entry.Open())
                                    using (var ms = new MemoryStream())
                                    {
                                        stream.CopyTo(ms);
                                        ms.Position = 0;
                                        apkinfo.AppIcon = Image.FromStream(ms);
                                    }
                                    if (!apkinfo.IconPaths.Contains(foundIconPath))
                                    {
                                        apkinfo.IconPaths.Insert(0, foundIconPath);
                                    }
                                }
                            }
                            catch
                            {
                                // 图标加载失败不影响其他解析，仅添加路径
                                if (!apkinfo.IconPaths.Contains(foundIconPath))
                                {
                                    apkinfo.IconPaths.Add(foundIconPath);
                                }
                            }
                        }
                    }
                } // foreach

                // 赋值NativeCode（空格分隔多架构）
                if (abiSet.Count > 0)
                {
                    apkinfo.NativeCode = string.Join(" ", abiSet.OrderBy(a => a));
                }
                // 赋值 Denisty
                if (densitySet.Count > 0)
                {
                    apkinfo.Density = string.Join(" ", densitySet.OrderBy(a => a));
                }
            }
            catch
            {
                // ZIP文件损坏/无法打开时静默跳过
            }
        }
    } // class
}