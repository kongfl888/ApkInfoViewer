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

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml;

namespace ApkInfoViewer
{
    /// <summary>
    /// 简易多语言管理器。
    ///  - 默认语言为"简体中文"（原样返回）。
    ///  - 从应用程序目录下 languages.xml 加载语言包，格式：
    ///      <language>
    ///        <lang name="English">
    ///          <var key="应用名称" alias="App Name" />
    ///        </lang>
    ///      </language>
    ///  - 切换语言后所有注册过的控件 / 列头 / 回调立即刷新。
    ///  - 当前选择的语言通过 ConfigHelper.Language 持久化，启动时自动还原。
    ///  - 原始中文文本保存在独立字典里（不用 Tag），避免 Tag 被其他逻辑占用，
    ///    也避免二次翻译把译文当 key。
    /// </summary>
    internal static class I18N
    {
        /// <summary>当前语言名（与 languages.xml 中 lang 节点的 name 属性一致）</summary>
        public static string CurrentLanguage { get; private set; } = "简体中文";
        /// <summary>当前语言名（与 languages.xml 中 lang 节点的 short 属性一致）</summary>
        public static string CurrentLanguageCode { get; private set; } = "";

        /// <summary>所有可用语言名（第一项总是"简体中文"）</summary>
        public static List<string> Languages { get; private set; } = new List<string> { "简体中文" };
        private static readonly Dictionary<string, string> shortCodeMap = new Dictionary<string, string>();

        // langName -> (中文key -> 译文)
        private static readonly Dictionary<string, Dictionary<string, string>> _langMap
            = new Dictionary<string, Dictionary<string, string>>();

        /// <summary>语言切换事件（内部已自动刷新所有注册项，外部可挂接做自定义刷新）</summary>
        public static event EventHandler LanguageChanged;

        // 已注册的 UI 元素
        private static readonly HashSet<Control> _rootControls = new HashSet<Control>();
        private static readonly HashSet<ToolStrip> _toolStrips = new HashSet<ToolStrip>();

        // 原文存储（不依赖控件 .Tag）
        private static readonly Dictionary<Control, string> _controlOriginals = new Dictionary<Control, string>();
        private static readonly Dictionary<ToolStripItem, string> _itemOriginals = new Dictionary<ToolStripItem, string>();
        private static readonly Dictionary<ColumnHeader, string> _columnOriginals = new Dictionary<ColumnHeader, string>();
        private static readonly List<Action> _refreshCallbacks = new List<Action>();

        /// <summary>启动时一次性调用：加载语言包并应用配置中保存的语言</summary>
        public static void InitLanguage()
        {
            LoadLanguages();

            // 读取上次用户选择的语言（ConfigHelper.LoadConfig 已在调用方执行过）
            string saved = ConfigHelper.Language;
            if (!string.IsNullOrEmpty(saved) && Languages.Contains(saved))
                CurrentLanguage = saved;
            else
                CurrentLanguage = "简体中文";
            CurrentLanguageCode = shortCodeMap.TryGetValue(CurrentLanguage, out var code) ? code : "";
        }

        /// <summary>加载 / 重载 languages.xml</summary>
        public static void LoadLanguages()
        {
            _langMap.Clear();
            Languages = new List<string> { "简体中文" };

            string xmlPath = System.IO.Path.Combine(Application.StartupPath, "languages.xml");
            if (!System.IO.File.Exists(xmlPath)) return;

            try
            {
                var doc = new XmlDocument();
                doc.Load(xmlPath);
                foreach (XmlNode langNode in doc.SelectNodes("//lang"))
                {
                    string name = langNode.Attributes?["name"]?.Value;
                    string shortCode = langNode.Attributes?["short"]?.Value;
                    if (string.IsNullOrEmpty(name)) continue;

                    var dict = new Dictionary<string, string>();
                    foreach (XmlNode varNode in langNode.SelectNodes("var"))
                    {
                        string key = varNode.Attributes?["key"]?.Value;
                        string alias = varNode.Attributes?["alias"]?.Value;
                        if (!string.IsNullOrEmpty(key) && alias != null)
                            dict[key] = alias;
                    }
                    _langMap[name] = dict;
                    shortCodeMap[name] = shortCode ?? "";
                    if (!Languages.Contains(name))
                        Languages.Add(name);
                }
            }
            catch { /* 语言包解析失败则保持默认中文 */ }
        }

