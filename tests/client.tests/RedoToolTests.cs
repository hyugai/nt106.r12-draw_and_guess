using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Room;

namespace client.tests;

public sealed class RedoToolTests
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
    public void DrawingCanvas_UndoAndRedo_LocalModeRestoresStroke()
    {
        using var canvas = new DrawingCanvas();
        var stroke = new Stroke
        {
            Tool = DrawTool.Pen,
            Color = Color.Black,
            Size = 4f,
            Points = [new PointF(0.1f, 0.1f), new PointF(0.4f, 0.4f)]
        };

        canvas.ApplyRemoteStroke(stroke);
        Assert.True(canvas.CanUndo);
        Assert.False(canvas.CanRedo);

        Assert.True(canvas.Undo());
        Assert.False(canvas.CanUndo);
        Assert.True(canvas.CanRedo);

        Assert.True(canvas.RequestRedo());
        Assert.True(canvas.CanUndo);
        Assert.False(canvas.CanRedo);
    }

    [Fact]
    public void DrawingCanvas_ServerMode_RequestRedoEmitsStrokeWithoutClearingUndo()
    {
        using var canvas = new DrawingCanvas { UseServerDrawing = true };
        Stroke? redone = null;
        canvas.RedoRequested += s => redone = s;

        var stroke = new Stroke
        {
            Tool = DrawTool.Pen,
            Color = Color.Red,
            Size = 5f,
            Points = [new PointF(0.2f, 0.2f), new PointF(0.5f, 0.5f)]
        };

        canvas.ApplyRemoteStroke(stroke);
        Assert.True(canvas.Undo());
        Assert.True(canvas.CanRedo);

        Assert.True(canvas.RequestRedo());
        Assert.Same(stroke, redone);
        Assert.False(canvas.CanRedo);
    }

    [Fact]
    public void DrawingCanvas_Clear_ClearsRedoStack()
    {
        using var canvas = new DrawingCanvas();
        canvas.ApplyRemoteStroke(new Stroke
        {
            Tool = DrawTool.Pen,
            Color = Color.Black,
            Size = 4f,
            Points = [new PointF(0.1f, 0.1f)]
        });
        canvas.Undo();
        Assert.True(canvas.CanRedo);

        canvas.Clear();
        Assert.False(canvas.CanRedo);
    }

    [Fact]
    public void UcGameBoard_ContainsRedoButton()
    {
        RunOnSta(() =>
        {
            using var board = new UcGameBoard();
            var redoButton = Descendants<ToolButton>(board)
                .SingleOrDefault(b => b.Tool == DrawTool.Redo);

            Assert.NotNull(redoButton);
            Assert.False(redoButton!.Enabled);
        });
    }
}
