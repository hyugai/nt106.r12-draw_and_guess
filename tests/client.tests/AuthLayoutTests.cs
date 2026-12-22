using Draw___Guess.Auth;
using Draw___Guess.Networking;
using System.Drawing;
using System.Windows.Forms;

namespace client.tests;

public class AuthLayoutTests
{
    [Theory]
    [InlineData(432, false, false)]
    [InlineData(480, false, false)]
    [InlineData(540, true, false)]
    [InlineData(576, true, false)]
    [InlineData(720, true, true)]
    public void LoginFitsBeforeHeaderIsAdded(int height, bool logo, bool avatars)
    {
        var layout = AuthLayout.Fit(height, 432, 66, 88);
        Assert.Equal(logo, layout.ShowLogo);
        Assert.Equal(avatars, layout.ShowAvatars);
        Assert.InRange(layout.PanelTop, 0, height - 432);
    }

    [Fact]
    public void OversizedPanelStartsAtTopForScrolling()
    {
        var layout = AuthLayout.Fit(480, 648, 99, 132);
        Assert.Equal(new AuthLayout(false, false, 0, 0), layout);
    }

    [Fact]
    public void ShortWindow_RegistrationIsReachableAndGoogleIsDisabledOnRemoteHttp()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var api = new ServerApi("http://game.example:8080");
                using var form = new FormAuth(api);
                form.Show();
                form.WindowState = FormWindowState.Normal;
                form.ClientSize = new Size(1024, 540);
                form.PerformLayout();
                var google = Assert.Single(form.Controls.Find("btnGoogle", true));
                var register = Assert.Single(form.Controls.Find("lnkRegister", true));
                var panel = Assert.IsType<Panel>(Assert.Single(form.Controls.Find("pnlHost", true)));
                Assert.False(google.Enabled);
                Assert.Contains("HTTPS", google.Text);
                Assert.True(Assert.Single(form.Controls.Find("btnLogin", true)).Enabled);
                var bounds = panel.RectangleToClient(register.RectangleToScreen(register.ClientRectangle));
                Assert.True(panel.DisplayRectangle.Contains(bounds), $"Link {bounds}, panel {panel.DisplayRectangle}");
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
