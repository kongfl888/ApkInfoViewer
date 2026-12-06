namespace ApkInfoViewer
{
    partial class ConfigPathForm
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
            this.lblAapt = new System.Windows.Forms.Label();
            this.txtAaptPath = new System.Windows.Forms.TextBox();
            this.btnBrowseAapt = new System.Windows.Forms.Button();
            this.lblJdk = new System.Windows.Forms.Label();
            this.txtJdkPath = new System.Windows.Forms.TextBox();
            this.btnBrowseJdk = new System.Windows.Forms.Button();
            this.lblApksigner = new System.Windows.Forms.Label();
            this.txtApksignerPath = new System.Windows.Forms.TextBox();
            this.btnBrowseApksigner = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAutoDetect = new System.Windows.Forms.Button();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.cbRenameTemp = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // lblAapt
            // 
            this.lblAapt.AutoSize = true;
            this.lblAapt.Location = new System.Drawing.Point(7, 21);
            this.lblAapt.Name = "lblAapt";
            this.lblAapt.Size = new System.Drawing.Size(89, 12);
            this.lblAapt.TabIndex = 0;
            this.lblAapt.Text = "aapt2.exe 路径";
            this.lblAapt.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtAaptPath
            // 
            this.txtAaptPath.Location = new System.Drawing.Point(116, 17);
            this.txtAaptPath.Name = "txtAaptPath";
            this.txtAaptPath.Size = new System.Drawing.Size(345, 21);
            this.txtAaptPath.TabIndex = 1;
            // 
            // btnBrowseAapt
            // 
            this.btnBrowseAapt.Location = new System.Drawing.Point(467, 16);
            this.btnBrowseAapt.Name = "btnBrowseAapt";
            this.btnBrowseAapt.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseAapt.TabIndex = 2;
            this.btnBrowseAapt.Text = "浏览...";
            this.btnBrowseAapt.UseVisualStyleBackColor = true;
            this.btnBrowseAapt.Click += new System.EventHandler(this.BtnBrowseAapt_Click);
            // 
            // lblJdk
            // 
            this.lblJdk.AutoSize = true;
            this.lblJdk.Location = new System.Drawing.Point(19, 56);
            this.lblJdk.Name = "lblJdk";
            this.lblJdk.Size = new System.Drawing.Size(77, 12);
            this.lblJdk.TabIndex = 3;
            this.lblJdk.Text = "JDK bin 路径";
            this.lblJdk.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtJdkPath
            // 
            this.txtJdkPath.Location = new System.Drawing.Point(116, 52);
            this.txtJdkPath.Name = "txtJdkPath";
            this.txtJdkPath.Size = new System.Drawing.Size(345, 21);
            this.txtJdkPath.TabIndex = 4;
            // 
            // btnBrowseJdk
            // 
            this.btnBrowseJdk.Location = new System.Drawing.Point(467, 51);
            this.btnBrowseJdk.Name = "btnBrowseJdk";
            this.btnBrowseJdk.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseJdk.TabIndex = 5;
            this.btnBrowseJdk.Text = "浏览...";
            this.btnBrowseJdk.UseVisualStyleBackColor = true;
            this.btnBrowseJdk.Click += new System.EventHandler(this.BtnBrowseJdk_Click);
            // 
            // lblApksigner
            // 
            this.lblApksigner.AutoSize = true;
            this.lblApksigner.Location = new System.Drawing.Point(7, 91);
            this.lblApksigner.Name = "lblApksigner";
            this.lblApksigner.Size = new System.Drawing.Size(89, 12);
            this.lblApksigner.TabIndex = 6;
            this.lblApksigner.Text = "apksigner 路径";
            this.lblApksigner.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtApksignerPath
            // 
            this.txtApksignerPath.Location = new System.Drawing.Point(116, 87);
            this.txtApksignerPath.Name = "txtApksignerPath";
            this.txtApksignerPath.Size = new System.Drawing.Size(345, 21);
            this.txtApksignerPath.TabIndex = 7;
            // 
            // btnBrowseApksigner
            // 
            this.btnBrowseApksigner.Location = new System.Drawing.Point(467, 86);
            this.btnBrowseApksigner.Name = "btnBrowseApksigner";
            this.btnBrowseApksigner.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseApksigner.TabIndex = 8;
            this.btnBrowseApksigner.Text = "浏览...";
            this.btnBrowseApksigner.UseVisualStyleBackColor = true;
            this.btnBrowseApksigner.Click += new System.EventHandler(this.BtnBrowseApksigner_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(386, 149);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 9;
            this.btnOk.Text = "确定";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(467, 149);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAutoDetect
            // 
            this.btnAutoDetect.Location = new System.Drawing.Point(14, 149);
            this.btnAutoDetect.Name = "btnAutoDetect";
            this.btnAutoDetect.Size = new System.Drawing.Size(75, 23);
            this.btnAutoDetect.TabIndex = 11;
            this.btnAutoDetect.Text = "自动检测";
            this.btnAutoDetect.UseVisualStyleBackColor = true;
            this.btnAutoDetect.Click += new System.EventHandler(this.BtnAutoDetect_Click);
            // 
            // cbRenameTemp
            // 
            this.cbRenameTemp.AutoSize = true;
            this.cbRenameTemp.Location = new System.Drawing.Point(113, 124);
            this.cbRenameTemp.Name = "cbRenameTemp";
            this.cbRenameTemp.Size = new System.Drawing.Size(252, 16);
            this.cbRenameTemp.TabIndex = 12;
            this.cbRenameTemp.Text = "临时重命名 APK（加载特殊文件名时有用）";
            this.cbRenameTemp.UseVisualStyleBackColor = true;
            // 
            // ConfigPathForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(556, 184);
            this.Controls.Add(this.cbRenameTemp);
            this.Controls.Add(this.btnAutoDetect);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnBrowseApksigner);
            this.Controls.Add(this.txtApksignerPath);
            this.Controls.Add(this.lblApksigner);
            this.Controls.Add(this.btnBrowseJdk);
            this.Controls.Add(this.txtJdkPath);
            this.Controls.Add(this.lblJdk);
            this.Controls.Add(this.btnBrowseAapt);
            this.Controls.Add(this.txtAaptPath);
            this.Controls.Add(this.lblAapt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigPathForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "配置工具路径";
            this.Load += new System.EventHandler(this.ConfigPathForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAapt;
        private System.Windows.Forms.TextBox txtAaptPath;
        private System.Windows.Forms.Button btnBrowseAapt;
        private System.Windows.Forms.Label lblJdk;
        private System.Windows.Forms.TextBox txtJdkPath;
        private System.Windows.Forms.Button btnBrowseJdk;
        private System.Windows.Forms.Label lblApksigner;
        private System.Windows.Forms.TextBox txtApksignerPath;
        private System.Windows.Forms.Button btnBrowseApksigner;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAutoDetect;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.CheckBox cbRenameTemp;
    }
}
