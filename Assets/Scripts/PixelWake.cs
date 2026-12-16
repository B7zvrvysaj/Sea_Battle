using UnityEngine;
using UnityEngine.UI;

public abstract class PixelWake : MaskableGraphic
{
    public static T Attach<T>(Image owner) where T : PixelWake
    {
        var child = new GameObject("Wake", typeof(RectTransform), typeof(CanvasRenderer), typeof(T));
        child.layer = owner.gameObject.layer;
        child.transform.SetParent(owner.transform, false);
        T wake = child.GetComponent<T>();
        wake.raycastTarget = false;
        return wake;
    }

    protected static void Foam(VertexHelper mesh, int x, int y, int width, int alpha)
    {
        Color32 color = new Color32(208, 247, 255, (byte)alpha);
        int start = mesh.currentVertCount;
        mesh.AddVert(new Vector2(x, y - 1), color, Vector2.zero);
        mesh.AddVert(new Vector2(x, y + 1), color, Vector2.zero);
        mesh.AddVert(new Vector2(x + width, y + 1), color, Vector2.zero);
        mesh.AddVert(new Vector2(x + width, y - 1), color, Vector2.zero);
        mesh.AddTriangle(start, start + 1, start + 2);
        mesh.AddTriangle(start, start + 2, start + 3);
    }
}
