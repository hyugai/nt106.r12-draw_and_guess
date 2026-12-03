using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Draw___Guess.Drawing;

/// <summary>Iterative flood-fill implementation for the ARGB drawing bitmap.</summary>
internal static class FloodFill
{
    public static void Apply(Bitmap bitmap, Point start, Color replacement)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        if (start.X < 0 || start.X >= bitmap.Width || start.Y < 0 || start.Y >= bitmap.Height)
            return;

        Rectangle bounds = new(Point.Empty, bitmap.Size);
        BitmapData data = bitmap.LockBits(bounds, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        try
        {
            int byteCount = Math.Abs(data.Stride) * bitmap.Height;
            byte[] pixels = new byte[byteCount];
            Marshal.Copy(data.Scan0, pixels, 0, byteCount);

            int target = GetArgb(pixels, data.Stride, start.X, start.Y);
            if (target == replacement.ToArgb())
                return;

            var pending = new Queue<Point>();
            pending.Enqueue(start);
            while (pending.Count > 0)
            {
                Point point = pending.Dequeue();
                if (point.X < 0 || point.X >= bitmap.Width || point.Y < 0 || point.Y >= bitmap.Height ||
                    GetArgb(pixels, data.Stride, point.X, point.Y) != target)
                    continue;

                SetArgb(pixels, data.Stride, point.X, point.Y, replacement.ToArgb());
                pending.Enqueue(new Point(point.X - 1, point.Y));
                pending.Enqueue(new Point(point.X + 1, point.Y));
                pending.Enqueue(new Point(point.X, point.Y - 1));
                pending.Enqueue(new Point(point.X, point.Y + 1));
            }

            Marshal.Copy(pixels, 0, data.Scan0, byteCount);
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }

    private static int GetArgb(byte[] pixels, int stride, int x, int y)
    {
        int index = y * stride + x * 4;
        return pixels[index + 3] << 24 | pixels[index + 2] << 16 | pixels[index + 1] << 8 | pixels[index];
    }

    private static void SetArgb(byte[] pixels, int stride, int x, int y, int argb)
    {
        int index = y * stride + x * 4;
        pixels[index] = (byte)argb;
        pixels[index + 1] = (byte)(argb >> 8);
        pixels[index + 2] = (byte)(argb >> 16);
        pixels[index + 3] = (byte)(argb >> 24);
    }
}
