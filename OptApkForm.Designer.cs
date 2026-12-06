namespace ApkInfoViewer
{
    partial class OptApkForm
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
            this.lblConfig = new System.Windows.Forms.Label();
            this.txtOptConfig = new System.Windows.Forms.TextBox();
            this.contextMenuStrip_clear = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem_clear = new System.Windows.Forms.ToolStripMenuItem();
            this.btnBrowseConfig = new System.Windows.Forms.Button();
            this.listViewApks = new System.Windows.Forms.ListView();
            this.columnHeaderStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderFileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderExt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnAddApk = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnStartOpt = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.openFileDialogConfig = new System.Windows.Forms.OpenFileDialog();
            this.openFileDialogApk = new System.Windows.Forms.OpenFileDialog();
            this.statusInfo = new System.Windows.Forms.Label();
            this.cbCompact = new System.Windows.Forms.CheckBox();
            this.cbDeduplicate = new System.Windows.Forms.CheckBox();
            this.cbSparseEncode = new System.Windows.Forms.CheckBox();
            this.toolTip_sign = new System.Windows.Forms.ToolTip(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblAapt2ver = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbConfigPath = new System.Windows.Forms.CheckBox();
            this.cbSaveMap = new System.Windows.Forms.CheckBox();
            this.cbOthroughput = new System.Windows.Forms.CheckBox();
            this.cbShortenPaths = new System.Windows.Forms.CheckBox();
            this.cbCollapseName = new System.Windows.Forms.CheckBox();
            this.contextMenuStrip_clear.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblConfig
            // 
            this.lblConfig.AutoSize = true;
            this.lblConfig.Location = new System.Drawing.Point(7, 46);
            this.lblConfig.Name = "lblConfig";
            this.lblConfig.Size = new System.Drawing.Size(101, 12);
            this.lblConfig.TabIndex = 0;
            this.lblConfig.Text = "资源配置文件路径";
            // 
            // txtOptConfig
            // 
            this.txtOptConfig.ContextMenuStrip = this.contextMenuStrip_clear;
            this.txtOptConfig.Location = new System.Drawing.Point(7, 73);
            this.txtOptConfig.Name = "txtOptConfig";
            this.txtOptConfig.ShortcutsEnabled = false;
            this.txtOptConfig.Size = new System.Drawing.Size(406, 21);
            this.txtOptConfig.TabIndex = 3;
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
            // btnBrowseConfig
            // 
            this.btnBrowseConfig.Location = new System.Drawing.Point(333, 17);
            this.btnBrowseConfig.Name = "btnBrowseConfig";
            this.btnBrowseConfig.Size = new System.Drawing.Size(80, 28);
            this.btnBrowseConfig.TabIndex = 2;
            this.btnBrowseConfig.Text = "浏览...";
            this.btnBrowseConfig.UseVisualStyleBackColor = true;
            this.btnBrowseConfig.Click += new System.EventHandler(this.BtnBrowseKeystore_Click);
            // 
            // listViewApks
            // 
            this.listViewApks.AllowDrop = true;
            this.listViewApks.CheckBoxes = true;
            this.listViewApks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderStatus,
            this.columnHeaderFileName,
            this.columnHeaderPath,
            this.columnHeaderExt});
            this.listViewApks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewApks.FullRowSelect = true;
            this.listViewApks.GridLines = true;
            this.listViewApks.HideSelection = false;
            this.listViewApks.Location = new System.Drawing.Point(3, 3);
            this.listViewApks.Name = "listViewApks";
            this.listViewApks.Size = new System.Drawing.Size(560, 382);
            this.listViewApks.TabIndex = 16;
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
            this.columnHeaderPath.Width = 222;
            // 
            // columnHeaderExt
            // 
            this.columnHeaderExt.Text = "扩展名";
            this.columnHeaderExt.Width = 75;
            // 
            // btnAddApk
            // 
            this.btnAddApk.Location = new System.Drawing.Point(9, 8);
            this.btnAddApk.Name = "btnAddApk";
            this.btnAddApk.Size = new System.Drawing.Size(85, 28);
            this.btnAddApk.TabIndex = 11;
            this.btnAddApk.Text = "添加文件";
            this.btnAddApk.UseVisualStyleBackColor = true;
            this.btnAddApk.Click += new System.EventHandler(this.BtnAddApk_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(114, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(85, 28);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "清空列表";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // btnStartOpt
            // 
            this.btnStartOpt.Location = new System.Drawing.Point(11, 8);
            this.btnStartOpt.Name = "btnStartOpt";
            this.btnStartOpt.Size = new System.Drawing.Size(142, 28);
            this.btnStartOpt.TabIndex = 13;
            this.btnStartOpt.Text = "开始优化";
            this.btnStartOpt.UseVisualStyleBackColor = true;
            this.btnStartOpt.Click += new System.EventHandler(this.BtnStartSign_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(168, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(85, 28);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // openFileDialogConfig
            // 
            this.openFileDialogConfig.Filter = "Config(cfg,config)|*.cfg;*.config|所有文件|*.*";
            // 
            // openFileDialogApk
            // 
            this.openFileDialogApk.Filter = "APK文件|*.apk|所有文件|*.*";
            this.openFileDialogApk.Multiselect = true;
            // 
            // statusInfo
            // 
            this.statusInfo.Location = new System.Drawing.Point(174, 384);
            this.statusInfo.Name = "statusInfo";
            this.statusInfo.Size = new System.Drawing.Size(240, 32);
            this.statusInfo.TabIndex = 12;
            // 
            // cbCompact
            // 
            this.cbCompact.AutoSize = true;
            this.cbCompact.Checked = true;
            this.cbCompact.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCompact.Location = new System.Drawing.Point(11, 134);
            this.cbCompact.Name = "cbCompact";
            this.cbCompact.Size = new System.Drawing.Size(156, 16);
            this.cbCompact.TabIndex = 4;
            this.cbCompact.Text = "紧凑压缩（appt 2.20+）";
            this.cbCompact.UseVisualStyleBackColor = true;
            // 
            // cbDeduplicate
            // 
            this.cbDeduplicate.AutoSize = true;
            this.cbDeduplicate.Location = new System.Drawing.Point(221, 194);
            this.cbDeduplicate.Name = "cbDeduplicate";
            this.cbDeduplicate.Size = new System.Drawing.Size(72, 16);
            this.cbDeduplicate.TabIndex = 9;
            this.cbDeduplicate.Text = "资源去重";
            this.cbDeduplicate.UseVisualStyleBackColor = true;
            // 
            // cbSparseEncode
            // 
            this.cbSparseEncode.AutoSize = true;
            this.cbSparseEncode.Checked = true;
            this.cbSparseEncode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbSparseEncode.Location = new System.Drawing.Point(221, 224);
            this.cbSparseEncode.Name = "cbSparseEncode";
            this.cbSparseEncode.Size = new System.Drawing.Size(168, 16);
            this.cbSparseEncode.TabIndex = 10;
            this.cbSparseEncode.Text = "稀疏编码（minSdk >= 32）";
            this.cbSparseEncode.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56.05159F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43.94841F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.listViewApks, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1011, 441);
            this.tableLayoutPanel1.TabIndex = 15;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnAddApk);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 391);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(560, 47);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblAapt2ver);
            this.panel2.Controls.Add(this.btnStartOpt);
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(569, 391);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(439, 47);
            this.panel2.TabIndex = 1;
            // 
            // lblAapt2ver
            // 
            this.lblAapt2ver.AutoSize = true;
            this.lblAapt2ver.Enabled = false;
            this.lblAapt2ver.Location = new System.Drawing.Point(294, 16);
            this.lblAapt2ver.Name = "lblAapt2ver";
            this.lblAapt2ver.Size = new System.Drawing.Size(35, 12);
            this.lblAapt2ver.TabIndex = 12;
            this.lblAapt2ver.Text = "aapt2";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.cbSaveMap);
            this.groupBox1.Controls.Add(this.cbOthroughput);
            this.groupBox1.Controls.Add(this.cbShortenPaths);
            this.groupBox1.Controls.Add(this.cbCollapseName);
            this.groupBox1.Controls.Add(this.cbSparseEncode);
            this.groupBox1.Controls.Add(this.cbDeduplicate);
            this.groupBox1.Controls.Add(this.cbCompact);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(569, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(439, 382);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "参数";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Control;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Location = new System.Drawing.Point(6, 289);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(424, 87);
            this.textBox1.TabIndex = 15;
            this.textBox1.Text = "推荐搭配自定义配置文件，来确定哪些资源不折叠（no_collapse） 哪些资源不混淆（no_obfuscate） 哪些资源不缩短（no_path_shorten" +
    "）";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtOptConfig);
            this.groupBox2.Controls.Add(this.lblConfig);
            this.groupBox2.Controls.Add(this.btnBrowseConfig);
            this.groupBox2.Controls.Add(this.cbConfigPath);
            this.groupBox2.Location = new System.Drawing.Point(11, 20);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(419, 100);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            // 
            // cbConfigPath
            // 
            this.cbConfigPath.AutoSize = true;
            this.cbConfigPath.Location = new System.Drawing.Point(7, 17);
            this.cbConfigPath.Name = "cbConfigPath";
            this.cbConfigPath.Size = new System.Drawing.Size(108, 16);
            this.cbConfigPath.TabIndex = 1;
            this.cbConfigPath.Text = "自定义资源配置";
            this.cbConfigPath.UseVisualStyleBackColor = true;
            // 
            // cbSaveMap
            // 
            this.cbSaveMap.AutoSize = true;
            this.cbSaveMap.Location = new System.Drawing.Point(11, 194);
            this.cbSaveMap.Name = "cbSaveMap";
            this.cbSaveMap.Size = new System.Drawing.Size(108, 16);
            this.cbSaveMap.TabIndex = 6;
            this.cbSaveMap.Text = "保存混淆映射表";
            this.cbSaveMap.UseVisualStyleBackColor = true;
            // 
            // cbOthroughput
            // 
            this.cbOthroughput.AutoSize = true;
            this.cbOthroughput.Location = new System.Drawing.Point(11, 224);
            this.cbOthroughput.Name = "cbOthroughput";
            this.cbOthroughput.Size = new System.Drawing.Size(72, 16);
            this.cbOthroughput.TabIndex = 7;
            this.cbOthroughput.Text = "快速压缩";
            this.cbOthroughput.UseVisualStyleBackColor = true;
            // 
            // cbShortenPaths
            // 
            this.cbShortenPaths.AutoSize = true;
            this.cbShortenPaths.Location = new System.Drawing.Point(11, 164);
            this.cbShortenPaths.Name = "cbShortenPaths";
            this.cbShortenPaths.Size = new System.Drawing.Size(96, 16);
            this.cbShortenPaths.TabIndex = 5;
            this.cbShortenPaths.Text = "缩短资源路径";
            this.cbShortenPaths.UseVisualStyleBackColor = true;
            // 
            // cbCollapseName
            // 
            this.cbCollapseName.AutoSize = true;
            this.cbCollapseName.Location = new System.Drawing.Point(221, 164);
            this.cbCollapseName.Name = "cbCollapseName";
            this.cbCollapseName.Size = new System.Drawing.Size(108, 16);
            this.cbCollapseName.TabIndex = 8;
            this.cbCollapseName.Text = "资源名混淆折叠";
            this.cbCollapseName.UseVisualStyleBackColor = true;
            // 
            // OptApkForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1011, 441);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.statusInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.Name = "OptApkForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "使用 aapt2 批量优化";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OptApkForm_FormClosing);
            this.Load += new System.EventHandler(this.OptApkForm_Load);
            this.contextMenuStrip_clear.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblConfig;
        private System.Windows.Forms.TextBox txtOptConfig;
        private System.Windows.Forms.Button btnBrowseConfig;
        private System.Windows.Forms.ListView listViewApks;
        private System.Windows.Forms.ColumnHeader columnHeaderStatus;
        private System.Windows.Forms.ColumnHeader columnHeaderFileName;
        private System.Windows.Forms.ColumnHeader columnHeaderPath;
        private System.Windows.Forms.Button btnAddApk;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnStartOpt;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.OpenFileDialog openFileDialogConfig;
        private System.Windows.Forms.OpenFileDialog openFileDialogApk;
        private System.Windows.Forms.Label statusInfo;
        private System.Windows.Forms.CheckBox cbCompact;
        private System.Windows.Forms.CheckBox cbDeduplicate;
        private System.Windows.Forms.CheckBox cbSparseEncode;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_clear;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_clear;
        private System.Windows.Forms.ToolTip toolTip_sign;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cbConfigPath;
        private System.Windows.Forms.CheckBox cbShortenPaths;
        private System.Windows.Forms.CheckBox cbCollapseName;
        private System.Windows.Forms.CheckBox cbSaveMap;
        private System.Windows.Forms.CheckBox cbOthroughput;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblAapt2ver;
        private System.Windows.Forms.ColumnHeader columnHeaderExt;
    }
}