namespace ApkInfoViewer
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.软件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.配置工具路径ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.切换语言ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem_assoc = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_disassoc = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemExit = new System.Windows.Forms.ToolStripMenuItem();
            this.文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.打开文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.文件重命名ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.批量重命名ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.工具ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.给APK签名ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.创建签名ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.原始信息输出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.生成报告精简ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.生成报告详细ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem_opt = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_Batchopt = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemHash = new System.Windows.Forms.ToolStripMenuItem();
            this.帮助ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.关于本软件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_update = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem_google = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_qq = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem_virustotal = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.tabControlDetails = new System.Windows.Forms.TabControl();
            this.contextMenuCopy = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.复制选中项ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPageOther = new System.Windows.Forms.TabPage();
            this.listViewOther = new System.Windows.Forms.ListView();
            this.columnHeaderKey = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPagePermissions = new System.Windows.Forms.TabPage();
            this.listViewPermissions = new System.Windows.Forms.ListView();
            this.columnHeaderNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPermName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPermDesc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPageSignature = new System.Windows.Forms.TabPage();
            this.txtSignature = new System.Windows.Forms.TextBox();
            this.tabPageFeatures = new System.Windows.Forms.TabPage();
            this.listViewFeatures = new System.Windows.Forms.ListView();
            this.columnHeaderFeatNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderFeatAttr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderFeatName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPageProperties = new System.Windows.Forms.TabPage();
            this.listViewProperties = new System.Windows.Forms.ListView();
            this.columnHeaderPropNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPropName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPropDesc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPageActivities = new System.Windows.Forms.TabPage();
            this.listViewActivity = new System.Windows.Forms.ListView();
            this.columnHeaderANo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderAExported = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderAName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPageHash = new System.Windows.Forms.TabPage();
            this.txtHash = new System.Windows.Forms.TextBox();
            this.panelTop = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtMinSdk = new System.Windows.Forms.TextBox();
            this.lblMinSdk = new System.Windows.Forms.Label();
            this.pictureBoxIcon = new System.Windows.Forms.PictureBox();
            this.txtCompileSdk = new System.Windows.Forms.TextBox();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.txtBuildTime = new System.Windows.Forms.TextBox();
            this.lblCompileSdk = new System.Windows.Forms.Label();
            this.btnCopyNativeCode = new System.Windows.Forms.Button();
            this.txtVersionCode = new System.Windows.Forms.TextBox();
            this.txtNativeCode = new System.Windows.Forms.TextBox();
            this.lblNativeCode = new System.Windows.Forms.Label();
            this.cboLanguage = new System.Windows.Forms.ComboBox();
            this.lblBuildTime = new System.Windows.Forms.Label();
            this.lblPackageName = new System.Windows.Forms.Label();
            this.lblSdkVersion = new System.Windows.Forms.Label();
            this.btnCopySdkVersion = new System.Windows.Forms.Button();
            this.lblVersionCode = new System.Windows.Forms.Label();
            this.txtAppName = new System.Windows.Forms.TextBox();
            this.txtVersion = new System.Windows.Forms.TextBox();
            this.txtSdkVersion = new System.Windows.Forms.TextBox();
            this.txtPackageName = new System.Windows.Forms.TextBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.btnCopyPackage = new System.Windows.Forms.Button();
            this.btnCopyAppName = new System.Windows.Forms.Button();
            this.btnCopyVersion = new System.Windows.Forms.Button();
            this.btnCopyMinSdk = new System.Windows.Forms.Button();
            this.btnCopyCompileSdk = new System.Windows.Forms.Button();
            this.btnCopyBuildTime = new System.Windows.Forms.Button();
            this.btnCopyVersionCode = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.panelDetails.SuspendLayout();
            this.tabControlDetails.SuspendLayout();
            this.contextMenuCopy.SuspendLayout();
            this.tabPageOther.SuspendLayout();
            this.tabPagePermissions.SuspendLayout();
            this.tabPageSignature.SuspendLayout();
            this.tabPageFeatures.SuspendLayout();
            this.tabPageProperties.SuspendLayout();
            this.tabPageActivities.SuspendLayout();
            this.tabPageHash.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.软件ToolStripMenuItem,
            this.文件ToolStripMenuItem,
            this.工具ToolStripMenuItem,
            this.帮助ToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(959, 25);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // 软件ToolStripMenuItem
            // 
            this.软件ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.配置工具路径ToolStripMenuItem,
            this.切换语言ToolStripMenuItem,
            this.toolStripSeparator5,
            this.toolStripMenuItem_assoc,
            this.toolStripMenuItem_disassoc,
            this.toolStripSeparator6,
            this.toolStripMenuItemExit});
            this.软件ToolStripMenuItem.Name = "软件ToolStripMenuItem";
            this.软件ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.软件ToolStripMenuItem.Text = "软件";
            // 
            // 配置工具路径ToolStripMenuItem
            // 
            this.配置工具路径ToolStripMenuItem.Name = "配置工具路径ToolStripMenuItem";
            this.配置工具路径ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.配置工具路径ToolStripMenuItem.Text = "配置工具路径";
            this.配置工具路径ToolStripMenuItem.Click += new System.EventHandler(this.配置工具路径ToolStripMenuItem_Click);
            // 
            // 切换语言ToolStripMenuItem
            // 
            this.切换语言ToolStripMenuItem.Name = "切换语言ToolStripMenuItem";
            this.切换语言ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.切换语言ToolStripMenuItem.Text = "切换语言";
            this.切换语言ToolStripMenuItem.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.切换语言ToolStripMenuItem_DropDownItemClicked);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(145, 6);
            // 
            // toolStripMenuItem_assoc
            // 
            this.toolStripMenuItem_assoc.Name = "toolStripMenuItem_assoc";
            this.toolStripMenuItem_assoc.Size = new System.Drawing.Size(148, 22);
            this.toolStripMenuItem_assoc.Text = "关联扩展名";
            this.toolStripMenuItem_assoc.Click += new System.EventHandler(this.ToolStripMenuItem_assoc_Click);
            // 
            // toolStripMenuItem_disassoc
            // 
            this.toolStripMenuItem_disassoc.Name = "toolStripMenuItem_disassoc";
            this.toolStripMenuItem_disassoc.Size = new System.Drawing.Size(148, 22);
            this.toolStripMenuItem_disassoc.Text = "取消关联";
            this.toolStripMenuItem_disassoc.Click += new System.EventHandler(this.ToolStripMenuItem_disassoc_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(145, 6);
            // 
            // toolStripMenuItemExit
            // 
            this.toolStripMenuItemExit.Name = "toolStripMenuItemExit";
            this.toolStripMenuItemExit.Size = new System.Drawing.Size(148, 22);
            this.toolStripMenuItemExit.Text = "退出";
            this.toolStripMenuItemExit.Click += new System.EventHandler(this.ToolStripMenuItemExit_Click);
            // 
            // 文件ToolStripMenuItem
            // 
            this.文件ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.打开文件ToolStripMenuItem,
            this.文件重命名ToolStripMenuItem,
            this.批量重命名ToolStripMenuItem});
            this.文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
            this.文件ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.文件ToolStripMenuItem.Text = "文件";
            // 
            // 打开文件ToolStripMenuItem
            // 
            this.打开文件ToolStripMenuItem.Name = "打开文件ToolStripMenuItem";
            this.打开文件ToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.打开文件ToolStripMenuItem.Size = new System.Drawing.Size(171, 22);
            this.打开文件ToolStripMenuItem.Text = "打开文件";
            this.打开文件ToolStripMenuItem.Click += new System.EventHandler(this.打开文件ToolStripMenuItem_Click);
            // 
            // 文件重命名ToolStripMenuItem
            // 
            this.文件重命名ToolStripMenuItem.Name = "文件重命名ToolStripMenuItem";
            this.文件重命名ToolStripMenuItem.Size = new System.Drawing.Size(171, 22);
            this.文件重命名ToolStripMenuItem.Text = "文件重命名";
            this.文件重命名ToolStripMenuItem.Click += new System.EventHandler(this.文件重命名ToolStripMenuItem_Click);
            // 
            // 批量重命名ToolStripMenuItem
            // 
            this.批量重命名ToolStripMenuItem.Name = "批量重命名ToolStripMenuItem";
            this.批量重命名ToolStripMenuItem.Size = new System.Drawing.Size(171, 22);
            this.批量重命名ToolStripMenuItem.Text = "批量重命名";
            this.批量重命名ToolStripMenuItem.Click += new System.EventHandler(this.批量重命名ToolStripMenuItem_Click);
            // 
            // 工具ToolStripMenuItem
            // 
            this.工具ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.给APK签名ToolStripMenuItem,
            this.创建签名ToolStripMenuItem,
            this.原始信息输出ToolStripMenuItem,
            this.toolStripSeparator3,
            this.生成报告精简ToolStripMenuItem,
            this.生成报告详细ToolStripMenuItem,
            this.toolStripSeparator1,
            this.toolStripMenuItem_opt,
            this.toolStripMenuItem_Batchopt,
            this.toolStripSeparator7,
            this.toolStripMenuItemHash});
            this.工具ToolStripMenuItem.Name = "工具ToolStripMenuItem";
            this.工具ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.工具ToolStripMenuItem.Text = "工具";
            // 
            // 给APK签名ToolStripMenuItem
            // 
            this.给APK签名ToolStripMenuItem.Name = "给APK签名ToolStripMenuItem";
            this.给APK签名ToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.给APK签名ToolStripMenuItem.Text = "给APK签名";
            this.给APK签名ToolStripMenuItem.Click += new System.EventHandler(this.给APK签名ToolStripMenuItem_Click);
            // 
            // 创建签名ToolStripMenuItem
            // 
            this.创建签名ToolStripMenuItem.Name = "创建签名ToolStripMenuItem";
            this.创建签名ToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.创建签名ToolStripMenuItem.Text = "创建签名";
            this.创建签名ToolStripMenuItem.Click += new System.EventHandler(this.创建签名ToolStripMenuItem_Click);
            // 
            // 原始信息输出ToolStripMenuItem
            // 
            this.原始信息输出ToolStripMenuItem.Name = "原始信息输出ToolStripMenuItem";
            this.原始信息输出ToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.原始信息输出ToolStripMenuItem.Text = "原始信息输出";
            this.原始信息输出ToolStripMenuItem.Click += new System.EventHandler(this.原始信息输出ToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(186, 6);
            // 
            // 生成报告精简ToolStripMenuItem
            // 
            this.生成报告精简ToolStripMenuItem.Name = "生成报告精简ToolStripMenuItem";
            this.生成报告精简ToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.生成报告精简ToolStripMenuItem.Text = "生成报告（精简）";
            this.生成报告精简ToolStripMenuItem.Click += new System.EventHandler(this.生成报告精简ToolStripMenuItem_Click);
            // 
            // 生成报告详细ToolStripMenuItem
            // 
            this.生成报告详细ToolStripMenuItem.Name = "生成报告详细ToolStripMenuItem";
            this.生成报告详细ToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.生成报告详细ToolStripMenuItem.Text = "生成报告（详细）";
            this.生成报告详细ToolStripMenuItem.Click += new System.EventHandler(this.生成报告详细ToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(186, 6);
            // 
            // toolStripMenuItem_opt
            // 
            this.toolStripMenuItem_opt.Name = "toolStripMenuItem_opt";
            this.toolStripMenuItem_opt.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem_opt.Text = "使用 aapt2 优化";
            this.toolStripMenuItem_opt.Click += new System.EventHandler(this.ToolStripMenuItem_opt_Click);
            // 
            // toolStripMenuItem_Batchopt
            // 
            this.toolStripMenuItem_Batchopt.Name = "toolStripMenuItem_Batchopt";
            this.toolStripMenuItem_Batchopt.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem_Batchopt.Text = "使用 aapt2 批量优化";
            this.toolStripMenuItem_Batchopt.Click += new System.EventHandler(this.ToolStripMenuItem_Batchopt_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(186, 6);
            // 
            // toolStripMenuItemHash
            // 
            this.toolStripMenuItemHash.Name = "toolStripMenuItemHash";
            this.toolStripMenuItemHash.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItemHash.Text = "计算哈希值";
            this.toolStripMenuItemHash.Click += new System.EventHandler(this.ToolStripMenuItemHash_Click);
            // 
            // 帮助ToolStripMenuItem
            // 
            this.帮助ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.关于本软件ToolStripMenuItem,
            this.toolStripMenuItem_update,
            this.toolStripSeparator2,
            this.toolStripMenuItem_google,
            this.toolStripMenuItem_qq,
            this.toolStripSeparator4,
            this.toolStripMenuItem_virustotal});
            this.帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            this.帮助ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.帮助ToolStripMenuItem.Text = "帮助";
            // 
            // 关于本软件ToolStripMenuItem
            // 
            this.关于本软件ToolStripMenuItem.Name = "关于本软件ToolStripMenuItem";
            this.关于本软件ToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.关于本软件ToolStripMenuItem.Text = "关于本软件";
            this.关于本软件ToolStripMenuItem.Click += new System.EventHandler(this.关于本软件ToolStripMenuItem_Click);
            // 
            // toolStripMenuItem_update
            // 
            this.toolStripMenuItem_update.Name = "toolStripMenuItem_update";
            this.toolStripMenuItem_update.Size = new System.Drawing.Size(183, 22);
            this.toolStripMenuItem_update.Text = "检查软件更新";
            this.toolStripMenuItem_update.Click += new System.EventHandler(this.ToolStripMenuItem_update_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(180, 6);
            // 
            // toolStripMenuItem_google
            // 
            this.toolStripMenuItem_google.Name = "toolStripMenuItem_google";
            this.toolStripMenuItem_google.Size = new System.Drawing.Size(183, 22);
            this.toolStripMenuItem_google.Text = "前往 Google Play";
            this.toolStripMenuItem_google.Click += new System.EventHandler(this.ToolStripMenuItem_google_Click);
            // 
            // toolStripMenuItem_qq
            // 
            this.toolStripMenuItem_qq.Name = "toolStripMenuItem_qq";
            this.toolStripMenuItem_qq.Size = new System.Drawing.Size(183, 22);
            this.toolStripMenuItem_qq.Text = "前往 应用宝商店";
            this.toolStripMenuItem_qq.Click += new System.EventHandler(this.ToolStripMenuItem_qq_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(180, 6);
            // 
            // toolStripMenuItem_virustotal
            // 
            this.toolStripMenuItem_virustotal.Name = "toolStripMenuItem_virustotal";
            this.toolStripMenuItem_virustotal.Size = new System.Drawing.Size(183, 22);
            this.toolStripMenuItem_virustotal.Text = "Virustotal 在线查毒";
            this.toolStripMenuItem_virustotal.Click += new System.EventHandler(this.ToolStripMenuItem_virustotal_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel,
            this.toolStripProgressBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 658);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(959, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(842, 17);
            this.toolStripStatusLabel.Spring = true;
            this.toolStripStatusLabel.Text = "就绪 - 请拖入APK文件或点击菜单打开文件";
            this.toolStripStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripProgressBar
            // 
            this.toolStripProgressBar.Name = "toolStripProgressBar";
            this.toolStripProgressBar.Size = new System.Drawing.Size(100, 16);
            // 
            // panelDetails
            // 
            this.panelDetails.Controls.Add(this.tabControlDetails);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetails.Location = new System.Drawing.Point(0, 236);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Padding = new System.Windows.Forms.Padding(10, 0, 10, 10);
            this.panelDetails.Size = new System.Drawing.Size(959, 422);
            this.panelDetails.TabIndex = 4;
            // 
            // tabControlDetails
            // 
            this.tabControlDetails.ContextMenuStrip = this.contextMenuCopy;
            this.tabControlDetails.Controls.Add(this.tabPageOther);
            this.tabControlDetails.Controls.Add(this.tabPagePermissions);
            this.tabControlDetails.Controls.Add(this.tabPageSignature);
            this.tabControlDetails.Controls.Add(this.tabPageFeatures);
            this.tabControlDetails.Controls.Add(this.tabPageProperties);
            this.tabControlDetails.Controls.Add(this.tabPageActivities);
            this.tabControlDetails.Controls.Add(this.tabPageHash);
            this.tabControlDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlDetails.Location = new System.Drawing.Point(10, 0);
            this.tabControlDetails.Name = "tabControlDetails";
            this.tabControlDetails.SelectedIndex = 0;
            this.tabControlDetails.Size = new System.Drawing.Size(939, 412);
            this.tabControlDetails.TabIndex = 0;
            // 
            // contextMenuCopy
            // 
            this.contextMenuCopy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.复制选中项ToolStripMenuItem});
            this.contextMenuCopy.Name = "contextMenuCopy";
            this.contextMenuCopy.Size = new System.Drawing.Size(137, 26);
            this.contextMenuCopy.Opening += new System.ComponentModel.CancelEventHandler(this.ContextMenuCopy_Opening);
            // 
            // 复制选中项ToolStripMenuItem
            // 
            this.复制选中项ToolStripMenuItem.Name = "复制选中项ToolStripMenuItem";
            this.复制选中项ToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
            this.复制选中项ToolStripMenuItem.Text = "复制选中项";
            this.复制选中项ToolStripMenuItem.Click += new System.EventHandler(this.复制选中项ToolStripMenuItem_Click);
            // 
            // tabPageOther
            // 
            this.tabPageOther.Controls.Add(this.listViewOther);
            this.tabPageOther.Location = new System.Drawing.Point(4, 22);
            this.tabPageOther.Name = "tabPageOther";
            this.tabPageOther.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOther.Size = new System.Drawing.Size(931, 386);
            this.tabPageOther.TabIndex = 0;
            this.tabPageOther.Text = "其他信息";
            this.tabPageOther.UseVisualStyleBackColor = true;
            // 
            // listViewOther
            // 
            this.listViewOther.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderKey,
            this.columnHeaderValue});
            this.listViewOther.ContextMenuStrip = this.contextMenuCopy;
            this.listViewOther.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewOther.FullRowSelect = true;
            this.listViewOther.HideSelection = false;
            this.listViewOther.Location = new System.Drawing.Point(3, 3);
            this.listViewOther.Name = "listViewOther";
            this.listViewOther.Size = new System.Drawing.Size(925, 380);
            this.listViewOther.TabIndex = 0;
            this.listViewOther.UseCompatibleStateImageBehavior = false;
            this.listViewOther.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderKey
            // 
            this.columnHeaderKey.Text = "项目";
            this.columnHeaderKey.Width = 200;
            // 
            // columnHeaderValue
            // 
            this.columnHeaderValue.Text = "值";
            this.columnHeaderValue.Width = 700;
            // 
            // tabPagePermissions
            // 
            this.tabPagePermissions.Controls.Add(this.listViewPermissions);
            this.tabPagePermissions.Location = new System.Drawing.Point(4, 22);
            this.tabPagePermissions.Name = "tabPagePermissions";
            this.tabPagePermissions.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePermissions.Size = new System.Drawing.Size(931, 386);
            this.tabPagePermissions.TabIndex = 1;
            this.tabPagePermissions.Text = "权限列表";
            this.tabPagePermissions.UseVisualStyleBackColor = true;
            // 
            // listViewPermissions
            // 
            this.listViewPermissions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderNo,
            this.columnHeaderPermName,
            this.columnHeaderPermDesc});
            this.listViewPermissions.ContextMenuStrip = this.contextMenuCopy;
            this.listViewPermissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewPermissions.FullRowSelect = true;
            this.listViewPermissions.HideSelection = false;
            this.listViewPermissions.Location = new System.Drawing.Point(3, 3);
            this.listViewPermissions.Name = "listViewPermissions";
            this.listViewPermissions.Size = new System.Drawing.Size(925, 380);
            this.listViewPermissions.TabIndex = 1;
            this.listViewPermissions.UseCompatibleStateImageBehavior = false;
            this.listViewPermissions.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderNo
            // 
            this.columnHeaderNo.Text = "序号";
            this.columnHeaderNo.Width = 50;
            // 
            // columnHeaderPermName
            // 
            this.columnHeaderPermName.Text = "权限名称";
            this.columnHeaderPermName.Width = 400;
            // 
            // columnHeaderPermDesc
            // 
            this.columnHeaderPermDesc.Text = "权限说明";
            this.columnHeaderPermDesc.Width = 450;
            // 
            // tabPageSignature
            // 
            this.tabPageSignature.Controls.Add(this.txtSignature);
            this.tabPageSignature.Location = new System.Drawing.Point(4, 22);
            this.tabPageSignature.Name = "tabPageSignature";
            this.tabPageSignature.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSignature.Size = new System.Drawing.Size(931, 386);
            this.tabPageSignature.TabIndex = 2;
            this.tabPageSignature.Text = "签名信息";
            this.tabPageSignature.UseVisualStyleBackColor = true;
            // 
            // txtSignature
            // 
            this.txtSignature.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSignature.Location = new System.Drawing.Point(3, 3);
            this.txtSignature.Multiline = true;
            this.txtSignature.Name = "txtSignature";
            this.txtSignature.ReadOnly = true;
            this.txtSignature.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSignature.Size = new System.Drawing.Size(925, 380);
            this.txtSignature.TabIndex = 0;
            this.txtSignature.WordWrap = false;
            // 
            // tabPageFeatures
            // 
            this.tabPageFeatures.Controls.Add(this.listViewFeatures);
            this.tabPageFeatures.Location = new System.Drawing.Point(4, 22);
            this.tabPageFeatures.Name = "tabPageFeatures";
            this.tabPageFeatures.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageFeatures.Size = new System.Drawing.Size(931, 386);
            this.tabPageFeatures.TabIndex = 3;
            this.tabPageFeatures.Text = "功能依赖";
            this.tabPageFeatures.UseVisualStyleBackColor = true;
            // 
            // listViewFeatures
            // 
            this.listViewFeatures.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderFeatNo,
            this.columnHeaderFeatAttr,
            this.columnHeaderFeatName});
            this.listViewFeatures.ContextMenuStrip = this.contextMenuCopy;
            this.listViewFeatures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewFeatures.FullRowSelect = true;
            this.listViewFeatures.HideSelection = false;
            this.listViewFeatures.Location = new System.Drawing.Point(3, 3);
            this.listViewFeatures.Name = "listViewFeatures";
            this.listViewFeatures.Size = new System.Drawing.Size(925, 380);
            this.listViewFeatures.TabIndex = 2;
            this.listViewFeatures.UseCompatibleStateImageBehavior = false;
            this.listViewFeatures.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderFeatNo
            // 
            this.columnHeaderFeatNo.Text = "序号";
            this.columnHeaderFeatNo.Width = 50;
            // 
            // columnHeaderFeatAttr
            // 
            this.columnHeaderFeatAttr.Text = "需求类型";
            this.columnHeaderFeatAttr.Width = 200;
            // 
            // columnHeaderFeatName
            // 
            this.columnHeaderFeatName.Text = "功能名称";
            this.columnHeaderFeatName.Width = 650;
            // 
            // tabPageProperties
            // 
            this.tabPageProperties.Controls.Add(this.listViewProperties);
            this.tabPageProperties.Location = new System.Drawing.Point(4, 22);
            this.tabPageProperties.Name = "tabPageProperties";
            this.tabPageProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageProperties.Size = new System.Drawing.Size(931, 386);
            this.tabPageProperties.TabIndex = 1;
            this.tabPageProperties.Text = "属性列表";
            this.tabPageProperties.UseVisualStyleBackColor = true;
            // 
            // listViewProperties
            // 
            this.listViewProperties.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderPropNo,
            this.columnHeaderPropName,
            this.columnHeaderPropDesc});
            this.listViewProperties.ContextMenuStrip = this.contextMenuCopy;
            this.listViewProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewProperties.FullRowSelect = true;
            this.listViewProperties.HideSelection = false;
            this.listViewProperties.Location = new System.Drawing.Point(3, 3);
            this.listViewProperties.Name = "listViewProperties";
            this.listViewProperties.Size = new System.Drawing.Size(925, 380);
            this.listViewProperties.TabIndex = 1;
            this.listViewProperties.UseCompatibleStateImageBehavior = false;
            this.listViewProperties.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderPropNo
            // 
            this.columnHeaderPropNo.Text = "序号";
            this.columnHeaderPropNo.Width = 50;
            // 
            // columnHeaderPropName
            // 
            this.columnHeaderPropName.Text = "属性名称";
            this.columnHeaderPropName.Width = 375;
            // 
            // columnHeaderPropDesc
            // 
            this.columnHeaderPropDesc.Text = "属性说明";
            this.columnHeaderPropDesc.Width = 455;
            // 
            // tabPageActivities
            // 
            this.tabPageActivities.Controls.Add(this.listViewActivity);
            this.tabPageActivities.Location = new System.Drawing.Point(4, 22);
            this.tabPageActivities.Name = "tabPageActivities";
            this.tabPageActivities.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageActivities.Size = new System.Drawing.Size(931, 386);
            this.tabPageActivities.TabIndex = 5;
            this.tabPageActivities.Text = "活动入口";
            this.tabPageActivities.UseVisualStyleBackColor = true;
            // 
            // listViewActivity
            // 
            this.listViewActivity.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderANo,
            this.columnHeaderAExported,
            this.columnHeaderAName});
            this.listViewActivity.ContextMenuStrip = this.contextMenuCopy;
            this.listViewActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewActivity.FullRowSelect = true;
            this.listViewActivity.HideSelection = false;
            this.listViewActivity.Location = new System.Drawing.Point(3, 3);
            this.listViewActivity.Name = "listViewActivity";
            this.listViewActivity.Size = new System.Drawing.Size(925, 380);
            this.listViewActivity.TabIndex = 3;
            this.listViewActivity.UseCompatibleStateImageBehavior = false;
            this.listViewActivity.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderANo
            // 
            this.columnHeaderANo.Text = "序号";
            this.columnHeaderANo.Width = 50;
            // 
            // columnHeaderAExported
            // 
            this.columnHeaderAExported.Text = "可导出";
            this.columnHeaderAExported.Width = 130;
            // 
            // columnHeaderAName
            // 
            this.columnHeaderAName.Text = "活动名称";
            this.columnHeaderAName.Width = 720;
            // 
            // tabPageHash
            // 
            this.tabPageHash.Controls.Add(this.txtHash);
            this.tabPageHash.Location = new System.Drawing.Point(4, 22);
            this.tabPageHash.Name = "tabPageHash";
            this.tabPageHash.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHash.Size = new System.Drawing.Size(931, 386);
            this.tabPageHash.TabIndex = 4;
            this.tabPageHash.Text = "哈希值";
            this.tabPageHash.UseVisualStyleBackColor = true;
            // 
            // txtHash
            // 
            this.txtHash.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHash.Location = new System.Drawing.Point(3, 3);
            this.txtHash.Multiline = true;
            this.txtHash.Name = "txtHash";
            this.txtHash.ReadOnly = true;
            this.txtHash.Size = new System.Drawing.Size(925, 380);
            this.txtHash.TabIndex = 0;
            this.txtHash.WordWrap = false;
            // 
            // panelTop
            // 
            this.panelTop.AllowDrop = true;
            this.panelTop.Controls.Add(this.tableLayoutPanel1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 25);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(959, 211);
            this.panelTop.TabIndex = 3;
            this.panelTop.DragDrop += new System.Windows.Forms.DragEventHandler(this.MainForm_DragDrop);
            this.panelTop.DragEnter += new System.Windows.Forms.DragEventHandler(this.MainForm_DragEnter);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 8;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 151F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3F));
            this.tableLayoutPanel1.Controls.Add(this.txtMinSdk, 5, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblMinSdk, 4, 4);
            this.tableLayoutPanel1.Controls.Add(this.pictureBoxIcon, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtCompileSdk, 5, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblAppName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblVersion, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtBuildTime, 5, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblCompileSdk, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyNativeCode, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtVersionCode, 5, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtNativeCode, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblNativeCode, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.cboLanguage, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblBuildTime, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblPackageName, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblSdkVersion, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.btnCopySdkVersion, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblVersionCode, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtAppName, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtVersion, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtSdkVersion, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtPackageName, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblLanguage, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyPackage, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyAppName, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyVersion, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyMinSdk, 6, 4);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyCompileSdk, 6, 3);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyBuildTime, 6, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnCopyVersionCode, 6, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(939, 191);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // txtMinSdk
            // 
            this.txtMinSdk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMinSdk.Location = new System.Drawing.Point(693, 147);
            this.txtMinSdk.Name = "txtMinSdk";
            this.txtMinSdk.ReadOnly = true;
            this.txtMinSdk.Size = new System.Drawing.Size(147, 21);
            this.txtMinSdk.TabIndex = 27;
            // 
            // lblMinSdk
            // 
            this.lblMinSdk.AutoSize = true;
            this.lblMinSdk.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMinSdk.Location = new System.Drawing.Point(640, 149);
            this.lblMinSdk.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblMinSdk.Name = "lblMinSdk";
            this.lblMinSdk.Size = new System.Drawing.Size(47, 28);
            this.lblMinSdk.TabIndex = 28;
            this.lblMinSdk.Text = "最低SDK";
            // 
            // pictureBoxIcon
            // 
            this.pictureBoxIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxIcon.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxIcon.Image")));
            this.pictureBoxIcon.Location = new System.Drawing.Point(3, 3);
            this.pictureBoxIcon.Name = "pictureBoxIcon";
            this.tableLayoutPanel1.SetRowSpan(this.pictureBoxIcon, 5);
            this.pictureBoxIcon.Size = new System.Drawing.Size(144, 150);
            this.pictureBoxIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxIcon.TabIndex = 0;
            this.pictureBoxIcon.TabStop = false;
            // 
            // txtCompileSdk
            // 
            this.txtCompileSdk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCompileSdk.Location = new System.Drawing.Point(693, 111);
            this.txtCompileSdk.Name = "txtCompileSdk";
            this.txtCompileSdk.ReadOnly = true;
            this.txtCompileSdk.Size = new System.Drawing.Size(147, 21);
            this.txtCompileSdk.TabIndex = 21;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAppName.Location = new System.Drawing.Point(209, 5);
            this.lblAppName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(53, 31);
            this.lblAppName.TabIndex = 2;
            this.lblAppName.Text = "应用名称";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblVersion.Location = new System.Drawing.Point(233, 41);
            this.lblVersion.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(29, 28);
            this.lblVersion.TabIndex = 7;
            this.lblVersion.Text = "版本";
            // 
            // txtBuildTime
            // 
            this.txtBuildTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBuildTime.Location = new System.Drawing.Point(693, 75);
            this.txtBuildTime.Name = "txtBuildTime";
            this.txtBuildTime.ReadOnly = true;
            this.txtBuildTime.Size = new System.Drawing.Size(147, 21);
            this.txtBuildTime.TabIndex = 15;
            // 
            // lblCompileSdk
            // 
            this.lblCompileSdk.AutoSize = true;
            this.lblCompileSdk.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCompileSdk.Location = new System.Drawing.Point(640, 113);
            this.lblCompileSdk.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblCompileSdk.Name = "lblCompileSdk";
            this.lblCompileSdk.Size = new System.Drawing.Size(47, 28);
            this.lblCompileSdk.TabIndex = 22;
            this.lblCompileSdk.Text = "编译SDK";
            // 
            // btnCopyNativeCode
            // 
            this.btnCopyNativeCode.Location = new System.Drawing.Point(504, 147);
            this.btnCopyNativeCode.Name = "btnCopyNativeCode";
            this.btnCopyNativeCode.Size = new System.Drawing.Size(58, 24);
            this.btnCopyNativeCode.TabIndex = 23;
            this.btnCopyNativeCode.Text = "复制";
            this.btnCopyNativeCode.UseVisualStyleBackColor = true;
            this.btnCopyNativeCode.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // txtVersionCode
            // 
            this.txtVersionCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVersionCode.Location = new System.Drawing.Point(693, 39);
            this.txtVersionCode.Name = "txtVersionCode";
            this.txtVersionCode.ReadOnly = true;
            this.txtVersionCode.Size = new System.Drawing.Size(147, 21);
            this.txtVersionCode.TabIndex = 9;
            // 
            // txtNativeCode
            // 
            this.txtNativeCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNativeCode.Location = new System.Drawing.Point(268, 147);
            this.txtNativeCode.Name = "txtNativeCode";
            this.txtNativeCode.ReadOnly = true;
            this.txtNativeCode.Size = new System.Drawing.Size(230, 21);
            this.txtNativeCode.TabIndex = 24;
            // 
            // lblNativeCode
            // 
            this.lblNativeCode.AutoSize = true;
            this.lblNativeCode.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblNativeCode.Location = new System.Drawing.Point(209, 149);
            this.lblNativeCode.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblNativeCode.Name = "lblNativeCode";
            this.lblNativeCode.Size = new System.Drawing.Size(53, 28);
            this.lblNativeCode.TabIndex = 25;
            this.lblNativeCode.Text = "原生架构";
            // 
            // cboLanguage
            // 
            this.cboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLanguage.FormattingEnabled = true;
            this.cboLanguage.Location = new System.Drawing.Point(693, 3);
            this.cboLanguage.Name = "cboLanguage";
            this.cboLanguage.Size = new System.Drawing.Size(104, 20);
            this.cboLanguage.TabIndex = 4;
            this.cboLanguage.SelectedIndexChanged += new System.EventHandler(this.CboLanguage_SelectedIndexChanged);
            // 
            // lblBuildTime
            // 
            this.lblBuildTime.AutoSize = true;
            this.lblBuildTime.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblBuildTime.Location = new System.Drawing.Point(634, 77);
            this.lblBuildTime.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblBuildTime.Name = "lblBuildTime";
            this.lblBuildTime.Size = new System.Drawing.Size(53, 28);
            this.lblBuildTime.TabIndex = 16;
            this.lblBuildTime.Text = "构建时间";
            // 
            // lblPackageName
            // 
            this.lblPackageName.AutoSize = true;
            this.lblPackageName.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblPackageName.Location = new System.Drawing.Point(233, 77);
            this.lblPackageName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblPackageName.Name = "lblPackageName";
            this.lblPackageName.Size = new System.Drawing.Size(29, 28);
            this.lblPackageName.TabIndex = 13;
            this.lblPackageName.Text = "包名";
            // 
            // lblSdkVersion
            // 
            this.lblSdkVersion.AutoSize = true;
            this.lblSdkVersion.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSdkVersion.Location = new System.Drawing.Point(215, 113);
            this.lblSdkVersion.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblSdkVersion.Name = "lblSdkVersion";
            this.lblSdkVersion.Size = new System.Drawing.Size(47, 28);
            this.lblSdkVersion.TabIndex = 19;
            this.lblSdkVersion.Text = "目标SDK";
            // 
            // btnCopySdkVersion
            // 
            this.btnCopySdkVersion.Location = new System.Drawing.Point(504, 111);
            this.btnCopySdkVersion.Name = "btnCopySdkVersion";
            this.btnCopySdkVersion.Size = new System.Drawing.Size(58, 24);
            this.btnCopySdkVersion.TabIndex = 17;
            this.btnCopySdkVersion.Text = "复制";
            this.btnCopySdkVersion.UseVisualStyleBackColor = true;
            this.btnCopySdkVersion.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // lblVersionCode
            // 
            this.lblVersionCode.AutoSize = true;
            this.lblVersionCode.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblVersionCode.Location = new System.Drawing.Point(634, 41);
            this.lblVersionCode.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblVersionCode.Name = "lblVersionCode";
            this.lblVersionCode.Size = new System.Drawing.Size(53, 28);
            this.lblVersionCode.TabIndex = 10;
            this.lblVersionCode.Text = "版本代码";
            // 
            // txtAppName
            // 
            this.txtAppName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAppName.Location = new System.Drawing.Point(268, 3);
            this.txtAppName.Name = "txtAppName";
            this.txtAppName.ReadOnly = true;
            this.txtAppName.Size = new System.Drawing.Size(230, 21);
            this.txtAppName.TabIndex = 1;
            // 
            // txtVersion
            // 
            this.txtVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVersion.Location = new System.Drawing.Point(268, 39);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.ReadOnly = true;
            this.txtVersion.Size = new System.Drawing.Size(230, 21);
            this.txtVersion.TabIndex = 6;
            // 
            // txtSdkVersion
            // 
            this.txtSdkVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSdkVersion.Location = new System.Drawing.Point(268, 111);
            this.txtSdkVersion.Name = "txtSdkVersion";
            this.txtSdkVersion.ReadOnly = true;
            this.txtSdkVersion.Size = new System.Drawing.Size(230, 21);
            this.txtSdkVersion.TabIndex = 18;
            // 
            // txtPackageName
            // 
            this.txtPackageName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPackageName.Location = new System.Drawing.Point(268, 75);
            this.txtPackageName.Name = "txtPackageName";
            this.txtPackageName.ReadOnly = true;
            this.txtPackageName.Size = new System.Drawing.Size(230, 21);
            this.txtPackageName.TabIndex = 12;
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLanguage.Location = new System.Drawing.Point(634, 5);
            this.lblLanguage.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(53, 28);
            this.lblLanguage.TabIndex = 3;
            this.lblLanguage.Text = "应用标签";
            // 
            // btnCopyPackage
            // 
            this.btnCopyPackage.Location = new System.Drawing.Point(504, 75);
            this.btnCopyPackage.Name = "btnCopyPackage";
            this.btnCopyPackage.Size = new System.Drawing.Size(58, 24);
            this.btnCopyPackage.TabIndex = 11;
            this.btnCopyPackage.Text = "复制";
            this.btnCopyPackage.UseVisualStyleBackColor = true;
            this.btnCopyPackage.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // btnCopyAppName
            // 
            this.btnCopyAppName.Location = new System.Drawing.Point(504, 3);
            this.btnCopyAppName.Name = "btnCopyAppName";
            this.btnCopyAppName.Size = new System.Drawing.Size(58, 24);
            this.btnCopyAppName.TabIndex = 0;
            this.btnCopyAppName.Text = "复制";
            this.btnCopyAppName.UseVisualStyleBackColor = true;
            this.btnCopyAppName.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // btnCopyVersion
            // 
            this.btnCopyVersion.Location = new System.Drawing.Point(504, 39);
            this.btnCopyVersion.Name = "btnCopyVersion";
            this.btnCopyVersion.Size = new System.Drawing.Size(58, 24);
            this.btnCopyVersion.TabIndex = 5;
            this.btnCopyVersion.Text = "复制";
            this.btnCopyVersion.UseVisualStyleBackColor = true;
            this.btnCopyVersion.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // btnCopyMinSdk
            // 
            this.btnCopyMinSdk.Location = new System.Drawing.Point(846, 147);
            this.btnCopyMinSdk.Name = "btnCopyMinSdk";
            this.btnCopyMinSdk.Size = new System.Drawing.Size(58, 24);
            this.btnCopyMinSdk.TabIndex = 26;
            this.btnCopyMinSdk.Text = "复制";
            this.btnCopyMinSdk.UseVisualStyleBackColor = true;
            this.btnCopyMinSdk.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // btnCopyCompileSdk
            // 
            this.btnCopyCompileSdk.Location = new System.Drawing.Point(846, 111);
            this.btnCopyCompileSdk.Name = "btnCopyCompileSdk";
            this.btnCopyCompileSdk.Size = new System.Drawing.Size(58, 24);
            this.btnCopyCompileSdk.TabIndex = 20;
            this.btnCopyCompileSdk.Text = "复制";
            this.btnCopyCompileSdk.UseVisualStyleBackColor = true;
            this.btnCopyCompileSdk.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // btnCopyBuildTime
            // 
            this.btnCopyBuildTime.Location = new System.Drawing.Point(846, 75);
            this.btnCopyBuildTime.Name = "btnCopyBuildTime";
            this.btnCopyBuildTime.Size = new System.Drawing.Size(58, 24);
            this.btnCopyBuildTime.TabIndex = 14;
            this.btnCopyBuildTime.Text = "复制";
            this.btnCopyBuildTime.UseVisualStyleBackColor = true;
            this.btnCopyBuildTime.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // btnCopyVersionCode
            // 
            this.btnCopyVersionCode.Location = new System.Drawing.Point(846, 39);
            this.btnCopyVersionCode.Name = "btnCopyVersionCode";
            this.btnCopyVersionCode.Size = new System.Drawing.Size(58, 24);
            this.btnCopyVersionCode.TabIndex = 8;
            this.btnCopyVersionCode.Text = "复制";
            this.btnCopyVersionCode.UseVisualStyleBackColor = true;
            this.btnCopyVersionCode.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "APK文件|*.apk|所有文件|*.*";
            // 
            // MainForm
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 680);
            this.Controls.Add(this.panelDetails);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "APK信息查看器";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.MainForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.MainForm_DragEnter);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panelDetails.ResumeLayout(false);
            this.tabControlDetails.ResumeLayout(false);
            this.contextMenuCopy.ResumeLayout(false);
            this.tabPageOther.ResumeLayout(false);
            this.tabPagePermissions.ResumeLayout(false);
            this.tabPageSignature.ResumeLayout(false);
            this.tabPageSignature.PerformLayout();
            this.tabPageFeatures.ResumeLayout(false);
            this.tabPageProperties.ResumeLayout(false);
            this.tabPageActivities.ResumeLayout(false);
            this.tabPageHash.ResumeLayout(false);
            this.tabPageHash.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem 软件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 配置工具路径ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 切换语言ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 打开文件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 文件重命名ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 批量重命名ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 工具ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 给APK签名ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 创建签名ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 原始信息输出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem 生成报告精简ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 生成报告详细ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 帮助ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 关于本软件ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox pictureBoxIcon;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.TextBox txtAppName;
        private System.Windows.Forms.Button btnCopyAppName;
        private System.Windows.Forms.ComboBox cboLanguage;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.TextBox txtVersion;
        private System.Windows.Forms.Button btnCopyVersion;
        private System.Windows.Forms.Label lblVersionCode;
        private System.Windows.Forms.TextBox txtVersionCode;
        private System.Windows.Forms.Button btnCopyVersionCode;
        private System.Windows.Forms.Label lblPackageName;
        private System.Windows.Forms.TextBox txtPackageName;
        private System.Windows.Forms.Button btnCopyPackage;
        private System.Windows.Forms.Label lblBuildTime;
        private System.Windows.Forms.TextBox txtBuildTime;
        private System.Windows.Forms.Button btnCopyBuildTime;
        private System.Windows.Forms.Label lblSdkVersion;
        private System.Windows.Forms.TextBox txtSdkVersion;
        private System.Windows.Forms.Button btnCopySdkVersion;
        private System.Windows.Forms.Label lblCompileSdk;
        private System.Windows.Forms.TextBox txtCompileSdk;
        private System.Windows.Forms.Button btnCopyCompileSdk;
        private System.Windows.Forms.Label lblNativeCode;
        private System.Windows.Forms.TextBox txtNativeCode;
        private System.Windows.Forms.Button btnCopyNativeCode;
        private System.Windows.Forms.Label lblMinSdk;
        private System.Windows.Forms.TextBox txtMinSdk;
        private System.Windows.Forms.Button btnCopyMinSdk;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.TabControl tabControlDetails;
        private System.Windows.Forms.TabPage tabPageOther;
        private System.Windows.Forms.TabPage tabPagePermissions;
        private System.Windows.Forms.TabPage tabPageSignature;
        private System.Windows.Forms.TabPage tabPageFeatures;
        private System.Windows.Forms.TabPage tabPageProperties;
        private System.Windows.Forms.ListView listViewOther;
        private System.Windows.Forms.ColumnHeader columnHeaderKey;
        private System.Windows.Forms.ColumnHeader columnHeaderValue;
        private System.Windows.Forms.ListView listViewPermissions;
        private System.Windows.Forms.ListView listViewProperties;
        private System.Windows.Forms.ColumnHeader columnHeaderNo;
        private System.Windows.Forms.ColumnHeader columnHeaderPermName;
        private System.Windows.Forms.ColumnHeader columnHeaderPermDesc;
        private System.Windows.Forms.ColumnHeader columnHeaderPropName;
        private System.Windows.Forms.ColumnHeader columnHeaderPropDesc;
        private System.Windows.Forms.TextBox txtSignature;
        private System.Windows.Forms.ListView listViewFeatures;
        private System.Windows.Forms.ColumnHeader columnHeaderFeatNo;
        private System.Windows.Forms.ColumnHeader columnHeaderFeatAttr;
        private System.Windows.Forms.ColumnHeader columnHeaderFeatName;
        private System.Windows.Forms.ContextMenuStrip contextMenuCopy;
        private System.Windows.Forms.ToolStripMenuItem 复制选中项ToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_opt;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_google;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_qq;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_update;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_virustotal;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_assoc;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_disassoc;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemExit;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_Batchopt;
        private System.Windows.Forms.TabPage tabPageHash;
        private System.Windows.Forms.TextBox txtHash;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemHash;
        private System.Windows.Forms.TabPage tabPageActivities;
        private System.Windows.Forms.ListView listViewActivity;
        private System.Windows.Forms.ColumnHeader columnHeaderANo;
        private System.Windows.Forms.ColumnHeader columnHeaderAExported;
        private System.Windows.Forms.ColumnHeader columnHeaderAName;
        private System.Windows.Forms.ColumnHeader columnHeaderPropNo;
    }
}
