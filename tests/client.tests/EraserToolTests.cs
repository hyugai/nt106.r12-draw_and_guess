using System.Drawing;
using System.Windows.Forms;
using contracts.gameplay;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Room;

namespace client.tests;

public sealed class EraserToolTests
{
    private static void RunOnSta(Action action)
    {
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                captured = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (captured is not null)
            throw new InvalidOperationException("STA UI test failed.", captured);
    }

    private static IEnumerable<T> Descendants<T>(Control root) where T : Control
    {
        foreach (Control child in root.Controls)
        {
            if (child is T match)
                yield return match;

            foreach (var nested in Descendants<T>(child))
                yield return nested;
        }
    }

    [Fact]
    public void CanvasWire_Encode_EraserEncodesAsWhitePen()
    {
        var stroke = new Stroke
        {
            Tool = DrawTool.Eraser,
            Color = Color.White,
            Size = 18f,
            Points = [new PointF(0.1f, 0.2f), new PointF(0.3f, 0.4f)]
        };

        var action = CanvasWire.Encode(stroke);

        Assert.Equal(CanvasActionKind.Draw, action.Kind);
        Assert.Equal(CanvasTool.Pen, action.Tool);
        Assert.Equal("#FFFFFF", action.Color);
        Assert.Equal(18f, action.Width);
        Assert.Equal(2, action.Points!.Count);
    }

    [Fact]
    public void UcGameBoard_ContainsEraserButton_AndSelectsEraserTool()
    {
        RunOnSta(() =>
        {
            using var board = new UcGameBoard();
            var eraserButton = Descendants<ToolButton>(board)
                .SingleOrDefault(b => b.Tool == DrawTool.Eraser);

            Assert.NotNull(eraserButton);

            var method = typeof(UcGameBoard).GetMethod(
                "ToolButton_Click",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert.NotNull(method);
            method!.Invoke(board, [eraserButton, EventArgs.Empty]);

            Assert.Equal(DrawTool.Eraser, board.Canvas.CurrentTool);
            Assert.True(eraserButton!.Selected);
        });
    }
}
