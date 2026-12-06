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

﻿using System.Collections.Generic;
using System.IO.Compression;
using System.IO;

namespace ApkInfoViewer
{
    internal static class ApkPackerChecker
    {
        // 加固so精确匹配（小写）
        private static readonly HashSet<string> ExactSoSet = new HashSet<string>
        {
            "libjiagu.so",
            "liblegudb.so",
            "libexec.so",
            "libexecmain.so",
            "libsecexe.so",
            "libsecmain.so",
            "libsecshell.so",
            "libchaosvmp.so",
            "libddog.so",
            "libfdog.so",
            "libmobisec.so",
            "libtup.so",
            "libnp.so",
            "libwannapi.so",
            "libdexhelper.so",
            "libshell.so",
            "libjiagu_art.so",
            "libprotectclass.so",
            "libapktoolplus_jiagu.so",
            "libshella.so",
            "libshellx.so",
            "libshell-super.2019.so",
            "libtxoprot.so",
            "libtosprotection.so",
            "libedog.so",
            "libsgmain.so",
            "libsgsecuritybody.so",
            "libnesec.so",
            "libsecsdk.so",
            "libnethtprotect.so",
            "libbaiduprotect.so",
            "libegis.so",
            "libnsaferonly.so",
            "libnqshield.so",
            "libvensec.so",
            "libvenustech.so",
            "libvirbox_a32.so",
            "libvirbox_a64.so",
            "libvirbox_x86.so",
            "libvirbox_x64.so",
            "libcmvmp.so",
            "libmogosec_dex.so",
            "libmogosec_sodecrypt.so",
            "libmogosecurity.so",
            "libkiroro.so",
            "libkiwicrash.so",
            "libkiwi_dumper.so",
            "libkwprotectsdk.so",
            "libkadp.so",
            "libcovault.so",
            "libcovault-appsec.so",
            "libdexguard.so",
            "libdexprotector.so",
            "libdpboot.so"
        };

        // so前缀模糊匹配
        private static readonly List<string> PrefixSoList = new List<string>
        {
            "libshella-",
            "libshellx-"
        };

        // 加固特征文件（jar/dat/bin/无后缀）
        private static readonly HashSet<string> ExactFileSet = new HashSet<string>
        {
            "libwbsafeedit",
            "baiduprotect1.jar",
            "baiduprotect.jar",
            "ijiami.dat",
            "ijiami.enc",
            "jiagu.dat",
            "jiagu.bin",
            "libjiagu.cfg",
            "legu.dat",
            "legu.key",
            "mix.dex",
            "txshell.dat",
            "chaos.cfg",
            "chaos.key",
            "naga.dat",
            "sgmain.dat",
            "sgsecuritybody.dat",
            "egis.dat",
            "egis.key",
            "nesec.dat",
            "nesec.key",
            "covault.dat",
            "covault.config",
            "dpconfig.dat",
            "dexp.key",
            "virbox.lic",
            "virbox.cfg",
            "shell.dat",
            "shell.cfg",
            "stub.dex",
            "protect.bin"
        };

        // 风控SDK（仅标记，不算加固）
        private static readonly HashSet<string> RiskSdkFileSet = new HashSet<string>
        {
            "alipaysecsdk.jar",
            "tencentsec.jar",
            "tongdun.jar",
            "libsec_sdk.dat",
            "bugly.jar"
        };

        /// <summary>
        /// 综合检测：加固so / 加固特征文件 / 风控SDK
        /// </summary>
        /// <param name="apkPath">APK路径</param>
        /// <param name="hitFeature">匹配到的文件名</param>
        /// <param name="hitType">类型：Packer / RiskSdk</param>
        /// <returns>true = 是加固包；false = 未检测到加固（可能只是风控SDK）</returns>
        public static bool CheckApkPackFeature(string apkPath, out string hitFeature, out string hitType)
        {
            hitFeature = null;
            hitType = null;
            if (!File.Exists(apkPath))
                return false;

            using (var zip = ZipFile.OpenRead(apkPath))
            {
                foreach (var entry in zip.Entries)
                {
                    string entryName = entry.FullName.ToLowerInvariant();
                    string fileName = Path.GetFileName(entryName);

                    // 1. 加固so精确匹配
                    if (entryName.StartsWith("lib/") && entryName.EndsWith(".so"))
                    {
                        if (ExactSoSet.Contains(fileName))
                        {
                            hitFeature = fileName;
                            hitType = "Packer";
                            return true;
                        }
                        // so前缀模糊
                        foreach (var pre in PrefixSoList)
                        {
                            if (fileName.StartsWith(pre))
                            {
                                hitFeature = fileName;
                                hitType = "Packer";
                                return true;
                            }
                        }
                    }

                    // 2. 加固特征文件
                    if (ExactFileSet.Contains(fileName))
                    {
                        hitFeature = fileName;
                        hitType = "Packer";
                        return true;
                    }

                    // 3. 风控SDK标记（不返回true）
                    if (RiskSdkFileSet.Contains(fileName))
                    {
                        hitFeature = fileName;
                        hitType = "RiskSdk";
                        // 不return true，只是记录
                    }
                }
            }

            // 循环结束：仅匹配到风控SDK时同样不算加固包
            return false;
        }

        /// <summary>
        /// 综合检测：加固so / 加固特征文件 / 风控SDK，只返回是否是加固包，不返回匹配到的文件和类型
        /// </summary>
        public static bool CheckApkHasPackerSo(string apkPath)
        {
            return CheckApkPackFeature(apkPath, out _, out _);
        }
    }
}