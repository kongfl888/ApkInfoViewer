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
using System.IO;
using System.Text.RegularExpressions;

namespace ApkInfoViewer
{
    internal static class AndroidVersionParser
    {

        private readonly static string txtPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources//apiver.txt");

        private static Dictionary<string, string> _cachedVersions;
        private static string _cachedPath;
        private static DateTime _cachedWriteTime;

        /// <summary>
        /// 从TXT文件中读取Android SDK与系统版本的对应关系
        /// </summary>
        /// <param name="filePath">txt文件路径</param>
        /// <returns>字典，Key为API版本(如"36"或"36.1")，Value为系统名称(如"Android 16 Baklava")</returns>
        private static Dictionary<string, string> ParseAndroidVersions(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return new Dictionary<string, string>();

            DateTime writeTime = File.GetLastWriteTimeUtc(filePath);
            if (_cachedVersions != null &&
                string.Equals(_cachedPath, filePath, StringComparison.OrdinalIgnoreCase) &&
                _cachedWriteTime == writeTime)
            {
                return _cachedVersions;
            }

            var versionDict = new Dictionary<string, string>();

            // 正则表达式：
            // ^\s*API\s+([\d\.]+)  : 匹配行首的 "API"  followed by 空格，捕获数字和小数点 (Group 1)
            // \s*,\s*               : 匹配中间的逗号及可能的空白
            // (.+?)                 : 匹配剩余内容作为版本名 (Group 2)
            // (\s*#.*|$)            : 匹配行内注释 (#开头到行尾) 或 行尾 ($)，用于排除注释
            var regex = new Regex(@"^\s*API\s+([\d\.]+)\s*,\s*(.+?)(\s*#.*|$)", RegexOptions.Compiled);

            using var reader = new StreamReader(filePath);

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                // 排除空行
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // 排除以 # 开头的整行注释
                if (line.TrimStart().StartsWith("#"))
                    continue;

                // 尝试匹配正则
                var match = regex.Match(line);
                if (match.Success)
                {
                    string apiLevel = match.Groups[1].Value;      // 例如: "36" 或 "36.1"
                    string versionName = match.Groups[2].Value.Trim(); // 例如: "Android 16 Baklava"

                    // 只有当 Key 不存在时才添加，防止重复键异常（如果文件中有重复定义）
                    if (!versionDict.ContainsKey(apiLevel))
                    {
                        versionDict.Add(apiLevel, versionName);
                    }
                }
            }
            _cachedVersions = versionDict;
            _cachedPath = filePath;
            _cachedWriteTime = writeTime;
            return versionDict;
        }

        /// <summary>
        /// 读入数字返回 (Android xxx) 字符串
        /// </summary>
        public static string GetAndroidVerQuate(string apiver)
        {
            string re = GetAndroidVer(apiver);
            if(!string.IsNullOrEmpty(re))
            {
                re = $"({re})";
            }
            return re;
        }

        /// <summary>
        /// 读入数字返回 Android xxx 字符串
        /// </summary>
        public static string GetAndroidVer(string apiver)
        {
            if (string.IsNullOrEmpty(apiver))
                return string.Empty;
            ParseAndroidVersions(txtPath).TryGetValue(apiver, out string av);
            // 如果找不到，则判断 apiver 是否带有小数，移除小数部位再查找一次
            if ( string.IsNullOrEmpty(av) && apiver.Contains("."))
            {
                string _api = apiver.Substring(0, apiver.IndexOf("."));
                ParseAndroidVersions(txtPath).TryGetValue(_api, out av);
            }
            if (!string.IsNullOrEmpty(av))
                av = av.Trim();
            return av;
        }
    } // class
}