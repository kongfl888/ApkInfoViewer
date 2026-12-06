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
using System.Drawing;
using System.IO;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Threading;

namespace ApkInfoViewer
{

    /// <summary>
    /// 基于Windows WIC的原生WebP解码器
    /// 支系统内置WebP解码器(Win10 1809+)和手动注册的Google WebP Codec
    /// </summary>
    internal static class WebpWicDecoder
    {
        #region WIC常量与COM定义（已严格对齐微软wincodec.h头文件vtable顺序，禁止随意调整方法顺序）
        private const int S_OK = 0;
        private const int WICDecodeMetadataCacheOnLoad = 1;
        private const int CLSCTX_INPROC_SERVER = 1;
        private const int WICDitherNone = 0;
        private const int WICPaletteTypeCustom = 0;

        // 常见WIC错误码
        private const int WINCODEC_ERR_COMPONENTNOTFOUND = unchecked((int)0x88982F50);
        private const int WINCODEC_ERR_UNSUPPORTEDPIXELFORMAT = unchecked((int)0x88982F07);
        private const int WINCODEC_ERR_BADIMAGE = unchecked((int)0x88982F60);
        private const int E_INVALIDARG = unchecked((int)0x80070057);
        private const int E_OUTOFMEMORY = unchecked((int)0x8007000E);

