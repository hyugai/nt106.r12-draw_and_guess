using System.Drawing;
using contracts.gameplay;
using Draw___Guess.Controls;
using Draw___Guess.Networking;

namespace client.tests;

public sealed class CanvasWireTests
{
    [Theory]
    [InlineData(DrawTool.Pen, CanvasTool.Pen)]
    [InlineData(DrawTool.Line, CanvasTool.Line)]
    [InlineData(DrawTool.Rect, CanvasTool.Rectangle)]
    [InlineData(DrawTool.Ellipse, CanvasTool.Ellipse)]
    [InlineData(DrawTool.Fill, CanvasTool.Fill)]
    public void ToolsRoundTripWithTheSameCanvasCoordinates(DrawTool controlTool, CanvasTool wireTool)
    {
        var stroke = new Stroke
        {
            Tool = controlTool,
            Color = Color.FromArgb(17, 34, 51),
            Size = 7,
            Points = controlTool == DrawTool.Fill ? [new PointF(0.1f, 0.3f)] : [new(0.1f, 0.3f), new(0.7f, 0.9f)]
        };

        var action = CanvasWire.Encode(stroke);
        var received = CanvasWire.Decode(action);

        Assert.Equal(wireTool, action.Tool);
        Assert.Equal("#112233", action.Color);
        Assert.Equal(stroke.Tool, received.Tool);
        Assert.Equal(stroke.Color, received.Color);
        Assert.Equal(stroke.Size, received.Size);
        Assert.Equal(stroke.Points, received.Points);
    }

    [Fact]
    public void LongPenStroke_PreservesBothEndpointsWithinServerPointLimit()
    {
        var stroke = new Stroke
        {
            Size = 60,
            Points = Enumerable.Range(0, 1001).Select(index => new PointF(index / 1000f, 0.25f)).ToList()
        };

        var action = CanvasWire.Encode(stroke);

        Assert.Equal(CanvasLimits.MaximumPoints, action.Points!.Count);
        Assert.Equal(new DrawingPoint(0, 0.25f), action.Points[0]);
        Assert.Equal(new DrawingPoint(1, 0.25f), action.Points[^1]);
        Assert.Equal(50, action.Width);
    }
}