        /// <summary>切换语言（会自动保存到配置、刷新所有注册UI、触发 LanguageChanged）</summary>
        public static void SwitchLanguage(string langName)
        {
            if (string.IsNullOrEmpty(langName) || !Languages.Contains(langName))
                langName = "简体中文";
            CurrentLanguage = langName;
            CurrentLanguageCode = shortCodeMap.TryGetValue(CurrentLanguage, out var code) ? code : "";
            PermissionDB.ReloadPermissions();

            // 持久化
            try { ConfigHelper.Language = langName; } catch { }

            ApplyAll();

            // 逐个隔离异常：已关闭窗体若未及时退订，也不能影响语言切换本身
            var handlers = LanguageChanged;
            if (handlers != null)
            {
                foreach (Delegate handler in handlers.GetInvocationList())
                {
                    try { ((EventHandler)handler)(null, EventArgs.Empty); } catch { }
                }
            }
        }

        /// <summary>翻译一段文本：当前为简体中文或未有翻译时原样返回。
        /// 支持 "(...)&X" 形式的快捷键标记：仅翻译 "&" 前的部分。</summary>
        public static string T(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            if (CurrentLanguage == "简体中文") return text;

            // 处理快捷键标记：例如 "文件(&F)" → 翻译"文件"，保留 "(&F)" 原样
            int amp = text.IndexOf('&');
            string body = text;
            string acc = "";
            if (amp >= 0)
            {
                body = text.Substring(0, amp);
                acc = text.Substring(amp);
            }

            if (_langMap.TryGetValue(CurrentLanguage, out var dict)
                && dict.TryGetValue(body, out var alias))
            {
                return alias + acc;
            }
            return text;
        }

        #region 注册

        /// <summary>注册一个容器控件树（窗体/Panel/TabControl），切换语言时自动刷新</summary>
        public static void Register(Control root)
        {
            if (root == null) return;
            _rootControls.Add(root);
            ApplyControlTree(root);
        }

        /// <summary>注册一个 ToolStrip（MenuStrip/StatusStrip/ContextMenuStrip/ToolStrip）</summary>
        public static void Register(ToolStrip strip)
        {
            if (strip == null) return;
            _toolStrips.Add(strip);
            ApplyToolStrip(strip);
        }

        /// <summary>注册一个列头及其原始中文文本</summary>
        public static void Register(ColumnHeader col, string originalText)
        {
            if (col == null || string.IsNullOrEmpty(originalText)) return;
            _columnOriginals[col] = originalText;
            col.Text = T(originalText);
        }

        /// <summary>注册一个刷新回调（切换语言时调用，用于列头以外的自定义刷新逻辑）</summary>
        public static void RegisterRefresh(Action callback)
        {
            if (callback == null) return;
            if (!_refreshCallbacks.Contains(callback))
                _refreshCallbacks.Add(callback);
            callback();
        }

        public static void Unregister(Control root)
        {
            if (root == null) return;
            // 同时移除以子控件身份单独注册的根控件，避免关闭窗体后仍被全局集合引用
            var rootsToRemove = new List<Control>();
            foreach (var r in _rootControls)
                if (r == root || IsChildOf(r, root)) rootsToRemove.Add(r);
            foreach (var r in rootsToRemove) _rootControls.Remove(r);

            // 移除其所有子控件的原文记录
            var toRemove = new List<Control>();
            foreach (var kv in _controlOriginals)
                if (kv.Key == root || IsChildOf(kv.Key, root)) toRemove.Add(kv.Key);
            foreach (var c in toRemove) _controlOriginals.Remove(c);
        }

        public static void Unregister(ColumnHeader col)
        {
            if (col == null) return;
            _columnOriginals.Remove(col);
        }

        public static void Unregister(ToolStrip strip)
        {
            if (strip == null) return;
            _toolStrips.Remove(strip);
            var toRemove = new List<ToolStripItem>();
            foreach (var kv in _itemOriginals)
                if (IsItemOf(kv.Key, strip)) toRemove.Add(kv.Key);
            foreach (var it in toRemove) _itemOriginals.Remove(it);
        }

        #endregion

        #region 应用翻译

