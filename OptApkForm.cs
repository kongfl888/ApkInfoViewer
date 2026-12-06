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
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class OptApkForm : Form
    {
        private volatile bool _isClosing;
        private readonly EventHandler _languageChangedHandler;

        public OptApkForm()
        {
            InitializeComponent();
            I18N.Register(this);
            I18N.Register(listViewApks);
            I18N.Register(columnHeaderStatus, "状态");
            I18N.Register(columnHeaderFileName, "文件名");
            I18N.Register(columnHeaderPath, "路径");
            I18N.Register(columnHeaderExt, "扩展名");
            _languageChangedHandler = (s, e) => RefreshFilters();
            I18N.LanguageChanged += _languageChangedHandler;
            RefreshFilters();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            I18N.LanguageChanged -= _languageChangedHandler;
            I18N.Unregister(this);
            I18N.Unregister(columnHeaderStatus);
            I18N.Unregister(columnHeaderFileName);
            I18N.Unregister(columnHeaderPath);
            I18N.Unregister(columnHeaderExt);
            base.OnFormClosed(e);
        }

        private void RefreshFilters()
        {
            openFileDialogConfig.Filter = I18N.T("配置文件（*.cfg;*.config）") + "|*.cfg;*.config|" + I18N.T("所有文件") + "|*.*";
            openFileDialogApk.Filter = I18N.T("APK文件") + "|*.apk|" + I18N.T("所有文件") + "|*.*";
            toolStripMenuItem_clear.Text = I18N.T("清空");
            toolTip_sign.SetToolTip(txtOptConfig, I18N.T("右键可清空"));
            textBox1.Text = string.Format(I18N.T("推荐搭配自定义配置文件，{0}来确定哪些资源不折叠（no_collapse） {0}哪些资源不混淆（no_obfuscate） {0}哪些资源不缩短（no_path_shorten）"),
                Environment.NewLine);
        }

        private void OptApkForm_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(AaptHelper.Aapt2FullVersion))
            {
                AaptHelper.GetAapt2Version();
            }
            lblAapt2ver.Text = "aapt " + (AaptHelper.Aapt2FullVersion ?? "");
            Version aaptver = new Version(AaptHelper.Aapt2MainVersion);
            Version ver220 = new Version("2.20");
            if (aaptver < ver220)
            {
                cbCompact.Checked = false;
                cbCompact.Enabled = false;
                cbOthroughput.Checked = false;
                cbOthroughput.Enabled = false;
            }
        }

        private void BtnBrowseKeystore_Click(object sender, EventArgs e)
        {
            if (openFileDialogConfig.ShowDialog() == DialogResult.OK)
            {
                txtOptConfig.Text = openFileDialogConfig.FileName;
            }
        }

        private void BtnAddApk_Click(object sender, EventArgs e)
        {
            if (openFileDialogApk.ShowDialog() == DialogResult.OK)
            {
                AddApks(openFileDialogApk.FileNames);
            }
        }

        private void ListViewApks_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void ListViewApks_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var apks = new List<string>();
            foreach (var f in files)
            {
                if (f.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
                    apks.Add(f);
            }
            AddApks(apks.ToArray());
        }

        private void AddApks(string[] files)
        {
            foreach (var f in files)
            {
                var lvi = new ListViewItem("□");
                lvi.SubItems.Add(Path.GetFileName(f));
                lvi.SubItems.Add(Path.GetDirectoryName(f));
                lvi.SubItems.Add(Path.GetExtension(f));
                lvi.Tag = f;
                lvi.Checked = true;
                listViewApks.Items.Add(lvi);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            listViewApks.Items.Clear();
            statusInfo.Text = "";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (AaptHelper.ProcessId > 0)
                {
                    Process.GetProcessById(AaptHelper.ProcessId).Kill();
                }
            }
            catch { }
            Close();
        }

        private async void BtnStartSign_Click(object sender, EventArgs e)
        {
            string config = txtOptConfig.Text.Trim();
            if (cbConfigPath.Checked && (string.IsNullOrEmpty(config) || !File.Exists(config)))
            {
                MessageBox.Show(I18N.T("找不到配置文件"), I18N.T("错误"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(I18N.T("一旦使用 aapt2 优化 APK，所有的签名都会被移除，如果 APK 已加固则文件会损坏，确定继续？"), I18N.T("使用 aapt2 批量优化"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int _v12346578 = 0;

            _v12346578 |= cbConfigPath.Checked ? 1 : 0;
            _v12346578 |= cbCompact.Checked ? 2 : 0;
            _v12346578 |= cbShortenPaths.Checked ? 4 : 0;
            _v12346578 |= cbCollapseName.Checked ? 8 : 0;
            _v12346578 |= cbSaveMap.Checked ? 16 : 0;
            _v12346578 |= cbDeduplicate.Checked ? 32 : 0;
            _v12346578 |= cbOthroughput.Checked ? 64 : 0;
            _v12346578 |= cbSparseEncode.Checked ? 128 : 0;

            var toOpt = new List<ListViewItem>();
            foreach (ListViewItem item in listViewApks.Items)
            {
                if (item.Checked)
                {
                    item.SubItems[0].Text = "...";
                    toOpt.Add(item);
                }
            }

            btnStartOpt.Enabled = false;
            int success = 0, fail = 0;

            await Task.Run(() =>
            {
                foreach (var item in toOpt)
                {
                    if (_isClosing) break;

                    string apk = item.Tag as string;
                    try
                    {
                        TryUpdateUi(() => item.SubItems[0].Text = "...");
                        bool ok = AaptHelper.AaptBatchOptimize(apk, _v12346578, config);
                        TryUpdateUi(() => item.SubItems[0].Text = ok ? "√" : "×");
                        if (ok) success++; else fail++;
                    }
                    catch
                    {
                        TryUpdateUi(() => item.SubItems[0].Text = "×");
                        fail++;
                    }
                }
            });

            if (_isClosing || IsDisposed || Disposing) return;

            string done = string.Format(I18N.T("优化完成：成功 {0} 个，失败 {1} 个"), success, fail);
            statusInfo.Text = done;
            btnStartOpt.Enabled = true;
            MessageBox.Show(done + Environment.NewLine, I18N.T("提示"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            txtOptConfig.Text = string.Empty;
            ConfigHelper.SaveSignConfig(string.Empty, string.Empty, string.Empty, string.Empty);
        }

        private void TryUpdateUi(Action action)
        {
            if (_isClosing || IsDisposed || Disposing) return;

            try
            {
                if (InvokeRequired)
                    Invoke(action);
                else
                    action();
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void OptApkForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isClosing = true;
            try
            {
                if (AaptHelper.ProcessId > 0)
                {
                    Process.GetProcessById(AaptHelper.ProcessId).Kill();
                }
            }
            catch { }
        }
    }
}
