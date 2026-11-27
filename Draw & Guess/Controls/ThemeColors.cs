using System.Drawing;

namespace Draw___Guess.Controls;

/// <summary>
/// Design System chuẩn xác theo hình ảnh:
/// - Nền chính: Xanh tím đậm #4B459E với doodle trắng
/// - Panel chính: Hồng sáng #FEA6D7
/// - Input Box: Xanh tím #47458C bo góc viên thuốc, viền trắng, chữ trắng
/// - Nút bấm: Xanh đậm #3B388F viền trắng bo tròn
/// - Label: Chữ trắng đậm
/// </summary>
public static class ThemeColors
{
    // ── Nền chính ──
    public static readonly Color PrimaryBg          = ColorTranslator.FromHtml("#4B459E");
    public static readonly Color PrimaryBgDark      = ColorTranslator.FromHtml("#38327E");

    // ── Panel hồng ──
    public static readonly Color PanelPink          = ColorTranslator.FromHtml("#FEA6D7");
    public static readonly Color PanelPinkLight     = ColorTranslator.FromHtml("#FFBEE3");

    // ── Input Box (giống ảnh ui-Login) ──
    public static readonly Color InputBg            = ColorTranslator.FromHtml("#47458C");
    public static readonly Color InputBorder        = Color.White;
    public static readonly Color InputBorderFocus   = Color.FromArgb(255, 255, 120); // vàng nhạt khi focus
    public static readonly Color InputText          = Color.White;
    public static readonly Color InputPlaceholder   = Color.FromArgb(200, 255, 255, 255);
    public static readonly Color TextBoxBorder      = Color.White;

    // ── Nút bấm ──
    public static readonly Color ButtonPrimary      = ColorTranslator.FromHtml("#3B388F");
    public static readonly Color ButtonPrimaryHover = ColorTranslator.FromHtml("#4F4CA8");
    public static readonly Color ButtonSecondary    = ColorTranslator.FromHtml("#4F4CA8");
    public static readonly Color ButtonSecondaryHover = ColorTranslator.FromHtml("#635FD0");
    public static readonly Color ButtonBorder       = Color.White;
    public static readonly Color ButtonText         = Color.White;

    // ── Text & Link ──
    public static readonly Color TextWhite          = Color.White;
    public static readonly Color TextDark           = Color.FromArgb(40, 40, 40);
    public static readonly Color LabelWhite         = Color.White;
    public static readonly Color LinkPurple         = ColorTranslator.FromHtml("#2E2875");

    // ── Họa tiết Doodle ──
    public static readonly Color DoodleColor        = Color.FromArgb(45, 255, 255, 255);

    // ── Bo góc ──
    public const int PanelRadius   = 30;
    public const int InputRadius   = 16;
    public const int ButtonRadius  = 16;

    /// <summary>Lấy font chữ hỗ trợ đầy đủ tiếng Việt (Segoe UI / Tahoma / Arial)</summary>
    public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
    {
        string[] candidates = ["Segoe UI", "Tahoma", "Arial"];
        foreach (string name in candidates)
        {
            try
            {
                var f = new Font(name, size, style, GraphicsUnit.Point);
                if (f.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return f;
                f.Dispose();
            }
            catch { }
        }
        return new Font("Arial", size, style, GraphicsUnit.Point);
    }
}