        /// <summary>刷新所有已注册的 UI 元素（供切换语言时调用）</summary>
        public static void ApplyAll()
        {
            foreach (var ts in _toolStrips)
            {
                try { ApplyToolStrip(ts); } catch { }
            }
            foreach (var ctl in _rootControls)
            {
                try { ApplyControlTree(ctl); } catch { }
            }
            foreach (var kv in _columnOriginals)
            {
                try { kv.Key.Text = T(kv.Value); } catch { }
            }
            foreach (var cb in _refreshCallbacks)
            {
                try { cb(); } catch { }
            }
        }

        private static void ApplyControlTree(Control ctl)
        {
            if (ctl == null) return;
            ApplySingleControl(ctl);
            foreach (Control child in ctl.Controls)
                ApplyControlTree(child);
        }

        private static void ApplySingleControl(Control ctl)
        {
            // 已登记过原文则使用原文；否则登记当前 Text 作为原文
            if (!_controlOriginals.TryGetValue(ctl, out string original))
            {
                if (string.IsNullOrEmpty(ctl.Text)) return; // 无文本，跳过
                original = StripAccelerator(ctl.Text);
                _controlOriginals[ctl] = original;
            }
            // 恢复原文中的快捷键标记（即去掉可能已有的译文，使用翻译后的新文本）
            string translated = T(original);
            // 保留控件 Text 原有的 & 位置
            ctl.Text = MergeAccelerator(ctl.Text, translated);

            // TabControl 的 TabPage 已在 Controls 中递归处理
        }

        private static void ApplyToolStrip(ToolStrip strip)
        {
            foreach (ToolStripItem item in strip.Items)
                ApplyToolStripItem(item);
        }

        private static void ApplyToolStripItem(ToolStripItem item)
        {
            if (item == null) return;
            // 动态创建的语言子项：不翻译（Text 就是语言名，直接保留）
            if (item.Tag is string tagStr && IsLanguageName(tagStr))
            {
                // 其子项也不用翻译
                return;
            }

            if (!_itemOriginals.TryGetValue(item, out string original))
            {
                if (string.IsNullOrEmpty(item.Text)) { /* 无文本 */ }
                else
                {
                    original = StripAccelerator(item.Text);
                    _itemOriginals[item] = original;
                }
            }
            if (!string.IsNullOrEmpty(original))
            {
                string translated = T(original);
                item.Text = MergeAccelerator(item.Text, translated);
            }

            if (item is ToolStripMenuItem mi)
            {
                foreach (ToolStripItem sub in mi.DropDownItems)
                    ApplyToolStripItem(sub);
            }
        }

        #endregion

        #region 辅助方法

        private static bool IsLanguageName(string s)
        {
            return Languages.Contains(s);
        }

        private static bool IsChildOf(Control c, Control parent)
        {
            var p = c.Parent;
            while (p != null)
            {
                if (p == parent) return true;
                p = p.Parent;
            }
            return false;
        }

        private static bool IsItemOf(ToolStripItem item, ToolStrip strip)
        {
            if (item.Owner == strip) return true;
            if (item.OwnerItem is ToolStripMenuItem mi)
                return IsItemOf(mi, strip);
            return false;
        }

        /// <summary>去掉文本末尾的(&X) / (&F) 快捷键标记，只取可见文本</summary>
        private static string StripAccelerator(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            int idx = text.IndexOf('(');
            if (idx > 0)
            {
                string suffix = text.Substring(idx);
                if (suffix.StartsWith("(&") && suffix.EndsWith(")") && suffix.Length >= 4)
                    return text.Substring(0, idx).Trim();
            }
            // 内嵌 &X 的情况（如 "&File"）：移除所有 &
            return text.Replace("&", "");
        }

        /// <summary>将已翻译文本与原 Text 的快捷键标记合并。
        /// 如果原 Text 含 (&X) 形式，把它追加到译文后。</summary>
        private static string MergeAccelerator(string oldText, string translated)
        {
            if (string.IsNullOrEmpty(oldText)) return translated;
            int idx = oldText.IndexOf('(');
            if (idx > 0)
            {
                string suffix = oldText.Substring(idx);
                if (suffix.StartsWith("(&") && suffix.EndsWith(")") && suffix.Length >= 4)
                    return translated + suffix;
            }
            return translated;
        }

        #endregion
    }
}
