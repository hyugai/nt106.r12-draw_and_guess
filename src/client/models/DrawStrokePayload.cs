namespace Draw___Guess.Models
{
    public enum DrawTool
    {
        Pen = 0,
        Eraser = 1,
        Fill = 2
    }

    public class DrawStrokePayload
    {
        // Tọa độ chuẩn hóa trong khoảng [0.0, 1.0]
        public float X1 { get; set; }
        public float Y1 { get; set; }
        public float X2 { get; set; }
        public float Y2 { get; set; }
        public int ColorArgb { get; set; }
        public float Width { get; set; }
        public DrawTool Tool { get; set; } = DrawTool.Pen;
    }

    public class DrawFillPayload
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int ColorArgb { get; set; }
    }
}
