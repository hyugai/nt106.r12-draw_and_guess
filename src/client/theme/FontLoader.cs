using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Draw___Guess.Theme;

public static class FontLoader
{
    private static readonly object Sync = new();
    private static readonly List<IntPtr> MemoryFontHandles = [];
    private static PrivateFontCollection? _pfc;
    private static bool _initialized;

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern IntPtr AddFontMemResourceEx(
        IntPtr pbFont,
        uint cbFont,
        IntPtr pdv,
        [In] ref uint pcFonts);

    public static string? LoadedFamilyName =>
        _pfc is { Families.Length: > 0 } ? _pfc.Families[0].Name : null;

    public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);

        EnsureLoaded();
        if (_pfc is { Families.Length: > 0 })
        {
            try
            {
                FontFamily family = _pfc.Families[0];
                FontStyle effectiveStyle = style;
                if (!family.IsStyleAvailable(effectiveStyle))
                {
                    effectiveStyle = style.HasFlag(FontStyle.Bold) && family.IsStyleAvailable(FontStyle.Bold)
                        ? FontStyle.Bold
                        : FontStyle.Regular;
                }

                return new Font(family, size, effectiveStyle, GraphicsUnit.Point);
            }
            catch
            {
                // Fallback below
            }
        }

        string[] candidates = ["Segoe UI", "Trebuchet MS", "Tahoma", "Arial"];
        foreach (string name in candidates)
        {
            try
            {
                var f = new Font(name, size, style, GraphicsUnit.Point);
                if (f.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return f;
                f.Dispose();
            }
            catch
            {
            }
        }

        return new Font("Arial", size, style, GraphicsUnit.Point);
    }

    public static void ApplyFont(Control? root)
    {
        if (root == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        EnsureLoaded();
        if (_pfc is not { Families.Length: > 0 })
            return;

        string targetFamily = _pfc.Families[0].Name;
        ApplyFontRecursive(root, targetFamily);
    }

    private static void ApplyFontRecursive(Control control, string targetFamily)
    {
        Font current = control.Font;
        if (!current.FontFamily.Name.Equals(targetFamily, StringComparison.OrdinalIgnoreCase))
        {
            control.Font = GetFont(current.Size, current.Style);
        }

        foreach (Control child in control.Controls)
        {
            ApplyFontRecursive(child, targetFamily);
        }
    }

    private static void EnsureLoaded()
    {
        if (_initialized) return;
        lock (Sync)
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                string fontsDir = Path.Combine(AppContext.BaseDirectory, "Resources", "Fonts");
                if (!Directory.Exists(fontsDir)) return;

                var pfc = new PrivateFontCollection();
                string[] files = Directory.GetFiles(fontsDir, "*.ttf");
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);

                foreach (string file in files)
                {
                    byte[] fontBytes = File.ReadAllBytes(file);
                    if (fontBytes.Length == 0) continue;

                    IntPtr memPtr = Marshal.AllocCoTaskMem(fontBytes.Length);
                    try
                    {
                        Marshal.Copy(fontBytes, 0, memPtr, fontBytes.Length);
                        pfc.AddMemoryFont(memPtr, fontBytes.Length);

                        uint fontCount = 0;
                        IntPtr handle = AddFontMemResourceEx(memPtr, (uint)fontBytes.Length, IntPtr.Zero, ref fontCount);
                        if (handle != IntPtr.Zero)
                        {
                            MemoryFontHandles.Add(handle);
                        }
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(memPtr);
                    }
                }

                if (pfc.Families.Length > 0)
                {
                    _pfc = pfc;
                }
                else
                {
                    pfc.Dispose();
                }
            }
            catch
            {
                _pfc = null;
            }
        }
    }
}
