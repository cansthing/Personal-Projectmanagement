using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Projectmanagement.Helper
{

    public class FileIcon
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SHGetFileInfo(
            string pszPath,
            uint dwFileAttributes,
            ref SHFILEINFO psfi,
            uint cbSizeFileInfo,
            uint uFlags);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        // Flags
        const uint SHGFI_ICON = 0x000000100;
        const uint SHGFI_USEFILEATTRIBUTES = 0x000000010;
        const uint FILE_ATTRIBUTE_NORMAL = 0x00000080;
        const uint SHGFI_SMALLICON = 0x000000001;
        const uint SHGFI_LARGEICON = 0x000000000;

        /// <summary>
        /// Holt das Icon einer echten Datei.
        /// </summary>
        public static Icon GetIcon(string filePath, bool smallIcon = false)
        {
            SHFILEINFO shinfo = new SHFILEINFO();
            SHGetFileInfo(
                filePath,
                0,
                ref shinfo,
                (uint)Marshal.SizeOf(shinfo),
                SHGFI_ICON | (smallIcon ? SHGFI_SMALLICON : SHGFI_LARGEICON));

            return Icon.FromHandle(shinfo.hIcon);
        }

        /// <summary>
        /// Holt das Standard-Icon für eine Dateiendung (ohne echte Datei).
        /// </summary>
        public static Icon GetIconByExtension(string extension, bool smallIcon = false)
        {
            if (!extension.StartsWith(".")) extension = "." + extension;

            SHFILEINFO shinfo = new SHFILEINFO();
            SHGetFileInfo(
                extension,
                FILE_ATTRIBUTE_NORMAL,
                ref shinfo,
                (uint)Marshal.SizeOf(shinfo),
                SHGFI_ICON | SHGFI_USEFILEATTRIBUTES | (smallIcon ? SHGFI_SMALLICON : SHGFI_LARGEICON));

            return Icon.FromHandle(shinfo.hIcon);
        }

        /// <summary>
        /// Holt das Standard-Icon für eine Dateiendung als WPF-ImageSource.
        /// </summary>
        public static ImageSource GetImageSourceByExtension(string extension, bool smallIcon = false)
        {
            using (Icon icon = GetIconByExtension(extension, smallIcon))
            {
                return Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
        }

        /// <summary>
        /// Holt das Icon einer echten Datei als WPF-ImageSource.
        /// </summary>
        public static ImageSource GetImageSource(string filePath, bool smallIcon = false)
        {
            using (Icon icon = GetIcon(filePath, smallIcon))
            {
                return Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
        }
    }
}
