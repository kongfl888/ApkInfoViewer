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
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class MainForm : Form
    {
        private readonly string[] args;
        private ApkInfo _currentApk;

        #region 多语言常量
        // 用于动态翻译的原始中文键（列头、Tab、状态栏等）
        private const string KeyTabOther = "其他信息";
        private const string KeyTabPerms = "权限列表";
        private const string KeyTabProp = "属性列表";
        private const string KeyTabActs = "活动入口";
        private const string KeyTabSign = "签名信息";
        private const string KeyTabFeats = "功能依赖";
        private const string KeyColKey = "项目";
        private const string KeyColValue = "值";
        private const string KeyColNo = "序号";
        private const string KeyColPermName = "权限名称";
        private const string KeyColPermDesc = "权限说明";
        private const string KeyColFeatAttr = "需求类型";
        private const string KeyColFeatName = "功能名称";
        private const string KeyColPropName = "属性名称";
        private const string KeyColPropDesc = "属性说明";
        private const string KeyColActName = "活动名称";
        private const string KeyColActExpt = "可导出";
        private const string KeyReady = "就绪";
        private const string KeyAppTitle = "APK信息查看器";
        private const string KeyDragHint = "请拖入APK文件或点击菜单打开文件";
        private const string KeyLoaded = "已加载：";
        private const string KeyError = "错误";
        private const string KeyApkFiles = "APK文件";
        private const string KeyAabFiles = "AAB文件";
        private const string KeyXapkFiles = "XAPK文件";
        private const string KeyApksFiles = "APKS文件";
        private const string KeyAllFiles = "所有文件";
        private const string KeyPlsSelectApk = "请选择APK文件";
        private const string KeyLoadFailed = "加载失败";
        private const string KeyCopiedClip = "已复制到剪贴板";
        private const string KeyCopiedSel = "已复制选中内容";
        private const string KeyPlsOpenApkFirst = "请先打开一个APK文件";
        private const string KeyRename = "重命名";
        private const string KeyRenamePrompt = "请输入新的文件名（不含扩展名）：";
        private const string KeyNamingRule = "当前命名规则：";
        private const string KeyRenameSuccess = "重命名成功：";
        private const string KeyRenameFailed = "重命名失败：";
        private const string KeyOptimizeSuccess = "优化成功：";
        private const string KeyOptimizeFailed = "优化失败：";
        private const string KeyOk = "确定";
        private const string KeyCancel = "取消";
        private const string KeyTxtFiles = "文本文件";
        private const string KeyRawExported = "原始信息已导出";
        private const string KeyOptimizeApk = "一旦使用 aapt2 优化 APK，所有的签名都会被移除，确定继续？";
        private const string KeyUnspecified = "未指定";
        private const string KeyNone = "无";
        private const string KeyYes = "是";
        private const string KeyNo = "否";
        private const string KeyNotDetected = "未检出";
        private const string KeyOpenBrowserFailed = "打开浏览器失败：";
        private const string KeyCheckUpdate = "检查软件更新需要连接Github，如果你的网络不允许该连接，很有可能无法获取最新版本信息，是否继续？";
        private const string KeyCheckNoNewVersion = "不需要更新";
        private const string KeyCheckNewVersion = "发现新版本：{0}，是否前往下载？";
        private const string KeyAssocConfirm = "关联APK文件后，双击APK文件将会使用本软件打开，是否继续？";
        private const string KeyAssocSuccess = "已成功关联扩展名，但你可能需要手动将其设置为本程序";
        private const string KeyAssocAdmin = "如果注册不理想，请考虑使用管理员运行再关联文件扩展名";
        private const string KeyDisassocConfirm = "取消关联后，双击APK文件将不再使用本软件打开，是否继续？";
        private const string KeyDisassocSuccess = "已成功取消文件关联";

        // 报告字段键（用于多语言翻译）
        private const string KeyRptAppName = "应用名称";
        private const string KeyRptVersion = "版本";
        private const string KeyRptVersionCode = "版本代码";
        private const string KeyRptPkgName = "包名";
        private const string KeyRptTargetSdk = "目标SDK";
        private const string KeyRptMinSdk = "最低SDK";
        private const string KeyRptNativeArch = "原生架构";
        private const string KeyRptLaunchableActivity = "启动入口";
        private const string KeyRptLabelCount = "多语言标签数";
        private const string KeyRptBuildTime = "构建时间";
        private const string KeyRptHasSignature = "是否存在签名信息";
        private const string KeyRptHasProtected = "是否加固";
        private const string KeyRptSupportsScreens = "支持屏幕尺寸";
        private const string KeyRptDensity = "屏幕密度";
        private const string KeyRptIcon = "icon";
        private const string KeyRptSupportsTv = "支持TV";
        private const string KeyRptIsGame = "游戏应用";
        private const string KeyRptPermCount = "权限数量";
        private const string KeyRptLocales = "本地化语言";
        private const string KeyRptFeatureCount = "功能依赖数";
        private const string KeyRptPermList = "权限列表";
        private const string KeyRptFeatureList = "功能依赖列表";
        private const string KeyRptPropertyList = "属性列表";
        private const string KeyRptPropertyCount = "属性数量";
        private const string KeyRptActivities = "活动入口";
        private const string KeyRptActivityCount = "活动入口数量";
        private const string KeyRptSignatureInfo = "签名信息";
        private const string KeyRptReportSaved = "报告已保存";
        private const string KeyRptReportFiles = "报告文件";
        #endregion

        public MainForm() : this(new string[0])
        {
        }

        public MainForm(string[] _args)
        {
            args = _args;
            InitializeComponent();

            // 初始化顺序：先加载配置 → 再加载语言包并应用用户语言
            ConfigHelper.LoadConfig();
            I18N.InitLanguage();

            // 注册固定UI（控件+菜单+列头+回调）
            RegisterUiForI18N();
            // 构建"切换语言"动态子菜单
            BuildLanguageMenu();
            // 应用一次当前语言
            I18N.ApplyAll();
            RefreshDynamicText();

            AaptHelper.OnProgress += AaptHelper_OnProgress;
            this.AllowDrop = true;

            I18N.LanguageChanged += (s, e) => RefreshDynamicText();

            Width = ConfigHelper.Width;
            Height = ConfigHelper.Height;
        }

        private void JudgeArgs()
        {
            if (args.Length > 0)
            {
                foreach (var arg in args)
                {
                    string filePath = arg;
                    if (File.Exists(filePath) &&
                        (filePath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase) ||
                         filePath.EndsWith(".aab", StringComparison.OrdinalIgnoreCase) ||
                         filePath.EndsWith(".apks", StringComparison.OrdinalIgnoreCase) ||
                         filePath.EndsWith(".xapk", StringComparison.OrdinalIgnoreCase)))
                    {
                        // 延迟加载，等窗体显示后再加载文件
                        this.Shown += async (s, e) => await LoadApkFile(filePath);
                        break;
                    }
                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (tabControlDetails.TabPages.Count > 0)
                tabControlDetails.SelectedIndex = 0;
            JudgeArgs();
            if (_currentApk == null)
                toolStripStatusLabel.Text = I18N.T(KeyReady) + " - " + I18N.T(KeyDragHint);
        }

        #region 多语言

        private void RegisterUiForI18N()
        {
            // 容器与菜单
            I18N.Register(this);
            I18N.Register(menuStrip);
            I18N.Register(statusStrip);
            I18N.Register(contextMenuCopy);

            // ListView 列头（显式注册，不依赖自动发现）
            I18N.Register(columnHeaderKey, KeyColKey);
            I18N.Register(columnHeaderValue, KeyColValue);
            I18N.Register(columnHeaderNo, KeyColNo);
            I18N.Register(columnHeaderPermName, KeyColPermName);
            I18N.Register(columnHeaderPermDesc, KeyColPermDesc);
            I18N.Register(columnHeaderFeatNo, KeyColNo);
            I18N.Register(columnHeaderFeatAttr, KeyColFeatAttr);
            I18N.Register(columnHeaderFeatName, KeyColFeatName);
            I18N.Register(columnHeaderPropNo, KeyColNo);
            I18N.Register(columnHeaderPropName, KeyColPropName);
            I18N.Register(columnHeaderPropDesc, KeyColPropDesc);
            I18N.Register(columnHeaderANo, KeyColNo);
            I18N.Register(columnHeaderAExported, KeyColActExpt);
            I18N.Register(columnHeaderAName, KeyColActName);

            // TabPage 标题（显式维护原文）
            I18N.RegisterRefresh(() =>
            {
                tabPageOther.Text = I18N.T(KeyTabOther);
                tabPagePermissions.Text = I18N.T(KeyTabPerms);
                tabPageSignature.Text = I18N.T(KeyTabSign);
                tabPageFeatures.Text = I18N.T(KeyTabFeats);
                tabPageProperties.Text = I18N.T(KeyTabProp);
                tabPageActivities.Text = I18N.T(KeyTabActs);
                this.Text = I18N.T(KeyAppTitle);
                openFileDialog.Filter = I18N.T(KeyApkFiles) + "|*.apk|" + I18N.T(KeyAabFiles) + "|*.aab|" + I18N.T(KeyXapkFiles) + "|*.xapk|" + I18N.T(KeyApksFiles) + "|*.apks|" + I18N.T(KeyAllFiles) + "|*.*";
                RefreshStatusLabel();

                // 如果已有数据，把其他信息/权限/功能依赖列表的 Key 列重新翻译
                if (_currentApk != null)
                    RefreshListViewKeys();
            });

            // 显式登记左侧各个 Label（它们的 Text 是中文标签，需要翻译）
            var labels = new (Label, string)[]
            {
                (lblAppName, "应用名称"), (lblVersion, "版本"), (lblVersionCode, "版本代码"),
                (lblPackageName, "包名"), (lblBuildTime, "构建时间"), (lblSdkVersion, "目标SDK"),
                (lblCompileSdk, "编译SDK"), (lblMinSdk, "最低SDK"), (lblNativeCode, "原生架构"),
                (lblLanguage, "语言切换")
            };
            foreach (var (lbl, orig) in labels)
            {
                if (lbl != null)
                {
                    lbl.Text = orig;
                    I18N.Register(lbl);
                }
            }

            // 复制按钮文字
            if (btnCopyAppName != null) { btnCopyAppName.Text = "复制"; I18N.Register(btnCopyAppName); }
            if (btnCopyVersion != null) { btnCopyVersion.Text = "复制"; I18N.Register(btnCopyVersion); }
            if (btnCopyVersionCode != null) { btnCopyVersionCode.Text = "复制"; I18N.Register(btnCopyVersionCode); }
            if (btnCopyPackage != null) { btnCopyPackage.Text = "复制"; I18N.Register(btnCopyPackage); }
            if (btnCopyBuildTime != null) { btnCopyBuildTime.Text = "复制"; I18N.Register(btnCopyBuildTime); }
            if (btnCopySdkVersion != null) { btnCopySdkVersion.Text = "复制"; I18N.Register(btnCopySdkVersion); }
            if (btnCopyCompileSdk != null) { btnCopyCompileSdk.Text = "复制"; I18N.Register(btnCopyCompileSdk); }
            if (btnCopyMinSdk != null) { btnCopyMinSdk.Text = "复制"; I18N.Register(btnCopyMinSdk); }
            if (btnCopyNativeCode != null) { btnCopyNativeCode.Text = "复制"; I18N.Register(btnCopyNativeCode); }
        }

        /// <summary>根据 I18N.Languages 构建"软件 → 切换语言"子菜单</summary>
        private void BuildLanguageMenu()
        {
            切换语言ToolStripMenuItem.DropDownItems.Clear();
            foreach (var lang in I18N.Languages)
            {
                var item = new ToolStripMenuItem(lang)
                {
                    Tag = lang
                };
                if (lang == I18N.CurrentLanguage)
                    item.Checked = true;
                // 动态菜单项的 Text 就是语言名本身（不翻译），所以不注册进I18N
                切换语言ToolStripMenuItem.DropDownItems.Add(item);
            }
        }

        private void 切换语言ToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Tag is string langName)
            {
                I18N.SwitchLanguage(langName);
                foreach (ToolStripItem it in 切换语言ToolStripMenuItem.DropDownItems)
                {
                    if (it is ToolStripMenuItem mi)
                        mi.Checked = (mi.Tag as string) == langName;
                }
            }
        }

        /// <summary>刷新需要按当前语言重新计算的动态文本（窗体标题/过滤器/状态栏等）</summary>
        private void RefreshDynamicText()
        {
            openFileDialog.Filter = I18N.T(KeyApkFiles) + "|*.apk|" + I18N.T(KeyAabFiles) + "|*.aab|" + I18N.T(KeyXapkFiles) + "|*.xapk|" + I18N.T(KeyApksFiles) + "|*.apks|" + I18N.T(KeyAllFiles) + "|*.*";
            this.Text = I18N.T(KeyAppTitle);
            RefreshStatusLabel();
        }

        private void RefreshStatusLabel()
        {
            if (_currentApk == null)
            {
                toolStripStatusLabel.Text = I18N.T(KeyReady) + " - " + I18N.T(KeyDragHint);
            }
            else
            {
                toolStripStatusLabel.Text = I18N.T(KeyLoaded) + _currentApk.FileName;
            }
        }

        /// <summary>重新翻译其他信息列表的 Key 列（切换语言后调用）</summary>
        private void RefreshListViewKeys()
        {
            // 其他信息的键通过 Tag 保存原始中文
            foreach (ListViewItem lvi in listViewOther.Items)
            {
                if (lvi.Tag is string origKey)
                    lvi.Text = I18N.T(origKey);
            }
        }

        #endregion

        #region 进度 / 拖拽 / 打开文件

        private void AaptHelper_OnProgress(int progress, string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AaptHelper_OnProgress(progress, status)));
                return;
            }
            toolStripProgressBar.Value = Math.Min(Math.Max(progress, 0), 100);
            toolStripStatusLabel.Text = status;
        }

        private void CommonProgress(int progress, string status)
        {
            toolStripProgressBar.Value = Math.Min(Math.Max(progress, 0), 100);
            toolStripStatusLabel.Invalidate();
            toolStripStatusLabel.Text = status;
            Application.DoEvents();
        }

        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private async void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                await LoadApkFile(files[0]);
            }
        }

        private async void 打开文件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                await LoadApkFile(openFileDialog.FileName);
            }
        }

        private async Task LoadApkFile(string filePath)
        {
            if (!filePath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase) &&
                !filePath.EndsWith(".aab", StringComparison.OrdinalIgnoreCase) &&
                !filePath.EndsWith(".xapk", StringComparison.OrdinalIgnoreCase) &&
                !filePath.EndsWith(".apks", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(I18N.T(KeyPlsSelectApk), I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                toolStripProgressBar.Value = 0;
                ClearInfo();

                var cts = new CancellationTokenSource();
                _currentApk = await Task.Run(() => AaptHelper.ParseApk(filePath, false, cts.Token));

                DisplayApkInfo(_currentApk);
                RefreshStatusLabel();
                toolStripProgressBar.Value = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, I18N.T(KeyError), MessageBoxButtons.OK, MessageBoxIcon.Error);
                toolStripStatusLabel.Text = I18N.T(KeyLoadFailed);
                toolStripProgressBar.Value = 0;
            }
        }

        #endregion

        #region 信息显示

        private void ClearInfo()
        {
            if (pictureBoxIcon.Image != null)
            {
                pictureBoxIcon.Image.Dispose();
                System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
                pictureBoxIcon.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxIcon.Image")));
            }
            txtAppName.Clear();
            txtVersion.Clear();
            txtVersionCode.Clear();
            txtPackageName.Clear();
            txtBuildTime.Clear();
            txtSdkVersion.Clear();
            txtCompileSdk.Clear();
            txtMinSdk.Clear();
            txtNativeCode.Clear();
            cboLanguage.Items.Clear();
            listViewOther.Items.Clear();
            listViewPermissions.Items.Clear();
            listViewFeatures.Items.Clear();
            listViewProperties.Items.Clear();
            listViewActivity.Items.Clear();
            txtSignature.Clear();
            txtHash.Clear();
        }

        private void DisplayApkInfo(ApkInfo info)
        {
            // 图标
            if (info.AppIcon != null)
            {
                pictureBoxIcon.Image?.Dispose();
                pictureBoxIcon.Image = info.AppIcon;
                info.AppIcon = null;
            }

            // 语言下拉
            cboLanguage.BeginUpdate();
            cboLanguage.Items.Clear();
            foreach (var lang in info.Labels.Keys)
            {
                // "默认"是中文标记，翻译为当前语言；其他是语言代码（zh-CN/en等），原样显示
                // 用 Tag 保存原始 key，供选中时查找 Labels 字典
                string display = (lang == "默认") ? I18N.T("默认") : lang;
                cboLanguage.Items.Add(new KeyValuePair<string, string>(display, lang));
            }
            cboLanguage.DisplayMember = "Key";
            cboLanguage.ValueMember = "Value";
            cboLanguage.EndUpdate();
            if (cboLanguage.Items.Count > 0)
                cboLanguage.SelectedIndex = 0;
            else
                txtAppName.Text = info.DefaultLabel ?? "";

            // 基础信息
            txtVersion.Text = info.VersionName ?? "";
            txtVersionCode.Text = info.VersionCode ?? "";
            txtPackageName.Text = info.PackageName ?? "";
            txtBuildTime.Text = info.BuildTime ?? "";
            txtSdkVersion.Text = string.IsNullOrEmpty(info.TargetSdkVersion) ? I18N.T(KeyUnspecified) : $"{info.TargetSdkVersion} {AndroidVersionParser.GetAndroidVerQuate(info.TargetSdkVersion)}";
            txtCompileSdk.Text = string.IsNullOrEmpty(info.CompileSdkVersion) ? I18N.T(KeyUnspecified) : $"{info.CompileSdkVersion} {AndroidVersionParser.GetAndroidVerQuate(info.CompileSdkVersion)}";
            txtMinSdk.Text = string.IsNullOrEmpty(info.MinSdkVersion) ? I18N.T(KeyUnspecified) : $"{info.MinSdkVersion} {AndroidVersionParser.GetAndroidVerQuate(info.MinSdkVersion)}";
            txtNativeCode.Text = string.IsNullOrEmpty(info.NativeCode) ? I18N.T(KeyNone) : info.NativeCode;

            // 其他信息
            listViewOther.BeginUpdate();
            listViewOther.Items.Clear();
            AddOtherInfoItem("支持屏幕尺寸", info.SupportsScreens);
            AddOtherInfoItem("屏幕密度", info.Density);
            AddOtherInfoItem("支持密度列表", info.Densities);
            AddOtherInfoItem("OpenGL ES 需求", string.IsNullOrWhiteSpace(info.GlEsVersion) ? I18N.T("默认") : info.GlEsVersion);
            AddOtherInfoItem("构建平台版本号", info.PlatformBuildVersionName);
            AddOtherInfoItem("构建平台版本代码", info.PlatformBuildVersionCode);
            AddOtherInfoItem("编译SDK版本代号", info.CompileSdkVersionCodename);
            AddOtherInfoItemTrim("必需的拆分类型", info.RequiredSplitTypes);
            AddOtherInfoItemTrim("拆分类型", info.SplitTypes);
            AddOtherInfoItem("本地化语言", string.IsNullOrWhiteSpace(info.Locales) ? I18N.T("默认") : info.Locales);
            AddOtherInfoItem("支持任意密度", info.SupportsAnyDensity.ToLower().Trim() == "true" ? I18N.T(KeyYes) : I18N.T(KeyNo));
            AddOtherInfoItemTrim("应用程序名", info.ApplicationName);
            AddOtherInfoItem("启动入口", info.LaunchableActivity);
            AddOtherInfoItem("电视启动入口", info.LeanbackLaunchableActivity);
            AddOtherInfoItem("横图", info.Banner);
            AddOtherInfoItem("图标", info.IconResource);
            AddOtherInfoItem("游戏应用", info.IsGame ? I18N.T(KeyYes) : I18N.T(KeyNo));
            AddOtherInfoItem("支持TV", info.SupportsTv ? I18N.T(KeyYes) : I18N.T(KeyNo));
            foreach (var (Key, Value) in info.OtherInfo)
            {
                AddOtherInfoItem(Key, Value);
            }
            // 非apk清理空白项
            if(info.FileExtension != null && info.FileExtension.ToLower() != ".apk")
            {
                foreach (ListViewItem item in listViewOther.Items)
                {
                    if (string.IsNullOrWhiteSpace(item.SubItems[1].Text))
                    {
                        item.Remove();
                    }
                }
            }
            listViewOther.EndUpdate();

            // 权限
            listViewPermissions.BeginUpdate();
            listViewPermissions.Items.Clear();
            for (int i = 0; i < info.Permissions.Count; i++)
            {
                var perm = info.Permissions[i];
                var desc = PermissionDB.GetDescription(perm);
                var lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add(perm);
                lvi.SubItems.Add(desc);
                listViewPermissions.Items.Add(lvi);
            }
            listViewPermissions.EndUpdate();

            // 功能依赖
            listViewFeatures.BeginUpdate();
            listViewFeatures.Items.Clear();
            for (int i = 0; i < info.Features.Count; i++)
            {
                var feat = info.Features[i];
                var lvi = new ListViewItem((i + 1).ToString());
                // 翻译类型列：uses-feature / uses-feature-not-required
                string attrText = feat.Attr;
                if (attrText == "uses-feature-not-required")
                    attrText = I18N.T("用到但非必需");
                else if (attrText == "uses-feature")
                    attrText = I18N.T("需要用到");
                lvi.SubItems.Add(attrText);
                lvi.SubItems.Add(feat.Name);
                listViewFeatures.Items.Add(lvi);
            }
            listViewFeatures.EndUpdate();

            // 属性列表
            listViewProperties.BeginUpdate();
            listViewProperties.Items.Clear();
            int ip = 0;
            foreach (var kvp in info.Properties)
            {
                ListViewItem item = new ListViewItem((++ip).ToString());
                item.SubItems.Add(kvp.Key);
                item.SubItems.Add(kvp.Value);
                listViewProperties.Items.Add(item);
            }
            listViewProperties.EndUpdate();

            // 活动入口
            listViewActivity.BeginUpdate();
            listViewActivity.Items.Clear();
            int ia = 0;
            foreach (var act in info.Activities)
            {
                ListViewItem item = new ListViewItem((++ia).ToString());
                string v = "否";
                if (act.Value != null && act.Value.ToLower() == "true")
                    v = "是";
                item.SubItems.Add(I18N.T(v));
                item.SubItems.Add(act.Key);
                listViewActivity.Items.Add(item);
            }
            listViewActivity.EndUpdate();

            // 签名
            txtSignature.Text = info.Signatures ?? "";
        }

        private void AddOtherInfoItem(string key, string value)
        {
            ListViewItem lvi = new ListViewItem(I18N.T(key))
            {
                Tag = key // 保存原始中文键，切换语言时重新翻译
            };
            lvi.SubItems.Add(value ?? "");
            listViewOther.Items.Add(lvi);
        }

        private void AddOtherInfoItemTrim(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
                AddOtherInfoItem(key, value);
        }

        private void CboLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentApk != null && cboLanguage.SelectedItem is KeyValuePair<string, string> kvp)
            {
                string lang = kvp.Value; // 原始 key
                if (_currentApk.Labels.TryGetValue(lang, out string label))
                {
                    txtAppName.Text = label;
                }
            }
        }

        #endregion

        #region 按钮 / 菜单事件

        private void CopyButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn)) return;

            TextBox txt = null;
            switch (btn.Name)
            {
                case nameof(btnCopyAppName): txt = txtAppName; break;
                case nameof(btnCopyVersion): txt = txtVersion; break;
                case nameof(btnCopyVersionCode): txt = txtVersionCode; break;
                case nameof(btnCopyPackage): txt = txtPackageName; break;
                case nameof(btnCopyBuildTime): txt = txtBuildTime; break;
                case nameof(btnCopySdkVersion): txt = txtSdkVersion; break;
                case nameof(btnCopyCompileSdk): txt = txtCompileSdk; break;
                case nameof(btnCopyMinSdk): txt = txtMinSdk; break;
                case nameof(btnCopyNativeCode): txt = txtNativeCode; break;
            }

            if (txt != null && !string.IsNullOrEmpty(txt.Text))
            {
                Clipboard.SetText(txt.Text);
                toolStripStatusLabel.Text = I18N.T(KeyCopiedClip);
            }
        }

        private void 配置工具路径ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new ConfigPathForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ConfigHelper.SaveConfig();
            }
        }

        private void 文件重命名ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_currentApk == null)
            {
                MessageBox.Show(I18N.T(KeyPlsOpenApkFirst), I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string template = ConfigHelper.NamingTemplate;
            string preview = ConfigHelper.BuildNameFromTemplate(_currentApk, template);
            if (string.IsNullOrEmpty(preview))
                preview = Path.GetFileNameWithoutExtension(_currentApk.FilePath);

            string newName = ShowInputDialog(
                I18N.T(KeyRenamePrompt) + "\r\n\r\n" +
                I18N.T(KeyNamingRule) + template,
                I18N.T(KeyRename), preview);

            if (!string.IsNullOrEmpty(newName))
            {
                try
                {
                    string dir = Path.GetDirectoryName(_currentApk.FilePath);
                    string _ext = Path.GetExtension(_currentApk.FileName);
                    string newPath = Path.Combine(dir, newName + _ext);
                    File.Move(_currentApk.FilePath, newPath);
                    _currentApk.FilePath = newPath;
                    toolStripStatusLabel.Text = I18N.T(KeyRenameSuccess) + _currentApk.FileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(I18N.T(KeyRenameFailed) + ex.Message, I18N.T(KeyError),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string ShowInputDialog(string prompt, string title, string defaultValue)
        {
            using var form = new Form();
            form.Width = 480;
            form.Height = 200;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.Text = title;

            var lbl = new Label { Left = 20, Top = 15, Width = 430, Text = prompt, AutoSize = false, Height = 70 };
            var txt = new TextBox { Left = 20, Top = 90, Width = 430, Text = defaultValue };
            var btnOk = new Button { Text = I18N.T(KeyOk), Left = 290, Width = 75, Top = 125, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = I18N.T(KeyCancel), Left = 375, Width = 75, Top = 125, DialogResult = DialogResult.Cancel };

            form.Controls.Add(lbl);
            form.Controls.Add(txt);
            form.Controls.Add(btnOk);
            form.Controls.Add(btnCancel);
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            return form.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }

        private void 批量重命名ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new BatchRenameForm();
            frm.ShowDialog();
        }

        private void 给APK签名ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new SignApkForm();
            frm.ShowDialog();
        }

        private void 创建签名ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new CreateKeyForm();
            frm.ShowDialog();
        }

        private void 原始信息输出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_currentApk == null || string.IsNullOrEmpty(_currentApk.RawDump))
            {
                MessageBox.Show(I18N.T(KeyPlsOpenApkFirst), I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog();
            sfd.Filter = I18N.T(KeyTxtFiles) + "|*.txt|" + I18N.T(KeyAllFiles) + "|*.*";
            sfd.FileName = _currentApk.FileName + "_dump.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, _currentApk.RawDump, Encoding.Default);
                MessageBox.Show(I18N.T(KeyRawExported), I18N.T(KeyAppTitle),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void 生成报告精简ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_currentApk == null)
            {
                MessageBox.Show(I18N.T(KeyPlsOpenApkFirst), I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var info = _currentApk;
            var sb = new StringBuilder();
            void L(string k, string v) => sb.AppendLine($"{I18N.T(k)}:{v}");

            L(KeyRptAppName, info.DefaultLabel ?? "");
            L(KeyRptVersion, info.VersionName ?? "");
            L(KeyRptVersionCode, info.VersionCode ?? "");
            L(KeyRptPkgName, info.PackageName ?? "");
            L(KeyRptTargetSdk, info.TargetSdkVersion ?? "");
            L(KeyRptMinSdk, info.MinSdkVersion ?? "");
            L(KeyRptNativeArch, info.NativeCode ?? "");
            L(KeyRptLaunchableActivity, info.LaunchableActivity ?? "");
            L(KeyRptLabelCount, info.Labels.Count.ToString());
            L(KeyRptBuildTime, info.BuildTime ?? "");
            L(KeyRptHasSignature, info.IsSigned() ? I18N.T(KeyYes) : I18N.T(KeyNo));
            L(KeyRptHasProtected, info.IsProtected ? I18N.T(KeyYes) : I18N.T(KeyNotDetected));

            SaveReport(sb.ToString(), "_report_brief.txt");
        }

        private void 生成报告详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_currentApk == null)
            {
                MessageBox.Show(I18N.T(KeyPlsOpenApkFirst), I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var info = _currentApk;
            var sb = new StringBuilder();
            void L(string k, string v) => sb.AppendLine($"{I18N.T(k)}:{v}");

            L(KeyRptAppName, info.DefaultLabel ?? "");
            L(KeyRptVersion, info.VersionName ?? "");
            L(KeyRptVersionCode, info.VersionCode ?? "");
            L(KeyRptPkgName, info.PackageName ?? "");
            L(KeyRptTargetSdk, info.TargetSdkVersion ?? "");
            L(KeyRptMinSdk, info.MinSdkVersion ?? "");
            L(KeyRptNativeArch, info.NativeCode ?? "");
            L(KeyRptLaunchableActivity, info.LaunchableActivity ?? "");
            if (!string.IsNullOrEmpty(info.GlEsVersion))
            {
                L("OpenGL ES", info.GlEsVersion ?? "");
            }
            L(KeyRptLabelCount, info.Labels.Count.ToString());
            L(KeyRptBuildTime, info.BuildTime ?? "");
            L(KeyRptSupportsScreens, info.SupportsScreens ?? "");
            L(KeyRptDensity, info.Densities ?? info.Density ?? "");
            L(KeyRptIcon, info.IconResource ?? "");
            L(KeyRptSupportsTv, info.SupportsTv ? I18N.T(KeyYes) : I18N.T(KeyNo));
            L(KeyRptIsGame, info.IsGame ? I18N.T(KeyYes) : I18N.T(KeyNo));
            L(KeyRptHasSignature, info.IsSigned() ? I18N.T(KeyYes) : I18N.T(KeyNo));
            L(KeyRptHasProtected, info.IsProtected ? I18N.T(KeyYes) : I18N.T(KeyNotDetected));
            L(KeyRptPermCount, info.Permissions.Count.ToString());
            L(KeyRptFeatureCount, info.Features.Count.ToString());
            L(KeyRptPropertyCount, info.Properties.Count.ToString());
            L(KeyRptActivityCount, info.Activities.Count.ToString());

            if (!string.IsNullOrEmpty(info.Locales))
            {
                sb.AppendLine();
                sb.AppendLine();
                sb.AppendLine(I18N.T(KeyRptLocales));
                sb.AppendLine(info.Locales ?? "");
            }

            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(I18N.T(KeyRptPermList));
            foreach (var p in info.Permissions)
            {
                sb.AppendLine(p);
            }

            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(I18N.T(KeyRptFeatureList));
            foreach (var f in info.Features)
            {
                string attr = string.IsNullOrEmpty(f.Attr) ? "" : $"[{f.Attr}] ";
                sb.AppendLine(attr + f.Name);
            }

            if (info.Properties.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine();
                sb.AppendLine(I18N.T(KeyRptPropertyList));
                foreach (var p in info.Properties)
                {
                    sb.AppendLine($"{p.Key}: {p.Value}");
                }
            }

            if (info.Activities.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine();
                sb.AppendLine(I18N.T(KeyRptActivities));
                foreach (var a in info.Activities)
                {
                    sb.AppendLine($"{a.Key}: {a.Value}");
                }
            }

            sb.AppendLine();
            sb.AppendLine(I18N.T(KeyRptSignatureInfo));
            sb.AppendLine(info.Signatures ?? "");

            SaveReport(sb.ToString(), "_report_full.txt");
        }

        private void SaveReport(string content, string suffix)
        {
            using var sfd = new SaveFileDialog();
            sfd.Filter = I18N.T(KeyTxtFiles) + "|*.txt|" + I18N.T(KeyAllFiles) + "|*.*";
            sfd.FileName = _currentApk.FileName + suffix;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, content, new UTF8Encoding(true));
                MessageBox.Show(I18N.T(KeyRptReportSaved), I18N.T(KeyAppTitle),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void 关于本软件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new AboutForm();
            frm.ShowDialog();
        }

        private void ContextMenuCopy_Opening(object sender, CancelEventArgs e)
        {
            var menu = sender as ContextMenuStrip;
            if (menu?.SourceControl is ListView lv)
            {
                复制选中项ToolStripMenuItem.Enabled = lv.SelectedItems.Count > 0;
            }
        }

        private void 复制选中项ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (contextMenuCopy.SourceControl is ListView menu)
            {
                var texts = new List<string>();
                foreach (ListViewItem item in menu.SelectedItems)
                {
                    var parts = new List<string>();
                    foreach (ListViewItem.ListViewSubItem sub in item.SubItems)
                    {
                        parts.Add(sub.Text);
                    }
                    texts.Add(string.Join("\t", parts));
                }

                if (texts.Count > 0)
                {
                    Clipboard.SetText(string.Join(Environment.NewLine, texts));
                    toolStripStatusLabel.Text = I18N.T(KeyCopiedSel);
                }
            }
            else if (contextMenuCopy.SourceControl is TextBox txt && !string.IsNullOrEmpty(txt.SelectedText))
            {
                Clipboard.SetText(txt.SelectedText);
                toolStripStatusLabel.Text = I18N.T(KeyCopiedSel);
            }
        }

        #endregion

        private void ToolStripMenuItem_opt_Click(object sender, EventArgs e)
        {
            if (_currentApk == null)
            {
                MessageBox.Show(I18N.T(KeyPlsOpenApkFirst), I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(I18N.T(KeyOptimizeApk), I18N.T(KeyAppTitle),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string optPath = AaptHelper.AaptOptimize(_currentApk.FilePath);
                    if (File.Exists(optPath))
                    {
                        toolStripStatusLabel.Text = I18N.T(KeyOptimizeSuccess) + optPath;
                    }
                    else
                    {
                        toolStripStatusLabel.Text = I18N.T(KeyOptimizeFailed) + _currentApk.FilePath;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(I18N.T(KeyOptimizeFailed) + ex.Message, I18N.T(KeyError),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    toolStripStatusLabel.Text = I18N.T(KeyOptimizeFailed) + _currentApk.FilePath;
                }
                finally
                {
                    toolStripProgressBar.Value = 100;
                }
            }
        }

        private void StartDefaultBrowser(string url)
        {
            try
            {
                System.Diagnostics.Process.Start(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(I18N.T(KeyOpenBrowserFailed) + Environment.NewLine + ex.Message, I18N.T(KeyError),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// virustotal 在线查毒
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToolStripMenuItem_virustotal_Click(object sender, EventArgs e)
        {
            // 调用浏览器打开 https://www.virustotal.com/gui/file/{sha256sum}/detection
            string sha256 = _currentApk?.Sha256;
            if (!string.IsNullOrEmpty(sha256))
            {
                if (string.IsNullOrEmpty(txtHash.Text))
                {
                    txtHash.Text = "File:\t" + _currentApk.FileName
                        + Environment.NewLine
                        + "Size:\t" + _currentApk.FileSizeStr
                        + Environment.NewLine
                        + "sha256:\t" + sha256;
                }
                StartDefaultBrowser($"https://www.virustotal.com/gui/file/{sha256}/detection");
            }
        }

        private void ToolStripMenuItem_qq_Click(object sender, EventArgs e)
        {
            // 调用浏览器打开 https://sj.qq.com/appdetail/{package_name}
            string packageName = _currentApk?.PackageName;
            if (!string.IsNullOrEmpty(packageName))
            {
                StartDefaultBrowser($"https://sj.qq.com/appdetail/{packageName}");
            }
        }

        private void ToolStripMenuItem_google_Click(object sender, EventArgs e)
        {
            // 调用浏览器打开 https://play.google.com/store/apps/details?id={package_name}
            string packageName = _currentApk?.PackageName;
            if (!string.IsNullOrEmpty(packageName))
            {
                StartDefaultBrowser($"https://play.google.com/store/apps/details?id={packageName}");
            }
        }

        private void CheckForUpdates()
        {
            Version currentVersion = Assembly.GetExecutingAssembly().GetName().Version;
            AppVersionClass appVersion = new AppVersionClass(currentVersion.ToString());
            if (appVersion.IsNewVersionAvailable())
            {
                DialogResult _yesno = MessageBox.Show(String.Format(I18N.T(KeyCheckNewVersion), appVersion.New_version),
                    I18N.T(KeyAppTitle) + " " + appVersion.Cur_version,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (_yesno == DialogResult.Yes)
                {
                    StartDefaultBrowser(appVersion.Download_url);
                }
            }
            else
            {
                MessageBox.Show(I18N.T(KeyCheckNoNewVersion), I18N.T(appVersion.Cur_version),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ToolStripMenuItem_update_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(I18N.T(KeyCheckUpdate), I18N.T(KeyAppTitle),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                CheckForUpdates();
            }
        }

        private void ToolStripMenuItem_assoc_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(I18N.T(KeyAssocConfirm), I18N.T(KeyAppTitle),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            ApplicationAssociation appassoc = new ApplicationAssociation();
            bool ok = appassoc.RegisterApkAssoc(I18N.T(KeyAppTitle));
            string adm = appassoc.IsAdmin() ? string.Empty : (Environment.NewLine + Environment.NewLine + I18N.T(KeyAssocAdmin));
            if (ok)
            {
                MessageBox.Show(I18N.T(KeyAssocSuccess) + adm,
                    I18N.T(KeyAppTitle),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 弹出设置页，请用户确认默认
                appassoc.OpenFileAssocSettings();
            }

        }

        private void ToolStripMenuItem_disassoc_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show(I18N.T(KeyDisassocConfirm), I18N.T(KeyAppTitle),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            ApplicationAssociation appassoc = new ApplicationAssociation();
            appassoc.UnRegisterApkAssoc();
            MessageBox.Show(I18N.T(KeyDisassocSuccess), I18N.T(KeyAppTitle),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ToolStripMenuItemExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ToolStripMenuItem_Batchopt_Click(object sender, EventArgs e)
        {
            using var frm = new OptApkForm();
            frm.ShowDialog();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                ConfigHelper.Width = Width;
                ConfigHelper.Height = Height;
            }
            ConfigHelper.SaveConfig();
        }

        private void ToolStripMenuItemHash_Click(object sender, EventArgs e)
        {
            if (txtHash.Text == null || _currentApk == null) return;
            CommonProgress(10, I18N.T("计算哈希值") + "...");
            txtHash.Text = "File:\t" + _currentApk.FileName + Environment.NewLine;
            txtHash.Text += "Size:\t" + _currentApk.FileSizeStr + Environment.NewLine;
            CommonProgress(20, I18N.T("计算哈希值") + " MD5...");
            txtHash.Text += "Md5:\t" + _currentApk.Md5 + Environment.NewLine;
            CommonProgress(40, I18N.T("计算哈希值") + " Sha1...");
            txtHash.Text += "Sha1:\t" + _currentApk.Sha1 + Environment.NewLine;
            CommonProgress(60, I18N.T("计算哈希值") + " Sha256...");
            txtHash.Text += "Sha256:\t" + _currentApk.Sha256 + Environment.NewLine;
            CommonProgress(80, I18N.T("计算哈希值") + " Sha512...");
            txtHash.Text += "Sha512:\t" + _currentApk.Sha512 + Environment.NewLine;
            CommonProgress(100, I18N.T("完成"));
        }
    }
}