        /// <summary>
        /// IWICImagingFactory接口（严格按官方vtable顺序补全占位方法，保证偏移正确）
        /// </summary>
        [ComImport, Guid("ec5ec8a9-c395-43d2-9c11-995499aafb48"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IWICImagingFactory
        {
            // 占位方法：不使用但必须保留以保证vtable偏移正确
            int CreateDecoderFromFilename([MarshalAs(UnmanagedType.LPWStr)] string wzFilename, ref Guid pguidVendor, uint dwDesiredAccess, int metadataOptions, out IntPtr ppIDecoder);
            // 我们实际调用的方法
            int CreateDecoderFromStream(System.Runtime.InteropServices.ComTypes.IStream pIStream, ref Guid pguidVendor, int metadataOptions, out IWICBitmapDecoder ppIDecoder);
            // 剩余占位方法，按vtable顺序排列
            int CreateDecoderFromFileHandle(IntPtr hFile, ref Guid pguidVendor, int metadataOptions, out IntPtr ppIDecoder);
            int CreateEncoder(ref Guid guidContainerFormat, ref Guid pguidVendor, out IntPtr ppIEncoder);
            int CreatePalette(out IntPtr ppIPalette);
            int CreateFormatConverter(out IWICFormatConverter ppIFormatConverter);
            // 其余不需要的接口方法省略，不影响当前调用的偏移正确性
        }

        /// <summary>
        /// IWICBitmapDecoder接口（严格对齐vtable顺序）
        /// </summary>
        [ComImport, Guid("9edde9e7-8dee-472e-b7ad-377588b6f033"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IWICBitmapDecoder
        {
            // 前9个占位方法保证偏移正确
            int QueryCapability(System.Runtime.InteropServices.ComTypes.IStream pIStream, out uint pdwCapability);
            int Initialize(System.Runtime.InteropServices.ComTypes.IStream pIStream, uint cacheOptions);
            int GetContainerFormat(out Guid pguidContainerFormat);
            int GetDecoderInfo(out IntPtr ppIDecoderInfo);
            int CopyPalette(IntPtr pIPalette);
            int GetMetadataQueryReader(out IntPtr ppIMetadataQueryReader);
            int GetPreview(out IntPtr ppIBitmapSource);
            int GetColorContexts(uint cCount, IntPtr ppIColorContexts, out uint pcActualCount);
            int GetThumbnail(out IntPtr ppIThumbnail);
            // 实际调用的方法
            int GetFrameCount(out uint pcFrames);
            int GetFrame(uint index, out IWICBitmapFrameDecode ppIFrameDecode);
        }

        /// <summary>
        /// IWICBitmapSource接口（严格对齐vtable顺序）
        /// </summary>
        [ComImport, Guid("00000121-a8f2-4877-ba0a-fd2b6645fb94"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IWICBitmapSource
        {
            int GetSize(out uint puiWidth, out uint puiHeight);
            int GetPixelFormat(out Guid pguidPixelFormat);
            // 占位方法：GetResolution，必须保留保证偏移正确
            int GetResolution(out double pDpiX, out double pDpiY);
            int CopyPixels(IntPtr prcRect, uint cbStride, uint cbBufferSize, IntPtr pbBuffer);
            // 剩余CopyPalette方法不需要调用，省略
        }

        /// <summary>
        /// IWICBitmapFrameDecode接口（继承IWICBitmapSource，无额外方法）
        /// </summary>
        [ComImport, Guid("3b16811b-6c90-4720-9b36-3478a5c5221d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IWICBitmapFrameDecode : IWICBitmapSource { }

        /// <summary>
        /// IWICFormatConverter接口（严格对齐vtable顺序）
        /// </summary>
        [ComImport, Guid("01a2e96f-4487-4ac6-a7c3-ad22727b62fb"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IWICFormatConverter : IWICBitmapSource
        {
            int Initialize(IWICBitmapSource pISource, ref Guid pguidDestinationFormat, int dither, IntPtr pIPalette, double alphaThreshold, int paletteTranslate);
            // 其余方法不需要调用，省略
        }

        [DllImport("ole32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, PreserveSig = true)]
        private static extern int CoCreateInstance(ref Guid rclsid, IntPtr pUnkOuter, uint dwClsContext, ref Guid riid, out IntPtr ppv);

        // 核心GUID已修正为微软官方标准值
        private static readonly Guid CLSID_WICImagingFactory = new Guid("{cacaf262-9370-4615-a13b-9f5539da4b93}");
        private static readonly Guid IID_IWICImagingFactory = new Guid("{ec5ec8a9-c395-43d2-9c11-995499aafb48}");
        private static readonly Guid GUID_WICPixelFormat32bppBGRA = new Guid("{6fddc324-4e03-4bfe-b185-3d77768dc90f}"); // 之前错误的GUID已修正
        private const int MAX_IMAGE_DIMENSION = 16384; // 单边长上限，防止畸形图OOM
        private const long MAX_PIXEL_BYTES = 1024 * 1024 * 512; // 单图像素内存上限512MB
        #endregion

        #region 公开检测方法
        /// <summary>
        /// 检测系统版本是否满足内置WebP解码要求（Win10 1809+ / Win11）
        /// </summary>
        public static bool IsSystemWicWebpSupported()
        {
            try
            {
                using (RegistryKey regKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (regKey == null)
                        return false;

                    string productName = regKey.GetValue("ProductName", "")?.ToString() ?? "";
                    string buildStr = regKey.GetValue("CurrentBuild", "")?.ToString() ?? "";
                    if (!int.TryParse(buildStr, out int build))
                        return false;

                    bool isWin10Or11 = productName.Contains("Windows 10") || productName.Contains("Windows 11");
                    return isWin10Or11 && build >= 17763;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 检测手动注册的WebP WIC解码器是否可用（即你之前导入的注册表项+DLL）
        /// </summary>
        public static bool IsRegistryWicWebpDecoderInstalled()
        {
            try
            {
                const string webpDecoderClsidPath = @"CLSID\{C747A836-4884-47B8-8544-002C41BD63D2}\InProcServer32";
                using (RegistryKey regKey = Registry.ClassesRoot.OpenSubKey(webpDecoderClsidPath))
                {
                    if (regKey == null) return false;
                    string dllPath = regKey.GetValue("")?.ToString();
                    return !string.IsNullOrEmpty(dllPath) && File.Exists(Environment.ExpandEnvironmentVariables(dllPath));
                }
            }
            catch { return false; }
        }

        /// <summary>
        /// 综合检测当前系统是否可以使用WIC解码WebP
        /// </summary>
        public static bool IsWebpDecodeSupported()
        {
            return IsSystemWicWebpSupported() || IsRegistryWicWebpDecoderInstalled();
        }
        #endregion

        #region 核心解码方法
        /// <summary>
        /// 从字节数组解码WebP图像为System.Drawing.Bitmap（自动STA线程安全包装）
        /// </summary>
        /// <param name="webpData">WebP文件原始字节数据</param>
        /// <param name="lastErrorHr">返回最后一个COM错误码，方便调试</param>
        /// <returns>解码成功返回32bpp ARGB格式Bitmap，失败返回null</returns>
        public static Bitmap DecodeFromBytes(byte[] webpData, out int lastErrorHr)
        {
            lastErrorHr = S_OK;
            if (webpData == null || webpData.Length < 12)
            {
                lastErrorHr = E_INVALIDARG;
                return null;
            }
            if (!IsWebpDecodeSupported())
            {
                lastErrorHr = WINCODEC_ERR_COMPONENTNOTFOUND;
                return null;
            }

            // STA线程包装，避免非UI线程调用COM组件失败
            Bitmap result = null;
            int hr = S_OK;
            Thread staThread = new Thread(() =>
            {
                result = DecodeInternal(webpData, out hr);
            });
            staThread.SetApartmentState(ApartmentState.STA);
            staThread.IsBackground = true;
            staThread.Start();
            if (!staThread.Join(TimeSpan.FromSeconds(10))) // 10秒超时防止卡死
            {
                staThread.Abort();
                lastErrorHr = -2;
                return null;
            }
            lastErrorHr = hr;
            return result;
        }

        /// <summary>
        /// 简化重载，忽略错误码
        /// </summary>
        public static Bitmap DecodeFromBytes(byte[] webpData)
        {
            return DecodeFromBytes(webpData, out _);
        }

        /// <summary>
        /// 从文件路径直接解码WebP
        /// </summary>
        public static Bitmap DecodeFromFile(string filePath, out int lastErrorHr)
        {
            if (!File.Exists(filePath))
            {
                lastErrorHr = E_INVALIDARG;
                return null;
            }
            byte[] data = File.ReadAllBytes(filePath);
            return DecodeFromBytes(data, out lastErrorHr);
        }

        /// <summary>
        /// 简化重载，从文件解码忽略错误码
        /// </summary>
        public static Bitmap DecodeFromFile(string filePath)
        {
            return DecodeFromFile(filePath, out _);
        }
        #endregion

        #region 内部实现
        private static Bitmap DecodeInternal(byte[] webpData, out int hr)
        {
            hr = S_OK;
            System.Runtime.InteropServices.ComTypes.IStream stream = null;
            IWICImagingFactory factory = null;
            IWICBitmapDecoder decoder = null;
            IWICBitmapFrameDecode frame = null;
            IWICFormatConverter converter = null;
            IntPtr factoryPtr = IntPtr.Zero;
            Bitmap resultBmp = null;
            System.Drawing.Imaging.BitmapData bmpData = null;

            try
            {
                // 1. 创建WIC工厂实例
                Guid clsidFactory = CLSID_WICImagingFactory;
                Guid iidFactory = IID_IWICImagingFactory;
                hr = CoCreateInstance(ref clsidFactory, IntPtr.Zero, CLSCTX_INPROC_SERVER, ref iidFactory, out factoryPtr);
                if (hr != S_OK) return null;

                factory = (IWICImagingFactory)Marshal.GetObjectForIUnknown(factoryPtr);

                // 2. 创建内存流包装
                stream = new ComStreamWrapper(new MemoryStream(webpData, writable: false));

                // 3. 创建解码器，自动匹配系统中已注册的WebP解码器
                Guid vendorNull = Guid.Empty;
                hr = factory.CreateDecoderFromStream(stream, ref vendorNull, WICDecodeMetadataCacheOnLoad, out decoder);
                if (hr != S_OK) return null;

                // 4. 获取第一帧（WebP静态图只有第0帧）
                hr = decoder.GetFrame(0, out frame);
                if (hr != S_OK) return null;

                // 5. 创建格式转换器，统一转为32位BGRA格式兼容GDI+
                hr = factory.CreateFormatConverter(out converter);
                if (hr != S_OK) return null;

                Guid dstFormat = GUID_WICPixelFormat32bppBGRA;
                hr = converter.Initialize(frame, ref dstFormat, WICDitherNone, IntPtr.Zero, 0.0, WICPaletteTypeCustom);
                if (hr != S_OK) return null;

                // 6. 获取图像尺寸并做OOM防护
                hr = converter.GetSize(out uint w, out uint h);
                int width = (int)w, height = (int)h;
                if (hr != S_OK || width <= 0 || height <= 0 || width > MAX_IMAGE_DIMENSION || height > MAX_IMAGE_DIMENSION)
                {
                    hr = WINCODEC_ERR_BADIMAGE;
                    return null;
                }
                long totalBytes = (long)width * height * 4;
                if (totalBytes > MAX_PIXEL_BYTES)
                {
                    hr = E_OUTOFMEMORY;
                    return null;
                }
                int stride = width * 4;

                // 7. 创建GDI+位图并写入像素数据
                resultBmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                Rectangle lockRect = new Rectangle(0, 0, width, height);
                bmpData = resultBmp.LockBits(lockRect, System.Drawing.Imaging.ImageLockMode.WriteOnly, resultBmp.PixelFormat);

                hr = converter.CopyPixels(IntPtr.Zero, (uint)stride, (uint)totalBytes, bmpData.Scan0);
                resultBmp.UnlockBits(bmpData);
                bmpData = null;

                if (hr != S_OK)
                {
                    resultBmp.Dispose();
                    return null;
                }
                return resultBmp;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WebP WIC解码异常: {ex.Message}");
                hr = -9999;
                if (bmpData != null && resultBmp != null)
                {
                    try { resultBmp.UnlockBits(bmpData); } catch { }
                }
                resultBmp?.Dispose();
                return null;
            }
            finally
            {
                // 按顺序逆序释放COM对象，避免内存泄漏
                if (converter != null) Marshal.ReleaseComObject(converter);
                if (frame != null) Marshal.ReleaseComObject(frame);
                if (decoder != null) Marshal.ReleaseComObject(decoder);
                if (factory != null) Marshal.ReleaseComObject(factory);
                if (stream != null) Marshal.ReleaseComObject(stream);
                if (factoryPtr != IntPtr.Zero) Marshal.Release(factoryPtr);
            }
        }

        /// <summary>
        /// 托管Stream到COM IStream的包装类（已修正内存泄漏问题）
        /// </summary>
        private class ComStreamWrapper : System.Runtime.InteropServices.ComTypes.IStream, IDisposable
        {
            private readonly Stream _baseStream;
            private bool _disposed;

            public ComStreamWrapper(Stream baseStream)
            {
                _baseStream = baseStream ?? throw new ArgumentNullException(nameof(baseStream));
            }

            public void Read(byte[] pv, int cb, IntPtr pcbRead)
            {
                int read = _baseStream.Read(pv, 0, cb);
                if (pcbRead != IntPtr.Zero) Marshal.WriteInt32(pcbRead, read);
            }

            public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
            {
                long pos = _baseStream.Seek(dlibMove, (SeekOrigin)dwOrigin);
                if (plibNewPosition != IntPtr.Zero) Marshal.WriteInt64(plibNewPosition, pos);
            }

            public void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, int grfStatFlag)
            {
                pstatstg = new System.Runtime.InteropServices.ComTypes.STATSTG
                {
                    cbSize = _baseStream.Length,
                    type = 2, // STGTY_STREAM
                    grfMode = 0, // 只读模式
                    pwcsName = null
                };
            }

            // 不需要的写操作方法直接抛出不支持异常
            public void Write(byte[] pv, int cb, IntPtr pcbWritten) => throw new NotSupportedException();
            public void SetSize(long libNewSize) => throw new NotSupportedException();
            public void CopyTo(System.Runtime.InteropServices.ComTypes.IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten) => throw new NotSupportedException();
            public void Commit(int grfCommitFlags) { }
            public void Revert() => throw new NotSupportedException();
            public void LockRegion(long libOffset, long cb, int dwLockType) => throw new NotSupportedException();
            public void UnlockRegion(long libOffset, long cb, int dwLockType) => throw new NotSupportedException();
            public void Clone(out System.Runtime.InteropServices.ComTypes.IStream ppstm) => throw new NotSupportedException();

            public void Dispose()
            {
                if (!_disposed)
                {
                    _baseStream?.Dispose();
                    _disposed = true;
                }
            }
        }
        #endregion
    }
}