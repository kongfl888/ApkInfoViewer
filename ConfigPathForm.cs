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
using System.IO;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class ConfigPathForm : Form
    {
        private readonly EventHandler _languageChangedHandler;

        public ConfigPathForm()
        {
            InitializeComponent();
            I18N.Register(this);
            _languageChangedHandler = (s, e) => RefreshFilters();
            I18N.LanguageChanged += _languageChangedHandler;
            RefreshFilters();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            I18N.LanguageChanged -= _languageChangedHandler;
            I18N.Unregister(this);
            base.OnFormClosed(e);
        }

        private void RefreshFilters()
        {
            // 文件筛选器随语言切换
        }

        private void ConfigPathForm_Load(object sender, EventArgs e)
        {
            txtAaptPath.Text = ConfigHelper.AaptPath;
            txtJdkPath.Text = ConfigHelper.JdkPath;
            txtApksignerPath.Text = ConfigHelper.ApksignerPath;
            cbRenameTemp.Checked = ConfigHelper.RenameTemp;
        }

        private void BtnBrowseAapt_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "aapt2.exe|aapt2.exe|" + I18N.T("所有文件") + "|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtAaptPath.Text = Path.GetDirectoryName(ofd.FileName);
            }
        }

        private void BtnBrowseJdk_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "jarsigner.exe|jarsigner.exe|" + I18N.T("所有文件") + "|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtJdkPath.Text = Path.GetDirectoryName(ofd.FileName);
            }
        }

        private void BtnBrowseApksigner_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "apksigner|apksigner.bat;apksigner.exe|" + I18N.T("所有文件") + "|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtApksignerPath.Text = Path.GetDirectoryName(ofd.FileName);
            }
        }

        private void BtnAutoDetect_Click(object sender, EventArgs e)
        {
            string aapt = FindTool("aapt2.exe");
            if (!string.IsNullOrEmpty(aapt)) txtAaptPath.Text = aapt;

            string jdk = FindTool("jarsigner.exe");
            if (!string.IsNullOrEmpty(jdk)) txtJdkPath.Text = jdk;

            string apksigner = FindTool("apksigner.bat");
            if (!string.IsNullOrEmpty(apksigner)) txtApksignerPath.Text = apksigner;

            MessageBox.Show(I18N.T("自动检测完成，请确认路径是否正确。"));
        }

        private string FindTool(string toolName)
        {
            string localTools = Path.Combine(Application.StartupPath, "tools", toolName);
            if (File.Exists(localTools))
                return Path.Combine(Application.StartupPath, "tools");

            string javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
            if (!string.IsNullOrEmpty(javaHome))
            {
                string jdkBin = Path.Combine(javaHome, "bin", toolName);
                if (File.Exists(jdkBin))
                    return Path.Combine(javaHome, "bin");
            }

            string androidHome = Environment.GetEnvironmentVariable("ANDROID_HOME");
            if (string.IsNullOrEmpty(androidHome))
                androidHome = Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT");
            if (!string.IsNullOrEmpty(androidHome))
            {
                string buildTools = Path.Combine(androidHome, "build-tools");
                if (Directory.Exists(buildTools))
                {
                    var versions = Directory.GetDirectories(buildTools);
                    Array.Sort(versions);
                    Array.Reverse(versions);
                    foreach (var v in versions)
                    {
                        string toolPath = Path.Combine(v, toolName);
                        if (File.Exists(toolPath))
                            return v;
                    }
                }
            }

            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                foreach (var p in pathEnv.Split(';'))
                {
                    try
                    {
                        string full = Path.Combine(p, toolName);
                        if (File.Exists(full))
                            return p;
                    }
                    catch { }
                }
            }
            return "";
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtAaptPath.Text) && !File.Exists(Path.Combine(txtAaptPath.Text, "aapt2.exe")))
            {
                MessageBox.Show(I18N.T("指定的 aapt 路径中找不到 aapt2.exe"));
                return;
            }

            if (!string.IsNullOrEmpty(txtJdkPath.Text) && !File.Exists(Path.Combine(txtJdkPath.Text, "java.exe")))
            {
                MessageBox.Show(I18N.T("指定的 JDK 路径中找不到 java"));
                return;
            }

            if (!string.IsNullOrEmpty(txtApksignerPath.Text))
            {
                bool ok = File.Exists(Path.Combine(txtApksignerPath.Text, "apksigner.bat"))
                       || File.Exists(Path.Combine(txtApksignerPath.Text, "apksigner.exe"))
                       || File.Exists(txtApksignerPath.Text);
                if (!ok)
                {
                    MessageBox.Show(I18N.T("指定的 apksigner 路径中找不到 apksigner.bat 或 apksigner.exe"));
                    return;
                }
            }

            ConfigHelper.AaptPath = txtAaptPath.Text;
            ConfigHelper.JdkPath = txtJdkPath.Text;
            ConfigHelper.ApksignerPath = txtApksignerPath.Text;
            ConfigHelper.RenameTemp = cbRenameTemp.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
