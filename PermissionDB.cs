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
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal static class PermissionDB
    {
        private static readonly Dictionary<string, string> _permissions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        static PermissionDB()
        {
            LoadPermissions();
        }

        private static void LoadPermissions()
        {
            try
            {
                string lang = string.IsNullOrEmpty(I18N.CurrentLanguageCode) ? "" : "." + I18N.CurrentLanguageCode.ToLowerInvariant();
                string csvDefaultPath = Path.Combine(Application.StartupPath, "Resources", "permissions.csv");
                string csvPath = Path.Combine(Application.StartupPath, "Resources", $"permissions{lang}.csv");
                if (!File.Exists(csvPath))
                {
                    csvPath = csvDefaultPath;
                    if (!File.Exists(csvPath))
                    {
                        GenerateDefaultCsv(csvPath);
                    }
                }

                if (File.Exists(csvPath))
                {
                    var lines = File.ReadAllLines(csvPath);
                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                            continue;
                        var idx = line.IndexOf(',');
                        if (idx > 0)
                        {
                            string perm = line.Substring(0, idx).Trim();
                            string desc = line.Substring(idx + 1).Trim().Trim('"');
                            _permissions[perm] = desc;
                        }
                    }
                }
            }
            catch { }
        }

        public static void ReloadPermissions()
        {
            _permissions.Clear();
            LoadPermissions();
        }

        public static string GetDescription(string permission)
        {
            if (_permissions.TryGetValue(permission, out string desc))
                return desc;
            else
                return ParsePermFromName(permission);
        }

        private static string ParsePermFromName(string permission)
        {
            if (string.IsNullOrEmpty(permission)) return string.Empty;
            int i = permission.LastIndexOf(".");
            if (i == -1) return string.Empty;

            return permission.Substring(i + 1).Replace("_"," ").ToLower();
        }

        private static void GenerateDefaultCsv(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("android.permission.ACCESS_ALL_DOWNLOADS,读取全部下载记录数据，系统签名权限");
                sb.AppendLine("android.permission.ACCESS_BACKGROUND_LOCATION,允许应用在后台持续获取位置信息，Android10+运行时权限");
                sb.AppendLine("android.permission.ACCESS_CACHE_FILESYSTEM,访问缓存文件系统，系统签名权限");
                sb.AppendLine("android.permission.ACCESS_CHECKIN_PROPERTIES,读取或写入登记check‑in数据库属性表的权限");
                sb.AppendLine("android.permission.ACCESS_COARSE_LOCATION,允许应用程序通过WiFi或移动基站获取粗略位置");
                sb.AppendLine("android.permission.ACCESS_DOWNLOAD_MANAGER,访问系统下载管理器");
                sb.AppendLine("android.permission.ACCESS_FINE_LOCATION,允许应用程序通过GPS获取精确位置");
                sb.AppendLine("android.permission.ACCESS_GPS,访问GPS定位模块，旧API已废弃");
                sb.AppendLine("android.permission.ACCESS_LOCATION_EXTRA_COMMANDS,允许应用程序访问额外的位置提供命令");
                sb.AppendLine("android.permission.ACCESS_MEDIA_LOCATION,允许读取照片内嵌入的地理位置信息，Android10+");
                sb.AppendLine("android.permission.ACCESS_MOCK_LOCATION,允许应用程序创建模拟位置供测试使用");
                sb.AppendLine("android.permission.ACCESS_MTK_MMHW,联发科多媒体硬件访问权限");
                sb.AppendLine("android.permission.ACCESS_NETWORK_STATE,允许应用程序获取网络信息状态");
                sb.AppendLine("android.permission.ACCESS_NOTIFICATION_POLICY,访问通知勿扰模式策略设置");
                sb.AppendLine("android.permission.ACCESS_SUPERUSER,获取root超级用户访问权限");
                sb.AppendLine("android.permission.ACCESS_SURFACE_FLINGER,底层图形显示支持，用于游戏、相机预览、底层截图，仅系统签名应用可用");
                sb.AppendLine("android.permission.ACCESS_WEATHERCLOCK_PROVIDER,访问天气时钟内容提供器");
                sb.AppendLine("android.permission.ACCESS_WIFI_STATE,允许应用程序访问WiFi网络状态信息");
                sb.AppendLine("android.permission.ACCOUNT_MANAGER,获取账户验证信息，主要为GMail账户信息，仅系统级进程可用");
                sb.AppendLine("android.permission.ACTIVITY_RECOGNITION,允许识别用户身体活动、计步等运动数据，Android10+运行时权限");
                sb.AppendLine("android.permission.ALARM_LOCK,闹钟锁，保持闹钟服务运行，已废弃");
                sb.AppendLine("android.permission.ANSWER_PHONE_CALLS,允许应用接听来电，Android8.0+运行时权限");
                sb.AppendLine("android.permission.AUTHENTICATE_ACCOUNTS,允许程序通过账户验证方式访问账户管理相关信息");
                sb.AppendLine("android.permission.BATTERY_STATS,获取电池电量统计信息，仅系统签名应用可用");
                sb.AppendLine("android.permission.BIND_ACCESSIBILITY_SERVICE,无障碍服务权限，可模拟点击、读取屏幕内容，高危特殊权限");
                sb.AppendLine("android.permission.BIND_APPWIDGET,允许程序告诉appWidget服务访问小插件数据库，仅系统使用");
                sb.AppendLine("android.permission.BIND_DEVICE_ADMIN,请求系统管理员接收者receiver，仅系统使用");
                sb.AppendLine("android.permission.BIND_INPUT_METHOD,请求InputMethodService输入法服务，仅系统使用");
                sb.AppendLine("android.permission.BIND_NFC_SERVICE,绑定NFC卡模拟服务，仅系统可用");
                sb.AppendLine("android.permission.BIND_NOTIFICATION_LISTENER_SERVICE,监听读取系统通知内容，特殊权限");
                sb.AppendLine("android.permission.BIND_PRINT_SERVICE,绑定打印服务，仅系统可用");
                sb.AppendLine("android.permission.BIND_QUICK_SETTINGS_TILE,绑定快捷设置磁贴服务，仅系统可用");
                sb.AppendLine("android.permission.BIND_REMOTEVIEWS,通过RemoteViewsService服务请求，仅系统使用");
                sb.AppendLine("android.permission.BIND_SCREENING_SERVICE,绑定来电拦截过滤服务，仅系统可用");
                sb.AppendLine("android.permission.BIND_TELECOM_CONNECTION_SERVICE,绑定电信通话连接服务，仅系统可用");
                sb.AppendLine("android.permission.BIND_VOICE_INTERACTION,绑定语音交互服务，仅系统可用");
                sb.AppendLine("android.permission.BIND_WALLPAPER,通过WallpaperService壁纸服务请求，仅系统使用");
                sb.AppendLine("android.permission.BLUETOOTH,允许应用程序连接配对过的蓝牙设备");
                sb.AppendLine("android.permission.BLUETOOTH_ADMIN,允许应用程序发现和配对蓝牙设备");
                sb.AppendLine("android.permission.BLUETOOTH_ADVERTISE,开启蓝牙广播对外被发现，Android12+");
                sb.AppendLine("android.permission.BLUETOOTH_CONNECT,蓝牙连接已配对设备，Android12+");
                sb.AppendLine("android.permission.BLUETOOTH_SCAN,蓝牙设备扫描权限，Android12+替代旧BLUETOOTH_ADMIN");
                sb.AppendLine("android.permission.BODY_SENSORS,允许访问身体传感器数据（心率、血氧等）");
                sb.AppendLine("android.permission.boot_tvshop_service,开机启动TV购物服务，自定义权限");
                sb.AppendLine("android.permission.BRICK,能够禁用手机，高危权限，可使设备变砖，仅系统签名可用");
                sb.AppendLine("android.permission.BROADCAST_PACKAGE_REMOVED,应用被删除时触发广播");
                sb.AppendLine("android.permission.BROADCAST_SMS,收到短信时触发广播");
                sb.AppendLine("android.permission.BROADCAST_STICKY,允许应用程序发送粘性广播");
                sb.AppendLine("android.permission.BROADCAST_WAP_PUSH,WAP PUSH服务收到消息后触发广播");
                sb.AppendLine("android.permission.CALL_PHONE,允许应用程序初始化一个电话拨号不需通过拨号用户界面");
                sb.AppendLine("android.permission.CALL_PRIVILEGED,允许程序拨打电话，替换系统拨号器界面，系统签名权限");
                sb.AppendLine("android.permission.CAMERA,允许应用程序访问摄像头进行拍照");
                sb.AppendLine("android.permission.CELL_PHONE_MASTER_EX,手机优化大师扩展权限");
                sb.AppendLine("android.permission.CHANGE_COMPONENT_ENABLED_STATE,改变应用组件启用状态，系统签名权限");
                sb.AppendLine("android.permission.CHANGE_CONFIGURATION,允许当前应用改变系统配置，例如定位模式");
                sb.AppendLine("android.permission.CHANGE_NETWORK_STATE,允许应用程序改变网络连接状态");
                sb.AppendLine("android.permission.CHANGE_WIFI_MULTICAST_STATE,改变WiFi多播状态");
                sb.AppendLine("android.permission.CHANGE_WIFI_STATE,允许应用程序改变WiFi连接状态");
                sb.AppendLine("android.permission.CLEAR_APP_CACHE,清除应用缓存");
                sb.AppendLine("android.permission.CLEAR_APP_USER_DATA,清除应用的用户数据");
                sb.AppendLine("android.permission.CONNECTIVITY_INTERNAL,访问网络连接内部底层接口，系统签名权限");
                sb.AppendLine("android.permission.CONTROL_LOCATION_UPDATES,允许修改移动网络定位信息更新状态");
                sb.AppendLine("android.permission.CWJ_GROUP,允许CWJ账户组访问底层信息");
                sb.AppendLine("android.permission.DELETE_CACHE_FILES,允许应用删除缓存文件");
                sb.AppendLine("android.permission.DELETE_PACKAGES,允许应用程序删除应用程序");
                sb.AppendLine("android.permission.DEVICE_POWER,访问底层电源管理，系统签名权限");
                sb.AppendLine("android.permission.DIAGNOSTIC,允许程序读写诊断资源");
                sb.AppendLine("android.permission.DISABLE_KEYGUARD,允许应用程序禁用键盘锁");
                sb.AppendLine("android.permission.DOWNLOAD_WITHOUT_NOTIFICATION,后台下载文件不显示通知，系统签名权限");
                sb.AppendLine("android.permission.DUMP,获取系统dump调试信息，系统签名权限");
                sb.AppendLine("android.permission.EXPAND_STATUS_BAR,允许程序展开或收起状态栏");
                sb.AppendLine("android.permission.FACTORY_TEST,允许运行工厂测试模式，系统签名权限");
                sb.AppendLine("android.permission.FILTER_EVENTS,过滤系统输入事件，系统签名权限");
                sb.AppendLine("android.permission.FLASHLIGHT,允许应用程序访问闪光灯");
                sb.AppendLine("android.permission.FORCE_BACK,强制触发返回按键，无论Activity是否在顶层");
                sb.AppendLine("android.permission.FORCE_STOP_PACKAGES,强制停止其他应用包，系统签名权限");
                sb.AppendLine("android.permission.FORCESTOPPACKAGES,强制停止应用包，系统签名权限（别名FORCE_STOP_PACKAGES）");
                sb.AppendLine("android.permission.FOREGROUND_SERVICE,允许应用启动前台服务");
                sb.AppendLine("android.permission.FOREGROUND_SERVICE_CAMERA,相机类型前台服务，Android12+");
                sb.AppendLine("android.permission.FOREGROUND_SERVICE_LOCATION,位置类型前台服务，Android12+");
                sb.AppendLine("android.permission.FOREGROUND_SERVICE_MEDIA_PLAYBACK,媒体播放类型前台服务，Android12+");
                sb.AppendLine("android.permission.FOREGROUND_SERVICE_MICROPHONE,麦克风类型前台服务，Android12+");
                sb.AppendLine("android.permission.GET_ACCOUNTS,允许应用程序访问账户列表");
                sb.AppendLine("android.permission.GET_PACKAGE_SIZE,获取应用占用存储大小");
                sb.AppendLine("android.permission.GET_TASKS,允许应用程序获取当前或最近运行的任务信息（已废弃）");
                sb.AppendLine("android.permission.GLOBAL_SEARCH,允许程序使用全局搜索功能");
                sb.AppendLine("android.permission.HARDWARE_TEST,访问硬件辅助设备，用于硬件测试");
                sb.AppendLine("android.permission.INJECT_EVENTS,注入按键、轨迹球等底层输入事件，系统签名权限");
                sb.AppendLine("android.permission.INSTALL_LOCATION_PROVIDER,安装定位提供者，系统签名权限");
                sb.AppendLine("android.permission.INSTALL_PACKAGES,允许应用程序安装应用程序");
                sb.AppendLine("android.permission.INTERACT_ACROSS_USERS,跨用户空间交互，受限系统权限");
                sb.AppendLine("android.permission.INTERACT_ACROSS_USERS_FULL,完整跨用户交互权限，系统签名权限");
                sb.AppendLine("android.permission.INTERNAL_SYSTEM_WINDOW,打开系统内部窗口，不对第三方应用开放");
                sb.AppendLine("android.permission.INTERNET,允许应用程序访问网络连接");
                sb.AppendLine("android.permission.KILL_BACKGROUND_PROCESSES,允许应用程序结束后台进程");
                sb.AppendLine("android.permission.MANAGE_ACCOUNTS,允许应用程序管理账户列表");
                sb.AppendLine("android.permission.MANAGE_APP_TOKENS,管理窗口创建、销毁、Z轴层级，仅系统使用");
                sb.AppendLine("android.permission.MANAGE_DOCUMENTS,访问文档提供器，管理文档文件");
                sb.AppendLine("android.permission.MANAGE_EXTERNAL_STORAGE,管理全部文件访问权限，Android11+特殊权限");
                sb.AppendLine("android.permission.MANAGE_MEDIA,管理媒体文件，Android12+");
                sb.AppendLine("android.permission.MANAGE_USERS,管理多用户模式，系统签名权限");
                sb.AppendLine("android.permission.MASTER_CLEAR,执行软格式化，删除系统配置信息，系统签名权限");
                sb.AppendLine("android.permission.MIPUSH_RECEIVE,小米推送服务Client端SDK接收权限");
                sb.AppendLine("android.permission.MODIFY_AUDIO_SETTINGS,修改系统声音设置信息");
                sb.AppendLine("android.permission.MODIFY_NETWORK_ACCOUNTING,修改网络流量统计记账信息，系统签名权限");
                sb.AppendLine("android.permission.MODIFY_PHONE_STATE,修改电话状态，如飞行模式，系统签名权限");
                sb.AppendLine("android.permission.MOUNT_FORMAT_FILESYSTEMS,格式化可移动文件系统，如格式化SD卡");
                sb.AppendLine("android.permission.MOUNT_UNMOUNT_FILESYSTEMS,允许应用程序挂载和卸载外部文件系统");
                sb.AppendLine("android.permission.MTWEAK_FORUM,允许使用mTweak社区权限");
                sb.AppendLine("android.permission.MTWEAK_USER,允许mTweak用户访问高级系统权限");
                sb.AppendLine("android.permission.NEARBY_WIFI_DEVICES,扫描附近WiFi设备，Android13+，无需位置权限");
                sb.AppendLine("android.permission.NFC,允许应用程序执行NFC近距离通讯操作");
                sb.AppendLine("android.permission.PACKAGE_USAGE_STATS,允许读取应用使用统计、前台运行记录，特殊权限");
                sb.AppendLine("android.permission.PERSISTENT_ACTIVITY,创建永久驻留Activity，该API已标记废弃");
                sb.AppendLine("android.permission.POST_NOTIFICATIONS,允许应用发送通知，Android13+运行时权限");
                sb.AppendLine("android.permission.PROCESS_OUTGOING_CALLS,监视、修改或拦截呼出电话");
                sb.AppendLine("android.permission.QUERY_ALL_PACKAGES,允许查询设备上全部已安装应用包名，Android11+");
                sb.AppendLine("android.permission.READ_APP_BADGE,读取应用角标信息");
                sb.AppendLine("android.permission.READ_BASIC_PHONE_STATE,读取基础电话状态信息，轻量电话状态权限");
                sb.AppendLine("android.permission.READ_CALENDAR,允许应用程序读取用户日历数据");
                sb.AppendLine("android.permission.READ_CALL_LOG,允许应用程序读取通话记录");
                sb.AppendLine("android.permission.READ_CLIPBOARD_IN_BACKGROUND,后台读取剪贴板内容，高版本系统有限制");
                sb.AppendLine("android.permission.READ_CONTACTS,允许应用程序读取用户联系人数据");
                sb.AppendLine("android.permission.READ_EXTERNAL_STORAGE,允许应用程序读取外部存储");
                sb.AppendLine("android.permission.READ_FRAME_BUFFER,读取帧缓存用于底层屏幕截图，系统签名权限");
                sb.AppendLine("android.permission.READ_INPUT_STATE,读取按键输入状态，仅系统使用");
                sb.AppendLine("android.permission.READ_LOGS,读取系统底层日志，系统签名权限");
                sb.AppendLine("android.permission.READ_MEDIA_AUDIO,允许访问音频媒体文件，Android13+运行时权限");
                sb.AppendLine("android.permission.READ_MEDIA_IMAGES,允许访问图片、照片媒体文件，Android13+运行时权限");
                sb.AppendLine("android.permission.READ_MEDIA_VIDEO,允许访问视频媒体文件，Android13+运行时权限");
                sb.AppendLine("android.permission.READ_MEDIA_VISUAL_USER_SELECTED,访问用户部分选择的图片视频，Android14+照片选择器权限");
                sb.AppendLine("android.permission.READ_NETWORK_USAGE_HISTORY,读取网络流量使用历史记录，系统签名权限");
                sb.AppendLine("android.permission.READ_OWNER_DATA,读取设备机主账户数据，系统签名权限");
                sb.AppendLine("android.permission.READ_PHONE_NUMBERS,允许读取本机电话号码，Android11+运行时权限");
                sb.AppendLine("android.permission.READ_PHONE_STATE,允许应用程序访问电话状态");
                sb.AppendLine("android.permission.READ_PROFILE,允许应用程序读取用户个人资料数据");
                sb.AppendLine("android.permission.READ_SECURE_SETTINGS,读取系统安全设置项，系统签名权限");
                sb.AppendLine("android.permission.READ_SETTINGS,读取普通系统设置，已废弃");
                sb.AppendLine("android.permission.READ_SMS,允许应用程序读取短信内容");
                sb.AppendLine("android.permission.READ_SYNC_SETTINGS,读取Google在线同步设置");
                sb.AppendLine("android.permission.READ_SYNC_STATS,读取Google在线同步状态统计");
                sb.AppendLine("android.permission.REAL_GET_TASKS,获取全部真实运行任务信息，系统签名权限");
                sb.AppendLine("android.permission.REBOOT,允许程序重启设备，系统签名权限");
                sb.AppendLine("android.permission.RECEIVE_BOOT_COMPLETED,允许应用程序接收系统启动完成广播");
                sb.AppendLine("android.permission.RECEIVE_MMS,允许应用程序接收MMS彩信");
                sb.AppendLine("android.permission.RECEIVE_SMS,允许应用程序接收短信");
                sb.AppendLine("android.permission.RECEIVE_USER_PRESENT,接收用户解锁屏幕广播");
                sb.AppendLine("android.permission.RECEIVE_WAP_PUSH,接收WAP PUSH推送消息");
                sb.AppendLine("android.permission.RECORD_AUDIO,允许应用程序录制音频");
                sb.AppendLine("android.permission.REORDER_TASKS,重新排序系统任务Z轴顺序");
                sb.AppendLine("android.permission.REQUEST_DELETE_PACKAGES,请求卸载应用包");
                sb.AppendLine("android.permission.REQUEST_INSTALL_PACKAGES,允许应用程序请求安装包权限");
                sb.AppendLine("android.permission.RESTART_PACKAGES,允许应用程序重新启动其他应用程序（已废弃）");
                sb.AppendLine("android.permission.RUN_INSTRUMENTATION,运行Instrumentation测试组件，系统签名权限");
                sb.AppendLine("android.permission.SCHEDULE_EXACT_ALARM,应用使用精确闹钟，需要用户授权");
                sb.AppendLine("android.permission.SEND_DOWNLOAD_COMPLETED_INTENTS,接收下载完成广播意图");
                sb.AppendLine("android.permission.SEND_RESPOND_VIA_MESSAGE,来电时允许通过短信回复来电");
                sb.AppendLine("android.permission.SEND_SMS,允许应用程序发送短信");
                sb.AppendLine("android.permission.SET_ACTIVITY_WATCHER,设置Activity观察器，多用于monkey测试");
                sb.AppendLine("android.permission.SET_ALWAYS_FINISH,设置程序后台是否直接退出");
                sb.AppendLine("android.permission.SET_ANIMATION_SCALE,设置全局动画缩放比例");
                sb.AppendLine("android.permission.SET_DEBUG_APP,标记调试应用，多用于开发调试");
                sb.AppendLine("android.permission.SET_ORIENTATION,强制设置屏幕方向，普通第三方应用不可用");
                sb.AppendLine("android.permission.SET_PREFERRED_APPLICATIONS,设置默认应用参数，该API已失效");
                sb.AppendLine("android.permission.SET_PROCESS_LIMIT,设置系统最大进程数量限制");
                sb.AppendLine("android.permission.SET_TIME,修改系统时间，系统签名权限");
                sb.AppendLine("android.permission.SET_TIME_ZONE,修改系统时区");
                sb.AppendLine("android.permission.SET_WALLPAPER,允许应用程序设置壁纸");
                sb.AppendLine("android.permission.SET_WALLPAPER_HINTS,设置壁纸显示建议参数");
                sb.AppendLine("android.permission.SIGNAL_PERSISTENT_PROCESSES,向常驻进程发送系统信号");
                sb.AppendLine("android.permission.STATUS_BAR,控制状态栏打开、关闭、禁用，系统签名权限");
                sb.AppendLine("android.permission.SUBSCRIBED_FEEDS_READ,访问订阅信息数据库");
                sb.AppendLine("android.permission.SUBSCRIBED_FEEDS_WRITE,写入或修改订阅信息数据库");
                sb.AppendLine("android.permission.SYSTEM_ALERT_WINDOW,允许应用程序显示系统窗口");
                sb.AppendLine("android.permission.SYSTEM_OVERLAY_WINDOW,系统级悬浮窗口显示权限，系统签名权限");
                sb.AppendLine("android.permission.UPDATE_APP_OPS_STATS,更新应用操作统计数据，系统签名权限");
                sb.AppendLine("android.permission.UPDATE_DEVICE_STATS,更新设备状态统计数据");
                sb.AppendLine("android.permission.USE_BIOMETRIC,调用生物识别硬件，支持指纹、面容识别");
                sb.AppendLine("android.permission.USE_CREDENTIALS,允许应用程序请求验证令牌");
                sb.AppendLine("android.permission.USE_EXACT_ALARM,使用精确闹钟，无需用户弹窗确认，目标SDK31+");
                sb.AppendLine("android.permission.USE_FINGERPRINT,使用指纹硬件（已废弃，推荐USE_BIOMETRIC）");
                sb.AppendLine("android.permission.USE_SIP,允许程序使用SIP视频通话服务");
                sb.AppendLine("android.permission.VIBRATE,允许应用程序访问振动器");
                sb.AppendLine("android.permission.WAKE_LOCK,允许应用程序使用PowerManager的WakeLocks保持进程在休眠时运行");
                sb.AppendLine("android.permission.WRITE_APN_SETTINGS,写入GPRS接入点(APN)设置，系统签名权限");
                sb.AppendLine("android.permission.WRITE_CALENDAR,允许应用程序写入日历数据");
                sb.AppendLine("android.permission.WRITE_CALL_LOG,允许应用程序写入通话记录");
                sb.AppendLine("android.permission.WRITE_CONTACTS,允许应用程序写入用户联系人数据");
                sb.AppendLine("android.permission.WRITE_EXTERNAL_STORAGE,允许应用程序写入外部存储");
                sb.AppendLine("android.permission.WRITE_GSERVICES,写入Google Map服务配置数据");
                sb.AppendLine("android.permission.WRITE_MEDIA_STORAGE,修改媒体存储库数据，系统签名权限");
                sb.AppendLine("android.permission.WRITE_OWNER_DATA,写入设备机主账户数据，系统签名权限");
                sb.AppendLine("android.permission.WRITE_SECURE_SETTINGS,允许应用程序读取或写入安全系统设置");
                sb.AppendLine("android.permission.WRITE_SETTINGS,允许应用程序读取或写入系统设置");
                sb.AppendLine("android.permission.WRITE_SMS,允许应用程序编写短信");
                sb.AppendLine("android.permission.WRITE_SYNC_SETTINGS,允许修改Google在线同步设置");
                sb.AppendLine("android.permission.ZTE_HEARTYSERVICE_MANAGEMENT,中兴设备HeartService服务管理权限，中兴厂商自定义权限");
                sb.AppendLine("cn.nubia.launcher.permission.READ_SETTINGS,努比亚桌面读取桌面配置");
                sb.AppendLine("cn.nubia.launcher.permission.WRITE_SETTINGS,努比亚桌面修改桌面配置");
                sb.AppendLine("com.actionlauncher.playstore.permission.READ_SETTINGS,ActionLauncher桌面读取配置权限");
                sb.AppendLine("com.aliyun.permission.PCM_ACCESS,阿里云PCM模块访问权限");
                sb.AppendLine("com.aliyun.permission.TYID_MGR_SERVICE,阿里云TYID管理服务访问权限");
                sb.AppendLine("com.aliyun.permission.TYID_SERVICE,阿里云TYID服务访问权限");
                sb.AppendLine("com.anddoes.launcher.permission.READ_SETTINGS,AndDoes桌面读取桌面配置权限");
                sb.AppendLine("com.anddoes.launcher.permission.UPDATE_COUNT,AndDoes桌面更新角标计数");
                sb.AppendLine("com.anddoes.launcher.permission.WRITE_SETTINGS,AndDoes桌面修改桌面配置");
                sb.AppendLine("com.android.alarm.permission.SET_ALARM,设置闹铃提醒");
                sb.AppendLine("com.android.browser.permission.READ_HISTORY_BOOKMARKS,读取浏览器收藏夹和历史记录");
                sb.AppendLine("com.android.browser.permission.WRITE_HISTORY_BOOKMARKS,写入浏览器历史记录或收藏夹");
                sb.AppendLine("com.android.launcher.permission.INSTALL_SHORTCUT,在桌面创建应用快捷方式");
                sb.AppendLine("com.android.launcher.permission.READ_SETTINGS,系统桌面读取桌面配置设置");
                sb.AppendLine("com.android.launcher.permission.UNINSTALL_SHORTCUT,删除桌面已创建的快捷方式");
                sb.AppendLine("com.android.launcher.permission.WRITE_SETTINGS,系统桌面修改桌面配置设置");
                sb.AppendLine("com.android.launcher2.permission.READ_SETTINGS,Launcher2桌面读取配置设置");
                sb.AppendLine("com.android.launcher2.permission.WRITE_SETTINGS,Launcher2桌面修改配置设置");
                sb.AppendLine("com.android.launcher3.permission.READ_SETTINGS,Launcher3桌面读取配置设置");
                sb.AppendLine("com.android.launcher3.permission.WRITE_SETTINGS,Launcher3桌面修改配置设置");
                sb.AppendLine("com.android.permission.GET_INSTALLED_APPS,获取已安装应用列表信息");
                sb.AppendLine("com.android.providers.tv.permission.READ_EPG_DATA,读取电视EPG节目指南数据");
                sb.AppendLine("com.android.providers.tv.permission.WRITE_EPG_DATA,写入电视EPG节目指南数据");
                sb.AppendLine("com.android.vending.BILLING,允许应用程序使用Google Play计费服务");
                sb.AppendLine("com.android.vending.CHECK_LICENSE,Google Play应用许可证校验权限");
                sb.AppendLine("com.android.voicemail.permission.ADD_VOICEMAIL,允许应用向系统添加语音信箱");
                sb.AppendLine("com.audiocn.karaoke.micmanager.provider,唱吧麦克风管理服务内容提供器访问权限");
                sb.AppendLine("com.bbk.launcher2.permission.READ_SETTINGS,步步高vivo旧桌面读取配置");
                sb.AppendLine("com.bbk.launcher2.permission.WRITE_SETTINGS,步步高vivo旧桌面修改配置");
                sb.AppendLine("com.chaozh.iReader.permission.C2D_MESSAGE,iReader掌阅C2D推送消息权限");
                sb.AppendLine("com.chinamobile.middleware.auth.contentprovider.READ,中国移动中间件鉴权数据读取权限");
                sb.AppendLine("com.cibn.tv.permission.ACCOUNT_MGR_SERVICE,CIBN互联网电视账号管理服务访问权限");
                sb.AppendLine("com.cyanogenmod.trebuchet.permission.READ_SETTINGS,CyanogenMod Trebuchet桌面读取配置权限");
                sb.AppendLine("com.ddm.iptools.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION,ddm.iptools动态非导出广播接收器保护权限");
                sb.AppendLine("com.fede.launcher.permission.READ_SETTINGS,Fede桌面读取桌面配置");
                sb.AppendLine("com.fede.launcher.permission.WRITE_SETTINGS,Fede桌面修改桌面配置");
                sb.AppendLine("com.gau.go.launcherex.permission.READ_SETTINGS,GO桌面EX读取桌面配置");
                sb.AppendLine("com.gau.go.launcherex.permission.WRITE_SETTINGS,GO桌面EX修改桌面配置");
                sb.AppendLine("com.google.android.c2dm.permission.RECEIVE,谷歌C2DM云推送接收消息权限");
                sb.AppendLine("com.google.android.finsky.permission.BIND_GET_INSTALL_REFERRER_SERVICE,谷歌商店绑定安装来源追踪服务");
                sb.AppendLine("com.google.android.gms.permission.AD_ID,获取广告标识符，Android13+");
                sb.AppendLine("com.google.android.gms.permission.CAR_FUEL,获取车辆燃油信息");
                sb.AppendLine("com.google.android.gms.permission.CAR_SPEED,获取车辆速度信息");
                sb.AppendLine("com.google.android.launcher.permission.READ_SETTINGS,谷歌原生桌面读取配置权限");
                sb.AppendLine("com.heytap.mcs.permission.SEND_PUSH_MESSAGE,OPPO欢太推送发送消息权限");
                sb.AppendLine("com.hihonor.push.permission.READ_PUSH_NOTIFICATION_INFO,荣耀推送读取通知信息权限");
                sb.AppendLine("com.htc.launcher.permission.READ_SETTINGS,HTC桌面读取配置");
                sb.AppendLine("com.htc.launcher.permission.UPDATE_SHORTCUT,HTC桌面更新快捷方式");
                sb.AppendLine("com.htc.launcher.permission.WRITE_SETTINGS,HTC桌面修改桌面配置");
                sb.AppendLine("com.huawei.android.launcher.permission.CHANGE_BADGE,华为桌面修改应用角标权限");
                sb.AppendLine("com.huawei.android.launcher.permission.READ_SETTINGS,华为桌面读取桌面配置");
                sb.AppendLine("com.huawei.android.launcher.permission.WRITE_SETTINGS,华为桌面修改桌面配置");
                sb.AppendLine("com.huawei.appmarket.provider.readPermission,华为应用市场内容提供器读取权限");
                sb.AppendLine("com.huawei.hwid.permission.ACCESS,华为HMS账号服务访问权限");
                sb.AppendLine("com.ktcp.aiagent.permission.BUSINESS_INTERACTION,KTCP AI代理业务交互访问权限");
                sb.AppendLine("com.ktcp.launcher.PREF_PROVIDER,KTCP桌面配置内容提供器访问权限");
                sb.AppendLine("com.ktcp.svideo.provider,KTCP短视频内容提供器访问权限");
                sb.AppendLine("com.ktcp.svideo.WebView,KTCP短视频WebView组件访问权限");
                sb.AppendLine("com.lbe.privatespace.permission.PRIVATESPACE_PROVIDER,LBE隐私空间内容提供器访问权限");
                sb.AppendLine("com.lbe.security.permission.LBESEC_PROVIDER,LBE安全大师安全内容提供器访问权限");
                sb.AppendLine("com.lenovo.launcher.permission.READ_SETTINGS,联想桌面读取桌面配置");
                sb.AppendLine("com.lenovo.launcher.permission.WRITE_SETTINGS,联想桌面修改桌面配置");
                sb.AppendLine("com.majeur.launcher.permission.UPDATE_BADGE,Majeur桌面更新角标");
                sb.AppendLine("com.meizu.safe.permission.OPERATE_PUSH,魅族推送权限");
                sb.AppendLine("com.mitv.permission.QUERY_DEVICE_INFO,小米电视查询设备信息权限");
                sb.AppendLine("com.mitv.tvhome.permission.MANAGE_MEDIA,小米电视桌面管理媒体资源权限");
                sb.AppendLine("com.mstar.android.permissionn.ACCESS_TV_DATA,Mstar晨星芯片平台读取电视数据权限");
                sb.AppendLine("com.mygithub0.tvbox0.osdX.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION,tvbox0.osdX动态非导出广播接收器保护权限");
                sb.AppendLine("com.nd.android.launcher.permission.READ_SETTINGS,ND桌面读取桌面配置");
                sb.AppendLine("com.nd.android.launcher.permission.WRITE_SETTINGS,ND桌面修改桌面配置");
                sb.AppendLine("com.oppo.launcher.permission.READ_SETTINGS,OPPO桌面读取桌面配置");
                sb.AppendLine("com.oppo.launcher.permission.WRITE_SETTINGS,OPPO桌面修改桌面配置");
                sb.AppendLine("com.qihoo.browser.permission.CLOUD_SERVICE,360浏览器云服务访问权限");
                sb.AppendLine("com.qihoo360.home.permission.READ_SETTINGS,360手机桌面读取桌面配置");
                sb.AppendLine("com.qihoo360.home.permission.WRITE_SETTINGS,360手机桌面修改桌面配置");
                sb.AppendLine("com.qihoo360.launcher.permission.READ_SETTINGS,360桌面读取桌面配置设置");
                sb.AppendLine("com.qihoo360.launcher.permission.WRITE_SETTINGS,360桌面修改桌面配置设置");
                sb.AppendLine("com.qq.AppService.permission.out.CACHE_READ_PERMISSION,QQ对外读取缓存数据权限");
                sb.AppendLine("com.qq.AppService.permission.out.CACHE_WRITE_PERMISSION,QQ对外写入缓存数据权限");
                sb.AppendLine("com.qq.AppService.permission.out.IPC_SERVICE,QQ AppService跨进程IPC对外通信权限");
                sb.AppendLine("com.qq.superuser.READ_PERMISSION,QQ超级用户读取权限");
                sb.AppendLine("com.sec.android.app.twlauncher.READ_SETTINGS,三星TouchWiz桌面读取桌面配置");
                sb.AppendLine("com.sec.android.app.twlauncher.WRITE_SETTINGS,三星TouchWiz桌面修改桌面配置");
                sb.AppendLine("com.sec.android.provider.badge.permission.READ,三星读取应用角标数据");
                sb.AppendLine("com.sec.android.provider.badge.permission.WRITE,三星修改应用角标数据");
                sb.AppendLine("com.sony.dtv.permission.READ_MODEL_VARIATION_INFO_NORMAL,索尼电视读取设备型号变体信息权限");
                sb.AppendLine("com.sonyericsson.home.permission.BROADCAST_BADGE,索尼爱立信角标更新广播");
                sb.AppendLine("com.sonymobile.home.permission.PROVIDER_INSERT_BADGE,索尼手机写入角标数据");
                sb.AppendLine("com.stv.permission.SETTING_ADAPTER,STV机顶盒设置适配器访问权限");
                sb.AppendLine("com.taobao.statistic.permission.DEVICE_STATE,淘宝统计模块读取设备状态权限");
                sb.AppendLine("com.tencent.android.qqdownloader.component_security,应用宝组件安全权限");
                sb.AppendLine("com.tencent.android.qqdownloader.permission.PROCESS_PUSH_MSG,应用宝处理推送消息权限");
                sb.AppendLine("com.tencent.android.qqdownloader.permission.PUSH_PROVIDER,应用宝推送内容提供器访问权限");
                sb.AppendLine("com.tencent.android.qqdownloader.permission.TDOS_DIAGNOSE_BROADCAST,应用宝TDOS诊断广播权限");
                sb.AppendLine("com.tencent.android.qqdownloader.permission.TMF_SHARK,应用宝TMF统计采集权限");
                sb.AppendLine("com.tencent.android.qqdownloader.permission.XGPUSH_RECEIVE,应用宝信鸽推送接收消息权限");
                sb.AppendLine("com.tencent.android.qqdownloader.theme.permission,应用宝主题相关访问权限");
                sb.AppendLine("com.tencent.android.qqdownloader.vfs.broadcast,应用宝虚拟文件系统广播权限");
                sb.AppendLine("com.tencent.assistant.permission.YYB_EVENT_PERMISSION,应用宝助手事件广播权限");
                sb.AppendLine("com.tencent.permission.VIRUS_SCAN,腾讯安全病毒扫描权限");
                sb.AppendLine("com.tencent.qqmusictv.playerservice,QQ音乐TV版播放服务访问权限");
                sb.AppendLine("com.ut.permission.DEVICE_STATE,UT组件读取设备状态权限");
                sb.AppendLine("com.vivo.notification.permission.BADGE,vivo修改应用角标权限");
                sb.AppendLine("com.vivo.notification.permission.BADGE_ICON,vivo修改应用角标图标");
                sb.AppendLine("com.xiaomi.permission.ACCESS_PUSH_SERVICE,小米推送内部访问权限");
                sb.AppendLine("com.xiaomi.permission.AUTH_THIRDPAY,小米第三方支付鉴权权限");
                sb.AppendLine("com.youku.passport.SHARE_ACCOUNT,优酷账号共享访问权限");
                sb.AppendLine("com.yunos.cloudapp.permission.SERVER_RECEIVER,Yunos云应用服务端广播接收权限");
                sb.AppendLine("com.yunos.datacenter.permission.READ,Yunos数据中心读取数据权限");
                sb.AppendLine("com.yunos.datacenter.permission.SYSTEM,Yunos数据中心系统级访问权限");
                sb.AppendLine("com.yunos.datacenter.permission.WRITE,Yunos数据中心写入数据权限");
                sb.AppendLine("com.yunos.tv.permission.homeshell.provider,Yunos电视桌面壳内容提供器访问权限");
                sb.AppendLine("com.yunos.tv.permission.InterDeviceCommunicatorService,Yunos电视跨设备通信服务权限");
                sb.AppendLine("com.yunos.tv.permission.yingshi.multiscreen.StartupService,Yunos电视影视多屏启动服务权限");
                sb.AppendLine("com.yunos.tvtaobao.yunosuuid.getuuid,云OS淘宝TV获取设备UUID标识权限");
                sb.AppendLine("disabled_android.permission.READ_PHONE_STATE,标记被禁用的READ_PHONE_STATE读取电话状态权限，非系统原生权限，APK解析标记用");
                sb.AppendLine("droidlogic.permission.SYSTEM_CONTROL,晶晨DroidLogic芯片平台系统控制权限");
                sb.AppendLine("home.solo.launcher.free.permission.READ_SETTINGS,Solo桌面读取桌面配置权限");
                sb.AppendLine("oicq.wlogin_sdk.permission.WloginProvider.READ,QQ登录SDK读取账号数据权限");
                sb.AppendLine("oicq.wlogin_sdk.permission.WloginProvider.WRITE,QQ登录SDK写入账号数据权限");
                sb.AppendLine("org.adw.launcher.permission.READ_SETTINGS,ADW桌面读取桌面配置权限");
                sb.AppendLine("org.adw.launcher.permission.WRITE_SETTINGS,ADW桌面修改桌面配置权限");
                sb.AppendLine("org.adwfreak.launcher.permission.READ_SETTINGS,ADW Freak桌面读取桌面配置权限");
                sb.AppendLine("org.adwfreak.launcher.permission.WRITE_SETTINGS,ADW Freak桌面修改桌面配置权限");
                File.WriteAllText(path, sb.ToString());
            }
            catch { }
        }
    }
}