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
using System.Text.RegularExpressions;

namespace ApkInfoViewer.Objects
{
    internal class ResourceFileMap
    {
        // 主表：唯一 resource key → 文件路径集合
        private readonly Dictionary<string, HashSet<string>> _resourceToFiles
            = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        // 辅助索引：rid → resource key（一个 rid 只会对应一条）
        private readonly Dictionary<string, string> _ridToKey
            = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // 反向索引：文件路径 → 归属 resource key
        private readonly Dictionary<string, string> _fileToResourceKey
            = new Dictionary<string, string>(StringComparer.Ordinal);

        private static readonly Regex ResourceHeaderRegex = new Regex(
            @"resource\s+(0x[0-9a-fA-F]+)\s+([^\r\n]+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex FileEntryRegex = new Regex(
            @"\(\w+(?:-\w+)*\)\s+\(file\)\s+(res/[^\s]+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// 从 aapt2 dump resources 输出构建映射。
        /// 输入 null / 空文本 返回空映射；内部捕获畸形行，不抛出异常。
        /// </summary>
        /// <param name="dumpText">aapt2 dump resources 的原始输出</param>
        /// <returns>解析结果（可能为空）</returns>
        public static ResourceFileMap Parse(string dumpText)
        {
            var map = new ResourceFileMap();

            if (string.IsNullOrEmpty(dumpText))
                return map;

            string currentKey = null;
            var lines = dumpText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var rawLine in lines)
            {
                // 防御：跳过完全空白行
                if (string.IsNullOrWhiteSpace(rawLine))
                {
                    continue;
                }

                string line = rawLine.TrimStart();
                var header = ResourceHeaderRegex.Match(line);

                if (header.Success)
                {
                    // 保护：分组存在且非空才取用
                    var ridGrp = header.Groups[1];
                    var restGrp = header.Groups[2];
                    string currentRid;
                    if (!ridGrp.Success || !restGrp.Success)
                    {
                        currentKey = null;
                        currentRid = null;
                        continue;
                    }

                    currentRid = ridGrp.Value.Trim();
                    string rest = restGrp.Value.Trim();

                    if (string.IsNullOrEmpty(currentRid) || string.IsNullOrEmpty(rest))
                    {
                        currentKey = null;
                        currentRid = null;
                        continue;
                    }

                    currentKey = $"resource {currentRid} {rest}";

                    if (!map._resourceToFiles.ContainsKey(currentKey))
                    {
                        map._resourceToFiles[currentKey] = new HashSet<string>(StringComparer.Ordinal);
                    }

                    // 如果同一个 rid 重复出现，保留第一条，不再覆盖
                    if (!map._ridToKey.ContainsKey(currentRid))
                    {
                        map._ridToKey[currentRid] = currentKey;
                    }

                    continue;
                }

                if (string.IsNullOrEmpty(currentKey))
                {
                    continue;
                }

                var fileMatch = FileEntryRegex.Match(line);
                if (fileMatch.Success)
                {
                    // 整条匹配的分组 0 是整个匹配文本，分组 1 是文件路径
                    var pathGrp = fileMatch.Groups[1];
                    if (!pathGrp.Success)
                        continue;

                    string filePathStr = pathGrp.Value.Trim();
                    if (string.IsNullOrWhiteSpace(filePathStr))
                        continue;

                    map._resourceToFiles[currentKey].Add(filePathStr);

                    // 如果同一个文件被多条匹配，保留最先出现的归属
                    if (!map._fileToResourceKey.ContainsKey(filePathStr))
                    {
                        map._fileToResourceKey[filePathStr] = currentKey;
                    }
                }
            }

            return map;
        }

        /// <summary>
        /// 获取某个 resource key 对应的全部文件路径
        /// </summary>
        public bool TryGetFiles(string resourceKey, out HashSet<string> files)
        {
            files = null;
            if (string.IsNullOrWhiteSpace(resourceKey))
                return false;

            return _resourceToFiles.TryGetValue(resourceKey, out files);
        }

        /// <summary>
        /// 通过资源 ID（0x7f020000）拿到它的唯一 resource key
        /// </summary>
        public bool TryGetResourceKeyByRid(string rid, out string resourceKey)
        {
            resourceKey = null;
            if (string.IsNullOrWhiteSpace(rid))
                return false;

            return _ridToKey.TryGetValue(rid, out resourceKey);
        }

        /// <summary>
        /// 通过 apk 内文件路径（res/2r.xml）反向查到归属 resource key
        /// </summary>
        public bool TryGetOwnerResourceKey(string filePath, out string resourceKey)
        {
            resourceKey = null;
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            return _fileToResourceKey.TryGetValue(filePath, out resourceKey);
        }

        /// <summary>
        /// 通过 apk 内文件路径反向查到归属资源 ID
        /// </summary>
        public bool TryGetOwnerResourceId(string filePath, out string rid)
        {
            rid = null;
            if (!TryGetOwnerResourceKey(filePath, out var key))
                return false;

            var match = ResourceHeaderRegex.Match(key);
            if (!match.Success)
                return false;

            var g = match.Groups[1];
            if (!g.Success || string.IsNullOrWhiteSpace(g.Value))
                return false;

            rid = g.Value;
            return true;
        }

        /// <summary>
        /// 通过资源 ID，拿到该资源所有关联文件
        /// </summary>
        public bool TryGetFilesByRid(string rid, out HashSet<string> files)
        {
            files = null;
            if (!TryGetResourceKeyByRid(rid, out var key))
                return false;

            return TryGetFiles(key, out files);
        }

        /// <summary>
        /// 通过文件路径，拿到它归属资源下全部变体文件
        /// </summary>
        public bool TryGetAllVariantsOfFile(string filePath, out HashSet<string> allVariants)
        {
            allVariants = null;
            if (!TryGetOwnerResourceKey(filePath, out var key))
                return false;

            return TryGetFiles(key, out allVariants);
        }

        public IEnumerable<string> AllResourceKeys => _resourceToFiles.Keys;
        public IEnumerable<string> AllFilePathStrings => _fileToResourceKey.Keys;

        /// <summary>
        /// 辅助：判断当前映射里面是否完全为空
        /// </summary>
        public bool IsEmpty => _resourceToFiles.Count == 0;

        /// <summary>
        /// 辅助：清空（可选，如果你需要复用实例）
        /// </summary>
        public void Clear()
        {
            _resourceToFiles.Clear();
            _ridToKey.Clear();
            _fileToResourceKey.Clear();
        }
    }
}
