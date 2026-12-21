using System.Globalization;
using contracts.gameplay;
using Draw___Guess.Controls;

namespace Draw___Guess.Networking;

internal static class CanvasWire
{
    public static CanvasAction Encode(Stroke stroke)
    {
        var tool = stroke.Tool switch
        {
            DrawTool.Pen or DrawTool.Eraser => CanvasTool.Pen,
            DrawTool.Line => CanvasTool.Line,
            DrawTool.Rect => CanvasTool.Rectangle,
            DrawTool.Ellipse => CanvasTool.Ellipse,
            DrawTool.Fill => CanvasTool.Fill,
            _ => throw new ArgumentOutOfRangeException(nameof(stroke), "Unsupported drawing tool.")
        };

        var count = Math.Min(stroke.Points.Count, CanvasLimits.MaximumPoints);
        var points = new DrawingPoint[count];
        for (int index = 0; index < count; index++)
        {
            var point = stroke.Points[count == 1 ? 0 : index * (stroke.Points.Count - 1) / (count - 1)];
            points[index] = new DrawingPoint(point.X, point.Y);
        }

        var color = $"#{stroke.Color.R:X2}{stroke.Color.G:X2}{stroke.Color.B:X2}";
        return new CanvasAction(CanvasActionKind.Draw, tool, points, color, Math.Min(stroke.Size, 50));
    }

    public static Stroke Decode(CanvasAction action)
    {
        var tool = action.Tool switch
        {
            CanvasTool.Pen => DrawTool.Pen,
            CanvasTool.Line => DrawTool.Line,
            CanvasTool.Rectangle => DrawTool.Rect,
            CanvasTool.Ellipse => DrawTool.Ellipse,
            CanvasTool.Fill => DrawTool.Fill,
            _ => throw new ArgumentOutOfRangeException(nameof(action), "Unsupported drawing tool.")
        };

        var rgb = int.Parse(action.Color!.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Stroke
        {
            Tool = tool,
            Color = Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255),
            Size = action.Width!.Value,
            Points = action.Points!.Select(point => new PointF(point.X, point.Y)).ToList()
        };
    }
}
