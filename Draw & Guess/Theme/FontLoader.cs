using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.IO;

namespace Draw___Guess.Theme;

public static class FontLoader
{
    private static PrivateFontCollection? _pfc;
    private static bool _initialized;

    public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);

        EnsureLoaded();
        if (_pfc is { Families.Length: > 0 })
        {
            try
            {
                return new Font(_pfc.Families[0], size, style, GraphicsUnit.Point);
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

    private static void EnsureLoaded()
    {
        if (_initialized) return;
        _initialized = true;

        try
        {
            string fontsDir = Path.Combine(AppContext.BaseDirectory, "Resources", "Fonts");
            if (!Directory.Exists(fontsDir)) return;

            _pfc = new PrivateFontCollection();
            foreach (string file in Directory.GetFiles(fontsDir, "*.ttf"))
            {
                _pfc.AddFontFile(file);
            }
        }
        catch
        {
            _pfc = null;
        }
    }
}
