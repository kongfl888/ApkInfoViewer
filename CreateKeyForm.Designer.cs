namespace ApkInfoViewer
{
    partial class CreateKeyForm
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
            this.lblPath = new System.Windows.Forms.Label();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblAlias = new System.Windows.Forms.Label();
            this.txtAlias = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblValidity = new System.Windows.Forms.Label();
            this.txtValidity = new System.Windows.Forms.TextBox();
            this.lblDname = new System.Windows.Forms.Label();
            this.txtDname = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.statusInfo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblPath
            // 
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(12, 15);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(53, 12);
            this.lblPath.TabIndex = 0;
            this.lblPath.Text = "保存路径";
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(117, 12);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(328, 21);
            this.txtPath.TabIndex = 1;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(451, 11);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);
            // 
            // lblAlias
            // 
            this.lblAlias.AutoSize = true;
            this.lblAlias.Location = new System.Drawing.Point(12, 51);
            this.lblAlias.Name = "lblAlias";
            this.lblAlias.Size = new System.Drawing.Size(29, 12);
            this.lblAlias.TabIndex = 3;
            this.lblAlias.Text = "别名";
            // 
            // txtAlias
            // 
            this.txtAlias.Location = new System.Drawing.Point(117, 47);
            this.txtAlias.Name = "txtAlias";
            this.txtAlias.Size = new System.Drawing.Size(141, 21);
            this.txtAlias.TabIndex = 4;
            this.txtAlias.Text = "release";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(264, 51);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(29, 12);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "密码";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(385, 47);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(141, 21);
            this.txtPassword.TabIndex = 6;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(12, 86);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(53, 12);
            this.lblConfirm.TabIndex = 7;
            this.lblConfirm.Text = "确认密码";
            // 
            // txtConfirm
            // 
            this.txtConfirm.Location = new System.Drawing.Point(117, 82);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PasswordChar = '*';
            this.txtConfirm.Size = new System.Drawing.Size(141, 21);
            this.txtConfirm.TabIndex = 8;
            // 
            // lblValidity
            // 
            this.lblValidity.AutoSize = true;
            this.lblValidity.Location = new System.Drawing.Point(264, 86);
            this.lblValidity.Name = "lblValidity";
            this.lblValidity.Size = new System.Drawing.Size(53, 12);
            this.lblValidity.TabIndex = 9;
            this.lblValidity.Text = "有效期天";
            // 
            // txtValidity
            // 
            this.txtValidity.Location = new System.Drawing.Point(385, 82);
            this.txtValidity.Name = "txtValidity";
            this.txtValidity.Size = new System.Drawing.Size(141, 21);
            this.txtValidity.TabIndex = 10;
            this.txtValidity.Text = "36500";
            // 
            // lblDname
            // 
            this.lblDname.AutoSize = true;
            this.lblDname.Location = new System.Drawing.Point(10, 121);
            this.lblDname.Name = "lblDname";
            this.lblDname.Size = new System.Drawing.Size(65, 12);
            this.lblDname.TabIndex = 11;
            this.lblDname.Text = "颁发者信息";
            // 
            // txtDname
            // 
            this.txtDname.Location = new System.Drawing.Point(117, 117);
            this.txtDname.Name = "txtDname";
            this.txtDname.Size = new System.Drawing.Size(409, 21);
            this.txtDname.TabIndex = 12;
            this.txtDname.Text = "CN=Developer, OU=Development, O=Company, L=City, ST=State, C=CN";
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(370, 160);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 13;
            this.btnCreate.Text = "创建";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(451, 160);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "签名文件|*.keystore|JKS文件|*.jks|所有文件|*.*";
            // 
            // statusInfo
            // 
            this.statusInfo.BackColor = System.Drawing.SystemColors.Control;
            this.statusInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.statusInfo.Location = new System.Drawing.Point(12, 150);
            this.statusInfo.Multiline = true;
            this.statusInfo.Name = "statusInfo";
            this.statusInfo.ReadOnly = true;
            this.statusInfo.Size = new System.Drawing.Size(353, 43);
            this.statusInfo.TabIndex = 16;
            // 
            // CreateKeyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(538, 201);
            this.Controls.Add(this.statusInfo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtDname);
            this.Controls.Add(this.lblDname);
            this.Controls.Add(this.txtValidity);
            this.Controls.Add(this.lblValidity);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtAlias);
            this.Controls.Add(this.lblAlias);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.lblPath);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateKeyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "创建签名文件";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblAlias;
        private System.Windows.Forms.TextBox txtAlias;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblValidity;
        private System.Windows.Forms.TextBox txtValidity;
        private System.Windows.Forms.Label lblDname;
        private System.Windows.Forms.TextBox txtDname;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.TextBox statusInfo;
    }
}