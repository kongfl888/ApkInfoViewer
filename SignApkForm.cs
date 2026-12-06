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
    internal partial class SignApkForm : Form
    {
        private volatile bool _isClosing;
        private readonly EventHandler _languageChangedHandler;

        public SignApkForm()
        {
            InitializeComponent();
            I18N.Register(this);
            I18N.Register(listViewApks);
            I18N.Register(columnHeaderStatus, "状态");
            I18N.Register(columnHeaderFileName, "文件名");
            I18N.Register(columnHeaderPath, "路径");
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
            base.OnFormClosed(e);
        }

        private void RefreshFilters()
        {
            openFileDialogKeystore.Filter = I18N.T("Keystore文件") + "|*.keystore;*.jks|" + I18N.T("所有文件") + "|*.*";
            openFileDialogApk.Filter = I18N.T("APK文件") + "|*.apk|" + I18N.T("所有文件") + "|*.*";
            toolStripMenuItem_clear.Text = I18N.T("清空");
            toolStripMenuItemDel.Text = I18N.T("移除该项");
            toolTip_sign.SetToolTip(txtKeystore, I18N.T("右键可清空"));
        }

        private void SignApkForm_Load(object sender, EventArgs e)
        {
            var (keystore, alias, keypassword, kspassword) = ConfigHelper.LoadSignConfig();
            txtKeystore.Text = keystore;
            txtAlias.Text = alias;
            txtKeyPwd.Text = keypassword;
            txtKsPwd.Text = kspassword;
        }

        private void BtnBrowseKeystore_Click(object sender, EventArgs e)
        {
            if (openFileDialogKeystore.ShowDialog() == DialogResult.OK)
            {
                txtKeystore.Text = openFileDialogKeystore.FileName;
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
            string keystore = txtKeystore.Text.Trim();
            string alias = txtAlias.Text.Trim();
            string keypassword = txtKeyPwd.Text;
            string kspassword = txtKsPwd.Text;
            int _v1234 = 0;

            if (!File.Exists(keystore))
            {
                MessageBox.Show(I18N.T("请选择有效的签名文件"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtKeystore.Text = "";
                return;
            }
            if (string.IsNullOrEmpty(alias))
            {
                MessageBox.Show(I18N.T("请输入签名别名"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _v1234 |= cbsignv1.Checked ? 1 : 0;
            _v1234 |= cbsignv2.Checked ? 2 : 0;
            _v1234 |= cbsignv3.Checked ? 4 : 0;
            _v1234 |= cbsignv4.Checked ? 8 : 0;

            ConfigHelper.SaveSignConfig(keystore, alias, keypassword, kspassword);

            var toSign = new List<ListViewItem>();
            foreach (ListViewItem item in listViewApks.Items)
            {
                if (item.Checked)
                {
                    item.SubItems[0].Text = "...";
                    toSign.Add(item);
                }
            }

            btnStartSign.Enabled = false;
            int success = 0, fail = 0;

            var progress = new Progress<string>(msg =>
            {
                TryUpdateUi(() => statusInfo.Text = msg);
            });

            await Task.Run(() =>
            {
                foreach (var item in toSign)
                {
                    if (_isClosing) break;

                    string apk = item.Tag as string;
                    try
                    {
                        TryUpdateUi(() => item.SubItems[0].Text = "...");
                        bool ok = AaptHelper.SignApk(apk, keystore, alias, keypassword, kspassword, _v1234, progress);
                        TryUpdateUi(() => item.SubItems[0].Text = ok ? "√" : "×");
                        if (ok) success++; else fail++;
                    }
                    catch
                    {
                        if (item != null && item.SubItems[0] != null)
                        {
                            TryUpdateUi(() => item.SubItems[0].Text = "×");
                        }
                        fail++;
                    }
                }
            });

            if (_isClosing || IsDisposed || Disposing) return;

            string _msg = string.Empty;
            if (fail > 0)
            {
                _msg = I18N.T("签名失败，请检查 APK、签名文件、别名和密码是否正确");
            }

            string done = string.Format(I18N.T("签名完成：成功 {0} 个，失败 {1} 个"), success, fail);
            statusInfo.Text = done;
            btnStartSign.Enabled = true;
            MessageBox.Show(done + Environment.NewLine + _msg, I18N.T("提示"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Cbsignv4_CheckedChanged(object sender, EventArgs e)
        {
            // v4 必须先签名 v2 + v3
            if (cbsignv4.Checked)
            {
                cbsignv2.Checked = cbsignv3.Checked = true;
                cbsignv2.Enabled = cbsignv3.Enabled = false;
            }
            else
            { 
                cbsignv2.Enabled = cbsignv3.Enabled = true;
            }
        }

        private void ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            txtKeystore.Text = string.Empty;
            txtAlias.Text = string.Empty;
            txtKeyPwd.Text = string.Empty;
            txtKsPwd.Text = string.Empty;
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

        private void SignApkForm_FormClosing(object sender, FormClosingEventArgs e)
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

        private void ToolStripMenuItemDel_Click(object sender, EventArgs e)
        {
            ListViewItem[] selectedItems = new ListViewItem[listViewApks.SelectedItems.Count];
            listViewApks.SelectedItems.CopyTo(selectedItems, 0);

            foreach (ListViewItem item in selectedItems)
            {
                item.Remove();
            }
        }
    }
}
