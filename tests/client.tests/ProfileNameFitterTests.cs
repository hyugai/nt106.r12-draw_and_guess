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
