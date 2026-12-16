using System;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.IO;
using System.Drawing.Drawing2D;

class MakeSprites
{
    static void Main()
    {
        string output = Path.Combine("Tools", "Generated");
        string[] names = { "Boat", "Patrol", "Cruiser", "Liner", "Launcher", "Torpedo" };
        string[] labels = { "КАТЕР", "СТОРОЖЕВИК", "КРЕЙСЕР", "ЛАЙНЕР", "АППАРАТ", "" };
        int[] widths = { 124, 160, 192, 226, 124, 10 };
        int[] heights = { 42, 42, 42, 42, 44, 28 };
        foreach (string name in names)
        {
            if (File.Exists(Path.Combine(output, name + ".png")))
            {
                Console.Write("Generated PNG files already exist. Overwrite? Type YES: ");
                if (Console.ReadLine() != "YES") return;
                break;
            }
        }
        if (File.Exists(Path.Combine(output, "Chart.png")))
        {
            Console.Write("Chart.png already exists. Overwrite? Type YES: ");
            if (Console.ReadLine() != "YES") return;
        }
        Directory.CreateDirectory(output);
        DrawChart(Path.Combine(output, "Chart.png"));
        for (int i = 0; i < names.Length; i++)
        {
            using (Bitmap bitmap = new Bitmap(widths[i] * 3, heights[i] * 3))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Font font = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(Color.FromArgb(16, 40, 66)))
            using (StringFormat format = new StringFormat())
            {
                graphics.Clear(Color.White);
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                graphics.DrawString(labels[i], font, brush,
                    new RectangleF(0, 0, bitmap.Width, bitmap.Height), format);
                bitmap.Save(Path.Combine(output, names[i] + ".png"), ImageFormat.Png);
                Console.WriteLine(names[i] + ": " + bitmap.Width + "x" + bitmap.Height);
            }
        }
    }
    static void DrawChart(string path)
    {
        using (Bitmap bitmap = new Bitmap(2560, 1040))
        using (Graphics g = Graphics.FromImage(bitmap))
        using (LinearGradientBrush sea = new LinearGradientBrush(
            new Rectangle(0, 0, 1280, 520), Color.FromArgb(16, 80, 107),
            Color.FromArgb(11, 51, 79), LinearGradientMode.Vertical))
        using (Pen grid = new Pen(Color.FromArgb(22, 103, 201, 215), 0.5f))
        using (Pen plus = new Pen(Color.FromArgb(36, 140, 216, 223), 0.6f))
        using (Pen coast = new Pen(Color.FromArgb(35, 103, 201, 215), 0.8f))
        using (Pen lane = new Pen(Color.FromArgb(65, 103, 201, 215), 1))
        using (Pen ruler = new Pen(Color.FromArgb(80, 103, 201, 215), 0.8f))
        using (Pen major = new Pen(Color.FromArgb(110, 125, 216, 226), 1))
        {
            g.ScaleTransform(2, 2);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillRectangle(sea, 0, 0, 1280, 520);
            for (int x = 640 - 43 * 15; x <= 1280; x += 43)
                g.DrawLine(grid, x, 0, x, 520);
            for (int y = 68 - 43 * 2; y <= 520; y += 43)
                g.DrawLine(grid, 0, y, 1280, y);
            for (int x = 640 - 86 * 8; x <= 1280; x += 86)
                for (int y = 68 - 86; y <= 520; y += 86)
                {
                    g.DrawLine(plus, x - 2, y, x + 2, y);
                    g.DrawLine(plus, x, y - 2, x, y + 2);
                }
            // Smooth, irregular coastal contours stay inside the edge bands.
            for (int side = 0; side < 2; side++)
                for (int contour = 0; contour < 4; contour++)
                {
                    PointF[] points = new PointF[9];
                    for (int p = 0; p < points.Length; p++)
                    {
                        float x = 20 + contour * 27 + (float)Math.Sin(p * 1.3 + contour) * 13;
                        points[p] = new PointF(side == 0 ? x : 1280 - x, p * 70 - 20);
                    }
                    g.DrawCurve(coast, points, 0.65f);
                }
            lane.DashPattern = new float[] { 14, 10 };
            int[] lanes = { 68, 154, 240, 326 };
            for (int row = 0; row < lanes.Length; row++)
            {
                int y = lanes[row];
                g.DrawLine(lane, 50, y, 1230, y);
                int direction = row % 2 == 0 ? 1 : -1;
                using (Pen arrow = new Pen(lane.Color, 1))
                    foreach (int edge in new int[] { 57, 1216 })
                        for (int n = 0; n < 2; n++)
                        {
                            int x = edge + n * 7;
                            g.DrawLines(arrow, new Point[] {
                                new Point(x - direction * 3, y - 4),
                                new Point(x + direction * 3, y),
                                new Point(x - direction * 3, y + 4) });
                        }
            }
            g.DrawLine(ruler, 40, 396, 1240, 396);
            for (int x = 40; x <= 1240; x += 20)
            {
                bool longTick = (x - 40) % 100 == 0;
                g.DrawLine(longTick ? major : ruler, x, 396, x, 396 + (longTick ? 10 : 5));
            }
            bitmap.Save(path, ImageFormat.Png);
            Console.WriteLine("Chart: 2560x1040");
        }
    }}
