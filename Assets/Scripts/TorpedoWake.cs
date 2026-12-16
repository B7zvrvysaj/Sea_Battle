using UnityEngine;
using UnityEngine.UI;

public class TorpedoWake : PixelWake
{
    private const int Length = 56;
    private int distance;

    protected override void Awake()
    {
        base.Awake();
        // Верх следа совпадает с нижним краем торпеды.
        rectTransform.anchorMin = rectTransform.anchorMax = new Vector2(0.5f, 0f);
        rectTransform.pivot = new Vector2(0.5f, 1f);
        rectTransform.sizeDelta = new Vector2(24, Length);
        rectTransform.anchoredPosition = Vector2.zero;
    }

    public void Draw(float distanceFromLauncher)
    {
        float halfHeight = ((RectTransform)transform.parent).rect.height / 2f;
        int next = Mathf.Max(0, Mathf.FloorToInt(distanceFromLauncher - halfHeight));
        if (next == distance)
            return;

        distance = next;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        int length = Mathf.Min(distance, Length);
        // Пена у хвоста постепенно распадается на отдельные пузырьки.
        for (int d = 0; d + 2 <= length; d += 2)
        {
            int phase = (distance - d) / 2;
            int alpha = 220 - d * 4;
            if (d < 12 || phase % 3 != 0)
                Foam(mesh, phase % 3 - 2, -d - 1, 2, alpha);

            for (int side = -1; side <= 1; side += 2)
            {
                if ((phase + side) % 4 == 0 || (d > 28 && phase % 2 == 0))
                    continue;

                int spread = 2 + d / 8 + phase % 2;
                Foam(mesh, side * spread - 1, -d - 1, 2, alpha * 3 / 4);
            }
        }
    }
}
