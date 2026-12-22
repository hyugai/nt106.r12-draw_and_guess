using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace client.tests;

public sealed class ProfileNameFitterTests
{
    private const int BaseWidth = 60;
    private const int PanelRight = 500;

    private readonly Panel _panel = new() { Bounds = new Rectangle(350, 10, 150, 42) };
    private readonly Label _name = new() { Bounds = new Rectangle(44, 6, BaseWidth, 30) };
    private readonly Button _leave = new() { Bounds = new Rectangle(108, 5, 32, 32) };
    private readonly Button _start = new() { Bounds = new Rectangle(258, 10, 84, 42) };

    private ProfileNameFitter Create(string username)
    {
        _panel.Controls.AddRange([_name, _leave]);
        _name.Text = username;
        return new ProfileNameFitter(_panel, _name, _leave, _start);
    }

    [Fact]
    public void ShortName_KeepsDesignedLayout()
    {
        Create("An").Fit(maxExtraWidth: 200);

        Assert.Equal(new Rectangle(350, 10, 150, 42), _panel.Bounds);
        Assert.Equal(BaseWidth, _name.Width);
    }

    [Fact]
    public void LongName_WidensPanelToTheLeftAndKeepsSpacing()
    {
        Create("Nguyen_Thi_Thanh_Huy").Fit(maxExtraWidth: 400);

        Assert.True(_name.Width >= TextRenderer.MeasureText(_name.Text, _name.Font).Width);
        Assert.Equal(PanelRight, _panel.Right);
        Assert.Equal(4, _leave.Left - _name.Right);
        Assert.Equal(10, _panel.Width - _leave.Right);
        Assert.Equal(8, _panel.Left - _start.Right);
    }

    [Fact]
    public void Detail_SitsUnderNameAndWidensPanelWithIt()
    {
        using var small = new Font("Arial", 7.5F);
        var email = new Label { Text = "nguyen.thi.thanh.huy@example.com", Font = small };
        _panel.Controls.AddRange([_name, _leave, email]);
        _name.Text = "An";
        var fitter = new ProfileNameFitter(_panel, _name, _leave, _start, email);

        fitter.Fit(maxExtraWidth: 400);

        Assert.True(email.Width >= TextRenderer.MeasureText(email.Text, small).Width);
        Assert.Equal(_name.Bottom, email.Top);
        Assert.Equal(_name.Left, email.Left);
        Assert.InRange(_name.Top, 0, _panel.Height);
        Assert.InRange(email.Bottom, 0, _panel.Height);
        Assert.Equal(PanelRight, _panel.Right);

        fitter.Fit(maxExtraWidth: 10);
        Assert.Equal(BaseWidth + 10, email.Width);
        Assert.True(email.AutoEllipsis);
    }

    // The sizes stand for the fonts of both lines at display scales from 100% to 200%.
    [Theory]
    [InlineData(5F)]
    [InlineData(6.25F)]
    [InlineData(7.5F)]
    [InlineData(8.75F)]
    [InlineData(9.5F)]
    [InlineData(10F)]
    [InlineData(12.7F)]
    public void ShortenedText_IsStillDrawn(float fontSize)
    {
        _name.BackColor = Color.Black;
        _name.ForeColor = Color.White;
        _name.Height = 60;
        _name.Font = Draw___Guess.Theme.FontLoader.GetFont(fontSize);
        var fitter = Create("nguyen.thi.thanh.huy@example.com");

        foreach (var extraWidth in new[] { 0, 400 })
        {
            fitter.Fit(extraWidth);
            using var image = new Bitmap(_name.Width, _name.Height);
            _name.DrawToBitmap(image, new Rectangle(Point.Empty, _name.Size));
            Assert.Contains(
                Enumerable.Range(0, image.Width * image.Height),
                i => image.GetPixel(i % image.Width, i / image.Width).R > 120);
        }
    }

    [Fact]
    public void LimitedSpace_ShortensNameThenRecoversWhenSpaceReturns()
    {
        var fitter = Create("Nguyen_Thi_Thanh_Huy");

        fitter.Fit(maxExtraWidth: 10);
        Assert.Equal(BaseWidth + 10, _name.Width);
        Assert.True(_name.AutoEllipsis);

        fitter.Fit(maxExtraWidth: -50);
        Assert.Equal(new Rectangle(350, 10, 150, 42), _panel.Bounds);

        fitter.Fit(maxExtraWidth: 400);
        fitter.Fit(maxExtraWidth: 400);
        Assert.True(_name.Width >= TextRenderer.MeasureText(_name.Text, _name.Font).Width);
        Assert.Equal(PanelRight, _panel.Right);
        Assert.Equal(8, _panel.Left - _start.Right);
    }
}
