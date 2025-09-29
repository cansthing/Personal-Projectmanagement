using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Projectmanagement.Helper
{
    public class FileIcon
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SHGetFileInfo(
            string pszPath,
            uint dwFileAttributes,
            ref SHFILEINFO psfi,
            uint cbSizeFileInfo,
            uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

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
        private const uint SHGFI_ICON = 0x000000100;
        private const uint SHGFI_USEFILEATTRIBUTES = 0x000000010;
        private const uint FILE_ATTRIBUTE_NORMAL = 0x00000080;
        private const uint SHGFI_SMALLICON = 0x000000001;
        private const uint SHGFI_LARGEICON = 0x000000000;

        private static Icon? GetIconInternal(string path, bool smallIcon, bool useFileAttributes)
        {
            SHFILEINFO shinfo = new();
            uint flags = SHGFI_ICON | (smallIcon ? SHGFI_SMALLICON : SHGFI_LARGEICON);
            if (useFileAttributes) flags |= SHGFI_USEFILEATTRIBUTES;

            IntPtr result = SHGetFileInfo(
                path,
                useFileAttributes ? FILE_ATTRIBUTE_NORMAL : 0,
                ref shinfo,
                (uint)Marshal.SizeOf(shinfo),
                flags);

            if (result == IntPtr.Zero || shinfo.hIcon == IntPtr.Zero)
                return null;

            // Kopie erstellen, damit wir den Handle freigeben können
            Icon icon = (Icon)Icon.FromHandle(shinfo.hIcon).Clone();
            DestroyIcon(shinfo.hIcon);
            return icon;
        }

        public static Icon? GetIcon(string filePath, bool smallIcon = false) =>
            GetIconInternal(filePath, smallIcon, false);

        public static Icon? GetIconByExtension(string extension, bool smallIcon = false)
        {
            if (!extension.StartsWith(".")) extension = "." + extension;
            return GetIconInternal(extension, smallIcon, true);
        }

        public static ImageSource? GetImageSourceByExtension(string extension, bool smallIcon = false)
        {
            using Icon? icon = GetIconByExtension(extension, smallIcon);
            return icon != null
                ? Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromWidthAndHeight(
                        smallIcon ? 16 : 32,
                        smallIcon ? 16 : 32))
                : null;
        }

        public static ImageSource? GetImageSource(string filePath, bool smallIcon = false)
        {
            using Icon? icon = GetIcon(filePath, smallIcon);
            return icon != null
                ? Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromWidthAndHeight(
                        smallIcon ? 16 : 32,
                        smallIcon ? 16 : 32))
                : null;
        }

        public static ImageSource? GetDefaultAppIcon(string extension, bool smallIcon = false)
        {
            if (!extension.StartsWith(".")) extension = "." + extension;

            // 1. Registry: ProgID für die Extension holen
            using var extKey = Registry.ClassesRoot.OpenSubKey(extension);
            var progId = extKey?.GetValue(null)?.ToString();
            if (string.IsNullOrEmpty(progId)) return null;

            // 2. Registry: Standard-Icon-Pfad für das ProgID holen
            using var iconKey = Registry.ClassesRoot.OpenSubKey($"{progId}\\DefaultIcon");
            var iconValue = iconKey?.GetValue(null)?.ToString();
            if (string.IsNullOrEmpty(iconValue)) return null;

            // 3. Pfad und optionalen Icon-Index extrahieren
            string iconPath = iconValue;
            int iconIndex = 0;
            if (iconValue.Contains(","))
            {
                var parts = iconValue.Split(',');
                iconPath = parts[0].Trim('"');
                int.TryParse(parts[1], out iconIndex);
            }

            if (!File.Exists(iconPath)) return null;

            // 4. Icon aus der EXE/DLL extrahieren
            IntPtr[] large = new IntPtr[1];
            IntPtr[] small = new IntPtr[1];
            ExtractIconEx(iconPath, iconIndex, large, small, 1);

            IntPtr hIcon = smallIcon ? small[0] : large[0];
            if (hIcon == IntPtr.Zero) return null;

            try
            {
                var imageSource = Imaging.CreateBitmapSourceFromHIcon(
                    hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                imageSource.Freeze();
                return imageSource;
            }
            finally
            {
                DestroyIcon2(hIcon);
            }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern uint ExtractIconEx(string lpszFile, int nIconIndex,
            IntPtr[] phiconLarge, IntPtr[] phiconSmall, uint nIcons);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon2(IntPtr hIcon);
    }
}
