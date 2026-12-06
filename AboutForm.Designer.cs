namespace ApkInfoViewer
{
    partial class AboutForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.lbl_copyright = new System.Windows.Forms.Label();
            this.lbl_github = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(101, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(156, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "APK信息查看器";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(152, 50);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(53, 12);
            this.lblVersion.TabIndex = 1;
            this.lblVersion.Text = "版本 1.0";
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(64, 78);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(233, 36);
            this.lblDesc.TabIndex = 2;
            this.lblDesc.Text = "基于 aapt2 的APK信息查看工具\r\n支持查看应用信息、权限、签名、功能依赖\r\n支持APK批量签名和重命名";
            this.lblDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(146, 165);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "确定";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // lbl_copyright
            // 
            this.lbl_copyright.AutoSize = true;
            this.lbl_copyright.Enabled = false;
            this.lbl_copyright.Location = new System.Drawing.Point(12, 176);
            this.lbl_copyright.Name = "lbl_copyright";
            this.lbl_copyright.Size = new System.Drawing.Size(71, 12);
            this.lbl_copyright.TabIndex = 4;
            this.lbl_copyright.Text = "© 2026-2027";
            // 
            // lbl_github
            // 
            this.lbl_github.AutoSize = true;
            this.lbl_github.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_github.ForeColor = System.Drawing.Color.Gray;
            this.lbl_github.Location = new System.Drawing.Point(34, 130);
            this.lbl_github.Name = "lbl_github";
            this.lbl_github.Size = new System.Drawing.Size(311, 12);
            this.lbl_github.TabIndex = 4;
            this.lbl_github.Text = "Open source based on GitHub kongfl888/ApkInfoViewer";
            this.lbl_github.Click += new System.EventHandler(this.Label1_Click);
            // 
            // AboutForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 200);
            this.Controls.Add(this.lbl_github);
            this.Controls.Add(this.lbl_copyright);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "关于本软件";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label lbl_copyright;
        private System.Windows.Forms.Label lbl_github;
    }
}