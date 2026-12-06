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
using System.Drawing;
using System.IO;
using System.Security.Cryptography;

namespace ApkInfoViewer.Objects
{
    internal class ApkInfo
    {
        private string _sha512;
        private string _sha256;
        private string _sha1;
        private string _md5;
        private int ispacked = -1;
        private long _size = 0;

        public string FilePath { get; set; }
        public string FileName => Path.GetFileName(FilePath);
        public string FileExtension => Path.GetExtension(FileName);
        public string RenamedPath { get; set; }
        public Dictionary<string, string> Labels { get; set; } = new Dictionary<string, string>();
        public string DefaultLabel { get; set; }
        public string ApplicationName { get; set; }

        public string VersionName { get; set; }
        public string VersionCode { get; set; }
        public string PackageName { get; set; }
        public string BuildTime { get; set; }

        public string MinSdkVersion { get; set; }
        public string TargetSdkVersion { get; set; }

        public string CompileSdkVersion { get; set; }
        public string CompileSdkVersionCodename { get; set; }
        public string PlatformBuildVersionName { get; set; }
        public string PlatformBuildVersionCode { get; set; }

        public string NativeCode { get; set; }

        public string SupportsScreens { get; set; }
        /// <summary>
        /// 屏幕密度，如mdpi hdpi xhdpi
        /// </summary>
        public string Density { get; set; }
        /// <summary>
        /// 支持的屏幕列表，如320 480
        /// </summary>
        public string Densities { get; set; }
        public string GlEsVersion { get; set; }

        public string Locales { get; set; }
        public string SupportsAnyDensity { get; set; } = string.Empty;
        public string LaunchableActivity { get; set; }
        public string LeanbackLaunchableActivity { get; set; }
        public string Banner { get; set; }
        public string IconResource { get; set; }
        public bool IsGame { get; set; }
        public bool SupportsTv { get; set; }
        public string RequiredSplitTypes { get; set; }
        public string SplitTypes { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
        public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, string> Activities { get; set; } = new Dictionary<string, string>();
        public string Signatures { get; set; }
        public List<(string Attr, string Name)> Features { get; set; } = new List<(string, string)>();
        public List<(string Key, string Value)> OtherInfo { get; set; } = new List<(string, string)>();
        public string RawDump { get; set; }
        public Image AppIcon { get; set; }
        public string Sha512 => GetSha512();
        public string Sha256 => GetSha256();
        public string Sha1 => GetSha1();
        public string Md5 => GetMd5();
        public List<string> IconPaths { get; set; } = new List<string>();
        /// <summary>
        /// 真则加固
        /// </summary>
        public bool IsProtected => CheckProtected();
        public long FileSize => GetFilesize();

        public string FileSizeStr => GetFilesizeStr();

        public bool IsSigned()
        {
            if (string.IsNullOrEmpty(Signatures))
                return false;
            else
            {
                // 开头是DOES NOT VERIFY，则说明没有签名
                if (Signatures.TrimStart().ToUpper().StartsWith("DOES NOT VERIFY", StringComparison.OrdinalIgnoreCase))
                    return false;
                else if (CountLinesTrim(Signatures) <= 1)
                    return false;
                else
                    return true;
            }
        }

        private int CountLines(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;

            int count = 0;
            foreach (char c in s)
            {
                if (c == '\n')
                    count++;
            }
            return count + 1;
        }

        /// <summary>
        /// 计算行数，但不算前后空白行
        /// </summary>
        private int CountLinesTrim(string s)
        {
            return CountLines(s.Trim());
        }


        private bool CheckProtected()
        {
            if (ispacked == -1)
            {
                ispacked = ApkPackerChecker.CheckApkHasPackerSo(FilePath) ? 1 : 0;
                if (ispacked == 0 && !string.IsNullOrEmpty(RenamedPath))
                {
                    ispacked = ApkPackerChecker.CheckApkHasPackerSo(RenamedPath) ? 1 : 0;
                }
            }
            return ispacked == 1;
        }

        private long GetFilesize()
        {
            if (_size == 0 && File.Exists(FilePath))
            {
                _size = (new FileInfo(FilePath)).Length;
            }
            return _size;
        }

        public string FormatFileSize(long bytes)
        {
            string[] units = { "B", "KiB", "MiB", "GiB", "TiB" };
            double size = bytes;
            int unitIndex = 0;

            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }

            return $"{size:0.##} {units[unitIndex]}";
        }


        private string GetFilesizeStr()
        {
            return FormatFileSize(FileSize);
        }

        /// <summary>
        /// 计算MD5
        /// </summary>
        /// <returns></returns>
        private string GetMd5()
        {
            if (!string.IsNullOrEmpty(_md5))
                return _md5;
            using var m5 = MD5.Create();
            try
            {
                if (!File.Exists(FilePath))
                    return string.Empty;

                using var stream = File.OpenRead(FilePath);
                byte[] hash = m5.ComputeHash(stream);

                _md5 = BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
                return _md5;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 计算sha1
        /// </summary>
        /// <returns></returns>
        private string GetSha1()
        {
            if (!string.IsNullOrEmpty(_sha1))
                return _sha1;
            using var sha1 = SHA1.Create();
            try
            {
                if (!File.Exists(FilePath))
                    return string.Empty;

                using var stream = File.OpenRead(FilePath);
                byte[] hash = sha1.ComputeHash(stream);

                _sha1 = BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
                return _sha1;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 计算sha256
        /// </summary>
        /// <param name="apkPath"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private string GetSha256()
        {
            // 如果已经计算过，则直接返回缓存值
            if (!string.IsNullOrEmpty(_sha256))
                return _sha256;

            using var sha256 = SHA256.Create();
            try
            {
                if (!File.Exists(FilePath))
                    return string.Empty;

                using var stream = File.OpenRead(FilePath);
                byte[] hash = sha256.ComputeHash(stream);

                _sha256 = BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
                return _sha256;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 计算sha512
        /// </summary>
        /// <param name="apkPath"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private string GetSha512()
        {
            // 如果已经计算过，则直接返回缓存值
            if (!string.IsNullOrEmpty(_sha512))
                return _sha512;

            using var s512 = SHA512.Create();
            try
            {
                if (!File.Exists(FilePath))
                    return string.Empty;

                using var stream = File.OpenRead(FilePath);
                byte[] hash = s512.ComputeHash(stream);

                _sha512 = BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
                return _sha512;
            }
            catch
            {
                return string.Empty;
            }
        }
    } // class
}
