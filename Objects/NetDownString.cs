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
using System.Net;
using System.Text;

namespace ApkInfoViewer.Objects
{
    class NetDownString
    {
        /// <summary>
        /// 是否能 Ping 通指定的主机,true 通，false 不通
        /// </summary>
        /// <param name="ip">ip 地址或主机名或域名</param>
        /// <returns>true 通，false 不通</returns>
        public bool PingNet(string ip)
        {
            try
            {
                System.Net.NetworkInformation.Ping p = new System.Net.NetworkInformation.Ping();
                System.Net.NetworkInformation.PingOptions options = new System.Net.NetworkInformation.PingOptions()
                {
                    DontFragment = true
                };
                string data = "Test Data!";
                byte[] buffer = Encoding.ASCII.GetBytes(data);
                int timeout = 2500; // Timeout 时间，单位：毫秒
                System.Net.NetworkInformation.PingReply reply = p.Send(ip, timeout, buffer, options);
                if (reply.Status == System.Net.NetworkInformation.IPStatus.Success)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString() + Environment.NewLine);
                return false;
            }
        }


        /// <summary>
        /// 获取网页源代码
        /// </summary>
        /// <returns></returns>
        private string DownStr(string url)
        {
            string pageHtml = string.Empty;

            try
            {
                Uri uri = new Uri(url);

                var MyWebClient = (HttpWebRequest)WebRequest.Create(url);

                MyWebClient.Credentials = CredentialCache.DefaultCredentials; //获取或设置用于向Internet资源的请求进行身份验证的网络凭据
                MyWebClient.Timeout = 10000; //设置请求超时为10秒
                MyWebClient.Method = "GET"; //设置请求方法为GET
                MyWebClient.ReadWriteTimeout = 10000; //设置读取或写入超时为10秒

                //避免WebClient 403 Forbidden
                //MyWebClient.Headers.Add("User-Agent", @"Mozilla/5.0 (compatible; MSIE 9.0; Windows Phone OS 7.5; Trident/5.0; IEMobile/9.0)");
                //MyWebClient.Headers.Add("Host", uri.Host);
                //MyWebClient.Headers.Add("Accept-Language", @"zh - CN,zh; q = 0.8,en - US; q = 0.5,en; q = 0.3");

                using var response = (HttpWebResponse)MyWebClient.GetResponse();
                pageHtml = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8).ReadToEnd();

            }
            catch (Exception ex)
            {
                pageHtml = string.Empty;
                Debug.Write(ex.ToString() + Environment.NewLine + url + Environment.NewLine);
            }

            return pageHtml;
        }

        /// <summary>
        /// 返回网址对应的网页源代码，可设定失败后最多尝试次数
        /// </summary>
        /// <param name="url"></param>
        /// <param name="retrytimes"></param>
        /// <returns></returns>
        public string GetPageHtmlString(string url,int retrytimes)
        {
            string pagehtml = string.Empty;

            Uri uri = new Uri(url);
            int _retrytime = retrytimes >= 0 ? retrytimes + 1 : 1;

            for (int i = 0; i < _retrytime; i++)
            {
                //Ping
                if (PingNet(uri.DnsSafeHost) || PingNet(uri.Host))
                {
                    pagehtml = DownStr(url);

                    if (string.IsNullOrEmpty(pagehtml) || string.IsNullOrWhiteSpace(pagehtml))
                    {
                        continue;
                    }
                    else
                    {
                        //成功
                        break;
                    }
                }
            }

            return pagehtml;
        }

    }
}
