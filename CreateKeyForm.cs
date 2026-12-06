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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class CreateKeyForm : Form
    {
        private readonly EventHandler _languageChangedHandler;

        public CreateKeyForm()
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
            saveFileDialog.Filter = I18N.T("Keystore文件") + "|*.keystore|" + I18N.T("JKS文件") + "|*.jks|" + I18N.T("所有文件") + "|*.*";
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = saveFileDialog.FileName;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPath.Text))
            {
                MessageBox.Show(I18N.T("请选择保存路径"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtAlias.Text))
            {
                MessageBox.Show(I18N.T("请输入别名"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show(I18N.T("两次输入的密码不一致"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtValidity.Text, out int validity) || validity <= 0)
            {
                MessageBox.Show(I18N.T("请输入有效的有效期天数"), I18N.T("错误"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnCreate.Enabled = false;
            var progress = new Progress<string>(msg =>
            {
                statusInfo.Text = msg;
            });

            bool success = false;
            await Task.Run(() =>
            {
                success = AaptHelper.CreateKeystore(
                    txtPath.Text, txtAlias.Text, txtPassword.Text,
                    validity.ToString(), txtDname.Text, progress);
            });

            if (success)
            {
                MessageBox.Show(I18N.T("签名文件创建成功！"), I18N.T("提示"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            btnCreate.Enabled = true;
        }
    }
}
