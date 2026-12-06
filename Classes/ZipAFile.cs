using System;
using System.IO;
using System.IO.Compression;

namespace ApkInfoViewer
{
    internal class ZipAFile
    {
        /// <summary>
        /// 导出指定包内路径文件的并将此文件打包为一个新的zip到临时目录下。
        /// </summary>
        /// <param name="zipPath"></param>
        /// <param name="filepath"></param>
        /// <returns></returns>
        /// <exception cref="FileNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static string ExtractFileToTempZip(string zipPath, string filepath, string newEntryName)
        {
            if (string.IsNullOrEmpty(filepath))
                throw new InvalidOperationException(I18N.T("无"));
            if (!File.Exists(zipPath))
                throw new FileNotFoundException(I18N.T("未找到") + " " + zipPath);
            Random rnd = new Random();
            string tempFolder = Path.GetTempPath();
            string outZipName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + rnd.Next(100, 999) + ".new.zip";
            string outZipFullPath = Path.Combine(tempFolder, outZipName);

            // 如果旧文件存在先删掉
            if (File.Exists(outZipFullPath))
            {
                File.Delete(outZipFullPath);
            }

            string targetEntryName = filepath;

            using (var aabFs = File.OpenRead(zipPath))
            using (var aabArchive = new ZipArchive(aabFs, ZipArchiveMode.Read))
            {
                ZipArchiveEntry existsEntry = null;
                foreach (var entry in aabArchive.Entries)
                {
                    // 统一转 / 比较，兼容 aab 内部路径写法
                    var entryName = entry.FullName.Replace("\\", "/");
                    if (string.Equals(entryName, targetEntryName, StringComparison.OrdinalIgnoreCase))
                    {
                        existsEntry = entry;
                        break;
                    }
                }

                if (existsEntry == null)
                {
                    throw new InvalidOperationException(I18N.T("未找到") + targetEntryName);
                }

                // 新建输出压缩包，里面只放它一个
                using var outFs = File.Create(outZipFullPath);
                using var outArchive = new ZipArchive(outFs, ZipArchiveMode.Create);
                var newEntry = outArchive.CreateEntry(newEntryName, CompressionLevel.Optimal);
                using var entryStream = existsEntry.Open();
                using var newEntryStream = newEntry.Open();
                entryStream.CopyTo(newEntryStream);
            }

            return outZipFullPath;
        }

        /// <summary>
        /// 在zip压缩包内查找一个文件名包含指定字符串的apk，解压到系统临时目录，返回解压后的apk完整路径
        /// </summary>
        /// <param name="zipFilePath">压缩包完整路径</param>
        /// <param name="searchKeyword">要匹配的字符串（文件名包含该串）</param>
        /// <returns>找到并解压后的apk路径；未找到返回null</returns>
        public static string ExtractApkContainKeyword(string zipFilePath, string searchKeyword)
        {
            if (!File.Exists(zipFilePath))
                throw new FileNotFoundException(I18N.T("未找到"), zipFilePath);

            // 创建临时目录
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            using (ZipArchive archive = ZipFile.OpenRead(zipFilePath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    // 跳过目录，匹配apk后缀 + 文件名包含关键词
                    if (entry.FullName.EndsWith(".apk", StringComparison.OrdinalIgnoreCase)
                        && entry.Name.IndexOf(searchKeyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string destPath = Path.Combine(tempDir, entry.Name);
                        // 防路径穿越校验
                        string fullDest = Path.GetFullPath(destPath);
                        if (!fullDest.StartsWith(Path.GetFullPath(tempDir), StringComparison.Ordinal))
                            continue;

                        entry.ExtractToFile(fullDest, overwrite: true);
                        return fullDest;
                    }
                }
            }
            // 没有找到匹配apk，清理空临时文件夹
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);

            return null;
        }

        /// <summary>
        /// 无视异常删除zip
        /// </summary>
        public static bool ZipfileDelete(string zippath)
        {
            try
            {
                File.Delete(zippath);
                return true;
            }
            catch
            {
                return false;
            }
        }

    } // class
}
