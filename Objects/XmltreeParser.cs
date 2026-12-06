/*  XmltreeParser.cs
 *
 *      Copyright (C) 2026-2027 ApkInfoViewer Team
 *      Copyright (C) 2026-2027 kongfl888
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  解析 aapt2 dump xmltree 的输出（形如：
 *   N: android=http://schemas.android.com/apk/res/android (line=2)
 *     E: manifest (line=2)
 *       A: package="org.proj.apkinfo" (Raw: "org.proj.apkinfo")
 *       A: http://schemas.android.com/apk/res/android:versionCode(0x0101021b)=25790592 (Raw: "25790592")
 *   ）并把结果填进 ApkInfo。
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ApkInfoViewer.Objects
{
    internal class XmltreeParser
    {
        /// <param name="dump">aapt2 dump xmltree 的完整输出</param>
        /// <returns>填充后的 ApkInfo；dump 为空或不是 xmltree 格式时返回空对象</returns>
        public ApkInfo Parse(string dump)
        {
            ApkInfo apkinfo = new ApkInfo();
            Fill(apkinfo, dump);
            return apkinfo;
        }

        /// <summary>把 dump 解析结果写进已有的 ApkInfo（AppIcon 不动）。</summary>
        public void Fill(ApkInfo apkinfo, string dump)
        {
            if (apkinfo == null || string.IsNullOrWhiteSpace(dump)) return;

            Node root = ParseTree(dump);
            Node man = root.Children.FirstOrDefault(c => c.Name == "manifest");
            if (man == null) return;

            // ---- manifest ----
            apkinfo.PackageName = A(man, "package") ?? apkinfo.PackageName;
            apkinfo.VersionCode = Digits(A(man, "versionCode")) ?? apkinfo.VersionCode;
            apkinfo.VersionName = A(man, "versionName") ?? apkinfo.VersionName;
            apkinfo.RequiredSplitTypes = A(man, "requiredSplitTypes") ?? apkinfo.RequiredSplitTypes;
            apkinfo.SplitTypes = A(man, "splitTypes") ?? apkinfo.SplitTypes;
            apkinfo.CompileSdkVersion = Digits(A(man, "compileSdkVersion")) ?? apkinfo.CompileSdkVersion;
            apkinfo.CompileSdkVersionCodename = A(man, "compileSdkVersionCodename") ?? apkinfo.CompileSdkVersionCodename;
            apkinfo.PlatformBuildVersionName = A(man, "platformBuildVersionName") ?? apkinfo.PlatformBuildVersionName;
            apkinfo.PlatformBuildVersionCode = Digits(A(man, "platformBuildVersionCode")) ?? apkinfo.PlatformBuildVersionCode;

            // ---- uses-sdk（缺失时回落到 manifest 上的属性，老包会写在 manifest）----
            Node sdk = First(man, "uses-sdk");
            Node sdkSource = sdk ?? man;
            apkinfo.MinSdkVersion = Digits(A(sdkSource, "minSdkVersion")) ?? apkinfo.MinSdkVersion;
            apkinfo.TargetSdkVersion = Digits(A(sdkSource, "targetSdkVersion")) ?? apkinfo.TargetSdkVersion;

            // ---- uses-feature ----
            foreach (Node f in Kids(man, "uses-feature"))
            {
                string featureName = A(f, "name");
                string gl = A(f, "glEsVersion");

                if (!string.IsNullOrEmpty(gl))
                {
                    if (gl.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
                        uint.TryParse(gl.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out uint glVer))
                        apkinfo.GlEsVersion = (glVer >> 16) + "." + (glVer & 0xFFFF);   // 0x00030002 => 3.2
                    else
                        apkinfo.GlEsVersion = gl;
                    continue;
                }

                if (string.IsNullOrEmpty(featureName)) continue;

                string attr = string.Equals(A(f, "required"), "false", StringComparison.OrdinalIgnoreCase)
                              ? "not-required" : "";
                if (!apkinfo.Features.Any(x => x.Name == featureName))
                    apkinfo.Features.Add((attr, featureName));
            }

            // ---- uses-permission / permission 定义 ----
            foreach (Node p in man.Children.Where(c => c.Name == "uses-permission" || c.Name == "permission"))
            {
                string perm = A(p, "name");
                if (!string.IsNullOrWhiteSpace(perm) && !apkinfo.Permissions.Contains(perm))
                    apkinfo.Permissions.Add(perm);
            }

            // ---- application ----
            Node app = First(man, "application");
            if (app != null)
            {
                string icon = A(app, "icon");
                if (!string.IsNullOrEmpty(icon)) apkinfo.IconResource = icon;   // @mipmap/... 资源引用

                string banner = A(app, "banner");
                if (!string.IsNullOrEmpty(banner)) apkinfo.Banner = banner;

                string aname = A(app, "name");
                if (!string.IsNullOrEmpty(aname)) apkinfo.ApplicationName = aname;

                apkinfo.IsGame = string.Equals(A(app, "isGame"), "true", StringComparison.OrdinalIgnoreCase);
                apkinfo.SupportsTv = string.Equals(A(app, "supportsTv"), "true", StringComparison.OrdinalIgnoreCase);

                foreach (KeyValuePair<string, string> kv in app.Attrs)
                {
                    if (kv.Key == "name" || kv.Key == "label") continue;   // name 是 Application 类名
                    if (!apkinfo.Properties.ContainsKey(kv.Key))
                        apkinfo.Properties[kv.Key] = kv.Value;
                }
            }

            // ---- 启动 Activity：action=MAIN + category=LAUNCHER（必须在同一个 intent-filter 内）----
            if (app != null)
            {
                string mainFallback = null;

                foreach (Node act in app.Children.Where(c => c.Name == "activity" || c.Name == "activity-alias"))
                {
                    string actName = A(act, "name");
                    if (string.IsNullOrEmpty(actName)) continue;

                    string tagetActName = A(act, "targetActivity");
                    bool.TryParse(A(act, "exported"), out bool exported);
                    // 存入 Activities
                    if(!apkinfo.Activities.ContainsKey(actName))
                    {
                        apkinfo.Activities.Add(actName, exported.ToString());
                    }
                    if (!exported) continue;
                    foreach (Node filter in Kids(act, "intent-filter"))
                    {
                        bool hasMain = false, hasLauncher = false, hasLeanback = false;

                        foreach (Node ch in filter.Children)
                        {
                            string n = A(ch, "name");
                            if (ch.Name == "action" && n == "android.intent.action.MAIN") hasMain = true;
                            if (ch.Name == "category" && n == "android.intent.category.LAUNCHER") hasLauncher = true;
                            if (ch.Name == "category" && n == "android.intent.category.LEANBACK_LAUNCHER") hasLeanback = true;
                        }

                        if (hasMain && mainFallback == null) mainFallback = actName;
                        if (hasMain && hasLauncher && string.IsNullOrEmpty(apkinfo.LaunchableActivity))
                            apkinfo.LaunchableActivity = string.IsNullOrEmpty(tagetActName) ? actName : tagetActName;
                        if (hasLeanback && string.IsNullOrEmpty(apkinfo.LeanbackLaunchableActivity))
                            apkinfo.LeanbackLaunchableActivity = string.IsNullOrEmpty(tagetActName) ? actName : tagetActName;
                    }
                }

                if (string.IsNullOrEmpty(apkinfo.LaunchableActivity))
                    apkinfo.LaunchableActivity = mainFallback;
            }

            // ---- manifest 剩余下来的杂项 ----
            string[] consumed =
            {
                "package", "versionCode", "versionName", "compileSdkVersion", "compileSdkVersionCodename",
                "platformBuildVersionName", "platformBuildVersionCode", "minSdkVersion", "targetSdkVersion",
                "sharedUserId", "sharedUserLabel", "requiredSplitTypes", "splitTypes"
            };

            foreach (KeyValuePair<string, string> kv in man.Attrs)
            {
                if (consumed.Contains(kv.Key)) continue;
                if (!apkinfo.OtherInfo.Any(o => o.Key == kv.Key))
                    apkinfo.OtherInfo.Add((kv.Key, kv.Value));
            }
        }

        // ================= 文本 -> 节点树 =================

        private sealed class Node
        {
            public string Name;
            public int Indent;
            public readonly Dictionary<string, string> Attrs =
                new Dictionary<string, string>(StringComparer.Ordinal);
            public readonly List<Node> Children = new List<Node>();
        }

        private static Node ParseTree(string dump)
        {
            Node root = new Node { Name = "#root", Indent = -1 };
            List<Node> stack = new List<Node> { root };
            Node last = null;

            foreach (string raw in dump.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;

                int indent = 0;
                while (indent < raw.Length && raw[indent] == ' ') indent++;
                string line = raw.Substring(indent).TrimEnd('\r');

                if (line.StartsWith("E: "))
                {
                    string name = line.Substring(3);
                    int p = name.IndexOf(" (line=", StringComparison.Ordinal);
                    if (p > 0) name = name.Substring(0, p);

                    // 同层或更深层先出栈；不按 indent/2 算，缩进偶尔多两格也不会错
                    while (stack.Count > 1 && stack[stack.Count - 1].Indent >= indent)
                        stack.RemoveAt(stack.Count - 1);

                    Node node = new Node { Name = name.Trim(), Indent = indent };
                    stack[stack.Count - 1].Children.Add(node);
                    stack.Add(node);
                    last = node;
                }
                else if (line.StartsWith("A: ") && last != null)
                {
                    string body = line.Substring(3);
                    string rawValue = null;

                    // 行尾 (Raw: "...")：优先取 Raw，protectionLevel 之类才有可读值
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

                    key = Regex.Replace(key, @"\(0x[0-9a-fA-F]+\)$", "").Trim();   // 去 (0x0101021b)
                    int colon = key.LastIndexOf(':');
                    if (colon >= 0) key = key.Substring(colon + 1);                 // 去命名空间

                    if (!last.Attrs.ContainsKey(key)) last.Attrs[key] = value;
                }
                // T: / N: 忽略
            }

            return root;
        }

        private static string Unquote(string s)
        {
            if (s == null) return null;
            s = s.Trim();

            if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"')
            {
                s = s.Substring(1, s.Length - 2);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == '\\' && i + 1 < s.Length)
                    {
                        char c = s[++i];
                        sb.Append(c == 'n' ? '\n' : c == 't' ? '\t' : c);
                    }
                    else
                    {
                        sb.Append(s[i]);
                    }
                }
                return sb.ToString();
            }

            return s;
        }

        private static Node First(Node n, string name)
        {
            return n.Children.FirstOrDefault(c => c.Name == name);
        }

        private static IEnumerable<Node> Kids(Node n, string name)
        {
            return n.Children.Where(c => c.Name == name);
        }

        private static string A(Node n, string key)
        {
            if (n == null) return null;

            return n.Attrs.TryGetValue(key, out string v) ? v : null;
        }

        private static string Digits(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;

            Match m = Regex.Match(v, @"\d+");
            return m.Success ? m.Value : null;
        }
    }
}