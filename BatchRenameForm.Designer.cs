namespace ApkInfoViewer
{
    partial class BatchRenameForm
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
            this.listViewFiles = new System.Windows.Forms.ListView();
            this.columnHeaderOld = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderNew = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStripDel = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemDel = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddFiles = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.gbPattern = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtPattern = new System.Windows.Forms.TextBox();
            this.lblPattern = new System.Windows.Forms.Label();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnRename = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.contextMenuStripDel.SuspendLayout();
            this.gbPattern.SuspendLayout();
            this.SuspendLayout();
            // 
            // listViewFiles
            // 
            this.listViewFiles.AllowDrop = true;
            this.listViewFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderOld,
            this.columnHeaderNew});
            this.listViewFiles.ContextMenuStrip = this.contextMenuStripDel;
            this.listViewFiles.FullRowSelect = true;
            this.listViewFiles.GridLines = true;
            this.listViewFiles.HideSelection = false;
            this.listViewFiles.Location = new System.Drawing.Point(12, 12);
            this.listViewFiles.Name = "listViewFiles";
            this.listViewFiles.Size = new System.Drawing.Size(560, 250);
            this.listViewFiles.TabIndex = 0;
            this.listViewFiles.UseCompatibleStateImageBehavior = false;
            this.listViewFiles.View = System.Windows.Forms.View.Details;
            this.listViewFiles.DragDrop += new System.Windows.Forms.DragEventHandler(this.ListViewFiles_DragDrop);
            this.listViewFiles.DragEnter += new System.Windows.Forms.DragEventHandler(this.ListViewFiles_DragEnter);
            // 
            // columnHeaderOld
            // 
            this.columnHeaderOld.Text = "原文件名";
            this.columnHeaderOld.Width = 270;
            // 
            // columnHeaderNew
            // 
            this.columnHeaderNew.Text = "新文件名";
            this.columnHeaderNew.Width = 270;
            // 
            // contextMenuStripDel
            // 
            this.contextMenuStripDel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemDel});
            this.contextMenuStripDel.Name = "contextMenuStripDel";
            this.contextMenuStripDel.Size = new System.Drawing.Size(125, 26);
            // 
            // toolStripMenuItemDel
            // 
            this.toolStripMenuItemDel.Name = "toolStripMenuItemDel";
            this.toolStripMenuItemDel.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItemDel.Text = "移除该项";
            this.toolStripMenuItemDel.Click += new System.EventHandler(this.ToolStripMenuItemDel_Click);
            // 
            // btnAddFiles
            // 
            this.btnAddFiles.Location = new System.Drawing.Point(12, 268);
            this.btnAddFiles.Name = "btnAddFiles";
            this.btnAddFiles.Size = new System.Drawing.Size(75, 23);
            this.btnAddFiles.TabIndex = 1;
            this.btnAddFiles.Text = "添加文件";
            this.btnAddFiles.UseVisualStyleBackColor = true;
            this.btnAddFiles.Click += new System.EventHandler(this.BtnAddFiles_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(94, 268);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "清空";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // gbPattern
            // 
            this.gbPattern.Controls.Add(this.label1);
            this.gbPattern.Controls.Add(this.lblHint);
            this.gbPattern.Controls.Add(this.txtPattern);
            this.gbPattern.Controls.Add(this.lblPattern);
            this.gbPattern.Location = new System.Drawing.Point(12, 297);
            this.gbPattern.Name = "gbPattern";
            this.gbPattern.Size = new System.Drawing.Size(560, 101);
            this.gbPattern.TabIndex = 3;
            this.gbPattern.TabStop = false;
            this.gbPattern.Text = "命名规则（批量重命名中设定，单文件重命名会读取此规则）";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(82, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(377, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "{app} {ver} {verCode} {package} {minsdk} {t-sdk} {date} {time}";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(6, 75);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(527, 12);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "可用变量：{应用名称} {版本} {版本代码} {包名} {最低SDK} {目标SDK} {当前日期} {当前时间}";
            // 
            // txtPattern
            // 
            this.txtPattern.Location = new System.Drawing.Point(81, 23);
            this.txtPattern.Name = "txtPattern";
            this.txtPattern.Size = new System.Drawing.Size(464, 21);
            this.txtPattern.TabIndex = 1;
            // 
            // lblPattern
            // 
            this.lblPattern.AutoSize = true;
            this.lblPattern.Location = new System.Drawing.Point(6, 27);
            this.lblPattern.Name = "lblPattern";
            this.lblPattern.Size = new System.Drawing.Size(53, 12);
            this.lblPattern.TabIndex = 0;
            this.lblPattern.Text = "命名模板";
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(296, 416);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(75, 23);
            this.btnPreview.TabIndex = 4;
            this.btnPreview.Text = "预览";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.BtnPreview_Click);
            // 
            // btnRename
            // 
            this.btnRename.Location = new System.Drawing.Point(379, 416);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(90, 23);
            this.btnRename.TabIndex = 5;
            this.btnRename.Text = "开始重命名";
            this.btnRename.UseVisualStyleBackColor = true;
            this.btnRename.Click += new System.EventHandler(this.BtnRename_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(477, 416);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 23);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "APK文件|*.apk|AAB文件|*.aab|XAPK文件|*.xapk|APKS文件|*.apks|所有文件|*.*";
            this.openFileDialog.Multiselect = true;
            // 
            // BatchRenameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRename);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.gbPattern);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddFiles);
            this.Controls.Add(this.listViewFiles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BatchRenameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "批量重命名";
            this.Load += new System.EventHandler(this.BatchRenameForm_Load);
            this.contextMenuStripDel.ResumeLayout(false);
            this.gbPattern.ResumeLayout(false);
            this.gbPattern.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listViewFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderOld;
        private System.Windows.Forms.ColumnHeader columnHeaderNew;
        private System.Windows.Forms.Button btnAddFiles;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox gbPattern;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TextBox txtPattern;
        private System.Windows.Forms.Label lblPattern;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripDel;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDel;
    }
}
