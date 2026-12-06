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

using ApkInfoViewer.Objects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class BatchRenameForm : Form
    {
        private readonly List<string> _files = new List<string>();
        private readonly Dictionary<string, ApkInfo> _cache = new Dictionary<string, ApkInfo>();

        private readonly EventHandler _languageChangedHandler;

        public BatchRenameForm()
        {
            InitializeComponent();
            I18N.Register(this);
            I18N.Register(listViewFiles);
            I18N.Register(columnHeaderOld, "原文件名");
            I18N.Register(columnHeaderNew, "新文件名");
            _languageChangedHandler = (s, e) => RefreshFilters();
            I18N.LanguageChanged += _languageChangedHandler;
            RefreshFilters();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            I18N.LanguageChanged -= _languageChangedHandler;
            I18N.Unregister(this);
            I18N.Unregister(columnHeaderOld);
            I18N.Unregister(columnHeaderNew);
            base.OnFormClosed(e);
        }

        private void RefreshFilters()
        {
            openFileDialog.Filter = I18N.T("APK文件") + "|*.apk|" + I18N.T("AAB文件") + "|*.aab|" + I18N.T("XAPK文件") + "|*.xapk|" + I18N.T("APKS文件") + "|*.apks|" + I18N.T("所有文件") + "|*.*";
            toolStripMenuItemDel.Text = I18N.T("移除该项");
        }

        private void BatchRenameForm_Load(object sender, EventArgs e)
        {
            txtPattern.Text = ConfigHelper.NamingTemplate;
        }

        private void BtnAddFiles_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                AddFiles(openFileDialog.FileNames);
            }
        }

        private void ListViewFiles_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void ListViewFiles_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var apks = new List<string>();
            foreach (var f in files)
            {
                if (f.EndsWith(".apk", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".aab", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".xapk", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".apks", StringComparison.OrdinalIgnoreCase))
                    apks.Add(f);
            }
            AddFiles(apks.ToArray());
        }

        private void AddFiles(string[] files)
        {
            foreach (var f in files)
            {
                if (!_files.Contains(f))
                {
                    _files.Add(f);
                    var lvi = new ListViewItem(Path.GetFileName(f))
                    {
                        Tag = f
                    };
                    lvi.SubItems.Add("");
                    listViewFiles.Items.Add(lvi);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _files.Clear();
            _cache.Clear();
            listViewFiles.Items.Clear();
        }

        private ApkInfo GetInfo(string path)
        {
            if (_cache.TryGetValue(path, out ApkInfo info))
                return info;
            info = AaptHelper.ParseApk(path, true);
            _cache[path] = info;
            return info;
        }

        private void BtnPreview_Click(object sender, EventArgs e)
        {
            string template = txtPattern.Text.Trim();
            if (string.IsNullOrEmpty(template))
            {
                MessageBox.Show(I18N.T("请先输入命名规则"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (_files.Count == 0)
            {
                MessageBox.Show(I18N.T("请先添加APK文件"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ConfigHelper.NamingTemplate = template;
            ConfigHelper.SaveConfig();

            try
            {
                Cursor = Cursors.WaitCursor;
                listViewFiles.BeginUpdate();
                for (int i = 0; i < _files.Count; i++)
                {
                    ApkInfo info = GetInfo(_files[i]);
                    string name = ConfigHelper.BuildNameFromTemplate(info, template);
                    string ext = Path.GetExtension(_files[i]);
                    if (string.IsNullOrEmpty(name))
                        name = Path.GetFileNameWithoutExtension(_files[i]);
                    listViewFiles.Items[i].SubItems[1].Text = name + ext;
                }
                listViewFiles.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(I18N.T("预览失败：") + ex.Message, I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnRename_Click(object sender, EventArgs e)
        {
            if (_files.Count == 0)
            {
                MessageBox.Show(I18N.T("请先添加APK文件"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool needPreview = false;
            foreach (ListViewItem it in listViewFiles.Items)
            {
                if (string.IsNullOrEmpty(it.SubItems[1].Text))
                {
                    needPreview = true;
                    break;
                }
            }
            if (needPreview)
                BtnPreview_Click(sender, e);

            int success = 0, fail = 0;
            for (int i = 0; i < listViewFiles.Items.Count; i++)
            {
                var item = listViewFiles.Items[i];
                string oldPath = item.Tag as string;
                string newName = item.SubItems[1].Text;

                if (string.IsNullOrEmpty(newName))
                {
                    fail++;
                    continue;
                }

                try
                {
                    string dir = Path.GetDirectoryName(oldPath);
                    string newPath = Path.Combine(dir, newName);
                    int count = 1;
                    while (File.Exists(newPath) && !string.Equals(newPath, oldPath, StringComparison.OrdinalIgnoreCase))
                    {
                        newPath = Path.Combine(dir, $"{Path.GetFileNameWithoutExtension(newName)}_{count}{Path.GetExtension(newName)}");
                        count++;
                    }

                    if (!string.Equals(newPath, oldPath, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Move(oldPath, newPath);
                        _files[i] = newPath;
                        item.Tag = newPath;
                        item.SubItems[0].Text = Path.GetFileName(newPath);
                        success++;
                    }
                }
                catch
                {
                    fail++;
                }
            }

            _cache.Clear();

            MessageBox.Show(string.Format(I18N.T("重命名完成：成功 {0} 个，失败 {1} 个"), success, fail),
                I18N.T("提示"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            ConfigHelper.NamingTemplate = txtPattern.Text.Trim();
            ConfigHelper.SaveConfig();
            Close();
        }

        private void ToolStripMenuItemDel_Click(object sender, EventArgs e)
        {
            ListViewItem[] selectedItems = new ListViewItem[listViewFiles.SelectedItems.Count];
            listViewFiles.SelectedItems.CopyTo(selectedItems, 0);

            foreach (ListViewItem item in selectedItems)
            {
                item.Remove();
                string f = item.Tag as string;
                if (_files.Contains(f))
                    _files.Remove(f);
            }
        }
    }
}
