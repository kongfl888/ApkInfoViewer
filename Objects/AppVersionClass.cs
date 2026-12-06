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
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace ApkInfoViewer.Objects
{
    class AppVersionClass
    {
        private readonly string checkLink1 = "https://cdn.jsdelivr.net/gh/kongfl888/ApkInfoViewer/Properties/AssemblyInfo.cs";
        private readonly string checkLink2 = "https://raw.githubusercontent.com/kongfl888/ApkInfoViewer/main/Properties/AssemblyInfo.cs";
        private string new_version = "0.0.0.0";
        private readonly string cur_version;

        public string Download_url
        {
            get => "https://github.com/kongfl888/ApkInfoViewer/releases";
        }

        /// <summary>
        /// 得到新版本号，异常等返回0.0.0.0
        /// </summary>
        public string New_version { get => GetOrRefresh(); }

        /// <summary>
        /// 输入的当前版本号
        /// </summary>
        public string Cur_version { get => cur_version; }

        public AppVersionClass(string currentVer)
        {
            cur_version = currentVer;
        }

        /// <summary>
        /// 判断字符串是否是版本号，是则为真
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public bool IsVersion(string str)
        {
            bool _isversion = false;

            //版本号正则表达式
            string verRegex = @"^\d+(\.\d+){0,4}$";

            if (!string.IsNullOrEmpty(str))
            {
                if (Regex.IsMatch(str.Trim(), verRegex))
                {
                    _isversion = true;
                }
            }

            return _isversion;

        }

        private string GetVersionFromAssemblyInfo(string assemblyInfoContent)
        {
            // 使用正则表达式提取版本号
            var match = Regex.Match(assemblyInfoContent, @"\[assembly:\s*AssemblyVersion\(""(?<version>[\d\.]+)""\)\]");
            if (match.Success)
            {
                return match.Groups["version"].Value;
            }
            return null;
        }

        /// <summary>
        /// 得到新版本号（异常等返回0.0.0.0），和更新日志
        /// </summary>
        /// <returns></returns>
        private void NewVersion()
        {
            string ver_new = "0.0.0.0";
            try
            {
                NetDownString netopt = new NetDownString();

                //Ping两次，第一次成功则不执行第二次
                if (netopt.PingNet("raw.githubusercontent.com") || netopt.PingNet("cdn.jsdelivr.net"))
                {
                    //checkLink1
                    string _newvertmp = GetVersionFromAssemblyInfo(netopt.GetPageHtmlString(checkLink1, 2).ToString());
                    if (string.IsNullOrEmpty(_newvertmp))
                    {
                        //失败了再获取一次
                        _newvertmp = GetVersionFromAssemblyInfo(netopt.GetPageHtmlString(checkLink1, 2).ToString());
                    }

                    bool isVer = IsVersion(_newvertmp);
                    if (!isVer)
                    {
                        //checkLink2
                        _newvertmp = GetVersionFromAssemblyInfo(netopt.GetPageHtmlString(checkLink2, 2).ToString());
                        if (string.IsNullOrEmpty(_newvertmp))
                        {
                            //失败了再获取一次
                            _newvertmp = GetVersionFromAssemblyInfo(netopt.GetPageHtmlString(checkLink2, 2).ToString());
                        }
                    }
                    ver_new = _newvertmp;
                } // if ping

                if (!IsVersion(ver_new))
                {
                    ver_new = "0.0.0.0";
                }
            }
            catch (Exception ex)
            {
                ver_new = "0.0.0.0";
                Debug.Write(ex.ToString() + Environment.NewLine);
            }
            new_version = ver_new;
        }

        /// <summary>
        /// 刷新新版本号
        /// </summary>
        private string GetOrRefresh()
        {
            if (string.IsNullOrEmpty(new_version) || new_version == "0.0.0.0")
            {
                NewVersion();
            }
            return new_version;
        }

        /// <summary>
        /// 强制刷选新版本号
        /// </summary>
        /// <returns></returns>
        public string ForceRefresh()
        {
            NewVersion();
            return new_version;
        }

        public bool IsNewVersionAvailable()
        {
            Version currentVersion = new Version(cur_version);
            Version latestVersion = new Version(New_version);
            return latestVersion > currentVersion;
        }
    }
}
    
