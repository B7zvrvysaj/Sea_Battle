using UnityEngine;
using UnityEngine.UI;

// Один UI-меш на корабль. В локальных координатах нос всегда слева.
public class ShipWake : PixelWake
{
    private int halfWidth;
    private int frame = -1;

    public void Draw(int width, float distance)
    {
        // Пена сдвигается на 4 пикселя по мере движения корабля.
        int nextFrame = Mathf.FloorToInt(distance / 4f) & 15;
        if (nextFrame == frame && halfWidth == width / 2)
            return;

        frame = nextFrame;
        halfWidth = width / 2;
        rectTransform.sizeDelta = new Vector2(width + 144, 64);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        for (int side = -1; side <= 1; side += 2)
        {
            // Две короткие ступенчатые волны расходятся от носа.
            for (int i = 0; i < 10; i++)
            {
                int x = -halfWidth + i * 4;
                int y = side * (4 + i * 2);
                int alpha = (i - frame) % 4 == 0 ? 230 : 145;
                Foam(mesh, x, y, 6, alpha - i * 9);
                if ((i - frame + side) % 4 == 0)
                    Foam(mesh, x - 2, y + side * 4, 2, 135);
            }

            // За кормой полоски пены расходятся в стороны и исчезают.
            for (int i = 0; i < 8; i++)
            {
                int age = (frame + i * 2 + (side > 0 ? 1 : 0)) % 16;
                int x = halfWidth - 4 + age * 4;
                int y = side * (6 + age / 2 * 2 + i % 3 * 2);
                int alpha = 220 - age * 13;
                Foam(mesh, x, y, 10 - age / 4 * 2, alpha);
                Foam(mesh, x + 2, y + side * 2, 4, alpha / 2);
                Foam(mesh, x + 4, side * (i % 3 * 2), 4, alpha / 2);
            }
        }
    }
}
