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
using System.Reflection;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class AboutForm : Form
    {
        private readonly EventHandler _languageChangedHandler;

        public AboutForm()
        {
            InitializeComponent();
            I18N.Register(this);
            _languageChangedHandler = (s, e) => RefreshAboutText();
            I18N.LanguageChanged += _languageChangedHandler;
            RefreshAboutText();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            I18N.LanguageChanged -= _languageChangedHandler;
            I18N.Unregister(this);
            base.OnFormClosed(e);
        }

        private void RefreshAboutText()
        {
            var ver = Assembly.GetExecutingAssembly().GetName().Version;
            lblVersion.Text = string.Format(I18N.T("版本 {0}"), ver != null ? $"{ver.Major}.{ver.Minor}" : "1.0");
            lblDesc.Text= I18N.T(@"基于 aapt2 的APK信息查看工具\r\n支持查看应用信息、权限、签名、功能依赖\r\n支持APK批量签名和重命名");
            lblDesc.Text = lblDesc.Text.Replace(@"\r\n", Environment.NewLine);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Label1_Click(object sender, EventArgs e)
        {
            // 拷贝到剪贴板
            Clipboard.SetText("https://github.com/kongfl888/ApkInfoViewer");
            MessageBox.Show(I18N.T("已复制到剪贴板"), I18N.T("提示"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
