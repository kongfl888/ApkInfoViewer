namespace ApkInfoViewer
{
    partial class SignApkForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblKeystore = new System.Windows.Forms.Label();
            this.txtKeystore = new System.Windows.Forms.TextBox();
            this.contextMenuStrip_clear = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem_clear = new System.Windows.Forms.ToolStripMenuItem();
            this.btnBrowseKeystore = new System.Windows.Forms.Button();
            this.lblAlias = new System.Windows.Forms.Label();
            this.txtAlias = new System.Windows.Forms.TextBox();
            this.lblKsPwd = new System.Windows.Forms.Label();
            this.txtKeyPwd = new System.Windows.Forms.TextBox();
            this.listViewApks = new System.Windows.Forms.ListView();
            this.columnHeaderStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderFileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnAddApk = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnStartSign = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.openFileDialogKeystore = new System.Windows.Forms.OpenFileDialog();
            this.openFileDialogApk = new System.Windows.Forms.OpenFileDialog();
            this.statusInfo = new System.Windows.Forms.Label();
            this.lblsignver = new System.Windows.Forms.Label();
            this.cbsignv1 = new System.Windows.Forms.CheckBox();
            this.cbsignv2 = new System.Windows.Forms.CheckBox();
            this.cbsignv3 = new System.Windows.Forms.CheckBox();
            this.cbsignv4 = new System.Windows.Forms.CheckBox();
            this.lbl_keyPwd = new System.Windows.Forms.Label();
            this.txtKsPwd = new System.Windows.Forms.TextBox();
            this.lbldefult = new System.Windows.Forms.Label();
            this.toolTip_sign = new System.Windows.Forms.ToolTip(this.components);
            this.contextMenuStripDel = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemDel = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip_clear.SuspendLayout();
            this.contextMenuStripDel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblKeystore
            // 
            this.lblKeystore.AutoSize = true;
            this.lblKeystore.Location = new System.Drawing.Point(11, 15);
            this.lblKeystore.Name = "lblKeystore";
            this.lblKeystore.Size = new System.Drawing.Size(77, 12);
            this.lblKeystore.TabIndex = 0;
            this.lblKeystore.Text = "签名文件路径";
            // 
            // txtKeystore
            // 
            this.txtKeystore.ContextMenuStrip = this.contextMenuStrip_clear;
            this.txtKeystore.Location = new System.Drawing.Point(109, 12);
            this.txtKeystore.Name = "txtKeystore";
            this.txtKeystore.ShortcutsEnabled = false;
            this.txtKeystore.Size = new System.Drawing.Size(403, 21);
            this.txtKeystore.TabIndex = 1;
            // 
            // contextMenuStrip_clear
            // 
            this.contextMenuStrip_clear.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_clear});
            this.contextMenuStrip_clear.Name = "contextMenuStrip_clear";
            this.contextMenuStrip_clear.Size = new System.Drawing.Size(101, 26);
            // 
            // toolStripMenuItem_clear
            // 
            this.toolStripMenuItem_clear.Name = "toolStripMenuItem_clear";
            this.toolStripMenuItem_clear.Size = new System.Drawing.Size(100, 22);
            this.toolStripMenuItem_clear.Text = "清空";
            this.toolStripMenuItem_clear.Click += new System.EventHandler(this.ToolStripMenuItem1_Click);
            // 
            // btnBrowseKeystore
            // 
            this.btnBrowseKeystore.Location = new System.Drawing.Point(523, 10);
            this.btnBrowseKeystore.Name = "btnBrowseKeystore";
            this.btnBrowseKeystore.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseKeystore.TabIndex = 2;
            this.btnBrowseKeystore.Text = "浏览...";
            this.btnBrowseKeystore.UseVisualStyleBackColor = true;
            this.btnBrowseKeystore.Click += new System.EventHandler(this.BtnBrowseKeystore_Click);
            // 
            // lblAlias
            // 
            this.lblAlias.AutoSize = true;
            this.lblAlias.Location = new System.Drawing.Point(11, 48);
            this.lblAlias.Name = "lblAlias";
            this.lblAlias.Size = new System.Drawing.Size(53, 12);
            this.lblAlias.TabIndex = 3;
            this.lblAlias.Text = "签名别名";
            // 
            // txtAlias
            // 
            this.txtAlias.Location = new System.Drawing.Point(109, 45);
            this.txtAlias.Name = "txtAlias";
            this.txtAlias.ShortcutsEnabled = false;
            this.txtAlias.Size = new System.Drawing.Size(186, 21);
            this.txtAlias.TabIndex = 3;
            // 
            // lblKsPwd
            // 
            this.lblKsPwd.AutoSize = true;
            this.lblKsPwd.Location = new System.Drawing.Point(315, 48);
            this.lblKsPwd.Name = "lblKsPwd";
            this.lblKsPwd.Size = new System.Drawing.Size(53, 12);
            this.lblKsPwd.TabIndex = 5;
            this.lblKsPwd.Text = "密钥密码";
            // 
            // txtKeyPwd
            // 
            this.txtKeyPwd.Location = new System.Drawing.Point(414, 45);
            this.txtKeyPwd.Name = "txtKeyPwd";
            this.txtKeyPwd.PasswordChar = '*';
            this.txtKeyPwd.ShortcutsEnabled = false;
            this.txtKeyPwd.Size = new System.Drawing.Size(181, 21);
            this.txtKeyPwd.TabIndex = 4;
            // 
            // listViewApks
            // 
            this.listViewApks.AllowDrop = true;
            this.listViewApks.CheckBoxes = true;
            this.listViewApks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderStatus,
            this.columnHeaderFileName,
            this.columnHeaderPath});
            this.listViewApks.ContextMenuStrip = this.contextMenuStripDel;
            this.listViewApks.FullRowSelect = true;
            this.listViewApks.GridLines = true;
            this.listViewApks.HideSelection = false;
            this.listViewApks.Location = new System.Drawing.Point(12, 121);
            this.listViewApks.Name = "listViewApks";
            this.listViewApks.Size = new System.Drawing.Size(586, 257);
            this.listViewApks.TabIndex = 10;
            this.listViewApks.UseCompatibleStateImageBehavior = false;
            this.listViewApks.View = System.Windows.Forms.View.Details;
            this.listViewApks.DragDrop += new System.Windows.Forms.DragEventHandler(this.ListViewApks_DragDrop);
            this.listViewApks.DragEnter += new System.Windows.Forms.DragEventHandler(this.ListViewApks_DragEnter);
            // 
            // columnHeaderStatus
            // 
            this.columnHeaderStatus.Text = "状态";
            this.columnHeaderStatus.Width = 50;
            // 
            // columnHeaderFileName
            // 
            this.columnHeaderFileName.Text = "文件名";
            this.columnHeaderFileName.Width = 200;
            // 
            // columnHeaderPath
            // 
            this.columnHeaderPath.Text = "路径";
            this.columnHeaderPath.Width = 300;
            // 
            // btnAddApk
            // 
            this.btnAddApk.Location = new System.Drawing.Point(12, 384);
            this.btnAddApk.Name = "btnAddApk";
            this.btnAddApk.Size = new System.Drawing.Size(80, 25);
            this.btnAddApk.TabIndex = 10;
            this.btnAddApk.Text = "添加文件";
            this.btnAddApk.UseVisualStyleBackColor = true;
            this.btnAddApk.Click += new System.EventHandler(this.BtnAddApk_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(98, 384);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 25);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "清空列表";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // btnStartSign
            // 
            this.btnStartSign.Location = new System.Drawing.Point(432, 384);
            this.btnStartSign.Name = "btnStartSign";
            this.btnStartSign.Size = new System.Drawing.Size(80, 25);
            this.btnStartSign.TabIndex = 12;
            this.btnStartSign.Text = "开始签名";
            this.btnStartSign.UseVisualStyleBackColor = true;
            this.btnStartSign.Click += new System.EventHandler(this.BtnStartSign_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(518, 384);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // openFileDialogKeystore
            // 
            this.openFileDialogKeystore.Filter = "签名文件|*.keystore;*.jks|所有文件|*.*";
            // 
            // openFileDialogApk
            // 
            this.openFileDialogApk.Filter = "APK文件|*.apk|所有文件|*.*";
            this.openFileDialogApk.Multiselect = true;
            // 
            // statusInfo
            // 
            this.statusInfo.Location = new System.Drawing.Point(184, 385);
            this.statusInfo.Name = "statusInfo";
            this.statusInfo.Size = new System.Drawing.Size(242, 32);
            this.statusInfo.TabIndex = 12;
            // 
            // lblsignver
            // 
            this.lblsignver.AutoSize = true;
            this.lblsignver.Location = new System.Drawing.Point(11, 80);
            this.lblsignver.Name = "lblsignver";
            this.lblsignver.Size = new System.Drawing.Size(53, 12);
            this.lblsignver.TabIndex = 13;
            this.lblsignver.Text = "签名版本";
            // 
            // cbsignv1
            // 
            this.cbsignv1.AutoSize = true;
            this.cbsignv1.Location = new System.Drawing.Point(110, 81);
            this.cbsignv1.Name = "cbsignv1";
            this.cbsignv1.Size = new System.Drawing.Size(36, 16);
            this.cbsignv1.TabIndex = 6;
            this.cbsignv1.Text = "v1";
            this.cbsignv1.UseVisualStyleBackColor = true;
            // 
            // cbsignv2
            // 
            this.cbsignv2.AutoSize = true;
            this.cbsignv2.Location = new System.Drawing.Point(158, 81);
            this.cbsignv2.Name = "cbsignv2";
            this.cbsignv2.Size = new System.Drawing.Size(36, 16);
            this.cbsignv2.TabIndex = 7;
            this.cbsignv2.Text = "v2";
            this.cbsignv2.UseVisualStyleBackColor = true;
            // 
            // cbsignv3
            // 
            this.cbsignv3.AutoSize = true;
            this.cbsignv3.Location = new System.Drawing.Point(206, 81);
            this.cbsignv3.Name = "cbsignv3";
            this.cbsignv3.Size = new System.Drawing.Size(36, 16);
            this.cbsignv3.TabIndex = 8;
            this.cbsignv3.Text = "v3";
            this.cbsignv3.UseVisualStyleBackColor = true;
            // 
            // cbsignv4
            // 
            this.cbsignv4.AutoSize = true;
            this.cbsignv4.Location = new System.Drawing.Point(254, 81);
            this.cbsignv4.Name = "cbsignv4";
            this.cbsignv4.Size = new System.Drawing.Size(36, 16);
            this.cbsignv4.TabIndex = 9;
            this.cbsignv4.Text = "v4";
            this.cbsignv4.UseVisualStyleBackColor = true;
            this.cbsignv4.CheckedChanged += new System.EventHandler(this.Cbsignv4_CheckedChanged);
            // 
            // lbl_keyPwd
            // 
            this.lbl_keyPwd.AutoSize = true;
            this.lbl_keyPwd.Location = new System.Drawing.Point(315, 82);
            this.lbl_keyPwd.Name = "lbl_keyPwd";
            this.lbl_keyPwd.Size = new System.Drawing.Size(65, 12);
            this.lbl_keyPwd.TabIndex = 5;
            this.lbl_keyPwd.Text = "密钥库密码";
            // 
            // txtKsPwd
            // 
            this.txtKsPwd.ContextMenuStrip = this.contextMenuStrip_clear;
            this.txtKsPwd.Location = new System.Drawing.Point(414, 77);
            this.txtKsPwd.Name = "txtKsPwd";
            this.txtKsPwd.PasswordChar = '*';
            this.txtKsPwd.ShortcutsEnabled = false;
            this.txtKsPwd.Size = new System.Drawing.Size(181, 21);
            this.txtKsPwd.TabIndex = 5;
            // 
            // lbldefult
            // 
            this.lbldefult.AutoSize = true;
            this.lbldefult.Enabled = false;
            this.lbldefult.Location = new System.Drawing.Point(108, 101);
            this.lbldefult.Name = "lbldefult";
            this.lbldefult.Size = new System.Drawing.Size(77, 12);
            this.lbldefult.TabIndex = 5;
            this.lbldefult.Text = "全不选则默认";
            // 
            // contextMenuStripDel
            // 
            this.contextMenuStripDel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemDel});
            this.contextMenuStripDel.Name = "contextMenuStripDel";
            this.contextMenuStripDel.Size = new System.Drawing.Size(181, 48);
            // 
            // toolStripMenuItemDel
            // 
            this.toolStripMenuItemDel.Name = "toolStripMenuItemDel";
            this.toolStripMenuItemDel.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemDel.Text = "移除该项";
            this.toolStripMenuItemDel.Click += new System.EventHandler(this.ToolStripMenuItemDel_Click);
            // 
            // SignApkForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(607, 426);
            this.Controls.Add(this.btnBrowseKeystore);
            this.Controls.Add(this.txtKeystore);
            this.Controls.Add(this.btnAddApk);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStartSign);
            this.Controls.Add(this.cbsignv4);
            this.Controls.Add(this.cbsignv3);
            this.Controls.Add(this.cbsignv2);
            this.Controls.Add(this.cbsignv1);
            this.Controls.Add(this.lblsignver);
            this.Controls.Add(this.listViewApks);
            this.Controls.Add(this.txtKsPwd);
            this.Controls.Add(this.lbldefult);
            this.Controls.Add(this.lbl_keyPwd);
            this.Controls.Add(this.txtKeyPwd);
            this.Controls.Add(this.lblKsPwd);
            this.Controls.Add(this.txtAlias);
            this.Controls.Add(this.lblAlias);
            this.Controls.Add(this.lblKeystore);
            this.Controls.Add(this.statusInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SignApkForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "APK批量签名";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SignApkForm_FormClosing);
            this.Load += new System.EventHandler(this.SignApkForm_Load);
            this.contextMenuStrip_clear.ResumeLayout(false);
            this.contextMenuStripDel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKeystore;
        private System.Windows.Forms.TextBox txtKeystore;
        private System.Windows.Forms.Button btnBrowseKeystore;
        private System.Windows.Forms.Label lblAlias;
        private System.Windows.Forms.TextBox txtAlias;
        private System.Windows.Forms.Label lblKsPwd;
        private System.Windows.Forms.TextBox txtKeyPwd;
        private System.Windows.Forms.ListView listViewApks;
        private System.Windows.Forms.ColumnHeader columnHeaderStatus;
        private System.Windows.Forms.ColumnHeader columnHeaderFileName;
        private System.Windows.Forms.ColumnHeader columnHeaderPath;
        private System.Windows.Forms.Button btnAddApk;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnStartSign;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.OpenFileDialog openFileDialogKeystore;
        private System.Windows.Forms.OpenFileDialog openFileDialogApk;
        private System.Windows.Forms.Label statusInfo;
        private System.Windows.Forms.Label lblsignver;
        private System.Windows.Forms.CheckBox cbsignv1;
        private System.Windows.Forms.CheckBox cbsignv2;
        private System.Windows.Forms.CheckBox cbsignv3;
        private System.Windows.Forms.CheckBox cbsignv4;
        private System.Windows.Forms.Label lbl_keyPwd;
        private System.Windows.Forms.TextBox txtKsPwd;
        private System.Windows.Forms.Label lbldefult;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_clear;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_clear;
        private System.Windows.Forms.ToolTip toolTip_sign;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripDel;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDel;
    }
}