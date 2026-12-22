namespace Draw___Guess.Auth;

// Keep the form usable before reserving space for the decorative header.
internal readonly record struct AuthLayout(bool ShowLogo, bool ShowAvatars, int Top, int PanelTop)
{
    public static AuthLayout Fit(int height, int panel, int logo, int avatars)
    {
        int spare = height - panel;
        bool showLogo = spare >= logo + 32;
        bool showAvatars = spare >= logo + 6 + avatars + 32;
        int header = showLogo ? logo + (showAvatars ? 6 + avatars : 0) : 0;
        int gap = showLogo ? Math.Clamp((spare - header) / 10, 16, 36) : 0;
        int top = Math.Max(0, (spare - header - gap) / 2);
        return new(showLogo, showAvatars, top, top + header + gap);
    }
}
