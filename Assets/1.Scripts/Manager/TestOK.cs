using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class TestOK : MonoBehaviour
{
    public RawImage rawImg;
    public float radius = 100f;
    public float alphaDecrease = 0.1f;

    [SerializeField] Texture2D tex;
    private void Start()
    {
        tex = CloneToRGBA32(rawImg.texture as Texture2D);
        rawImg.texture = tex;
        data = tex.GetPixels32();
    }

    Rect _fullRect = new Rect(0, 0, 1, 1);
    Texture2D CloneToRGBA32(Texture source)
    {
        int w = source.width;
        int h = source.height;

        RenderTexture rt = RenderTexture.GetTemporary(
            w, h, 0,
            RenderTextureFormat.ARGB32,
            RenderTextureReadWrite.sRGB
        );

        // Blit không tạo GC
        Graphics.Blit(source, rt);

        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;

        // Texture2D create = 1 lần cấp phát, không thể tránh
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false, false);

        // Không tạo Rect mới → reuse _fullRect
        _fullRect.width = w;
        _fullRect.height = h;

        tex.ReadPixels(_fullRect, 0, 0);
        tex.Apply(false, false);

        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        return tex;
    }
    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rawImg.rectTransform, Input.mousePosition, Camera.main, out Vector2 localPos);
            // 2. Đưa localPos về (0,0) = bottom-left
            Rect rect = rawImg.rectTransform.rect;
            //float px = (localPos.x - rect.xMin) / rect.width * tex.width;
            //float py = (localPos.y - rect.yMin) / rect.height * tex.height;


            float px = (localPos.x * 1f / rect.width + 0.5f) * tex.width;
            float py = (localPos.y * 1f / rect.height + 0.5f) * tex.height;
            // 3. Giảm alpha trong bán kính
            PaintAlphaFast((int)px, (int)py);
        }
    }
    Color32[] data;
    void PaintAlphaFast(int cx, int cy)
    {
        int w = tex.width;
        int h = tex.height;

        int r = (int)radius;
        int r2 = r * r;

        for (int y = -r; y <= r; y++)
        {
            int yy = cy + y;
            if (yy < 0 || yy >= h) continue;

            for (int x = -r; x <= r; x++)
            {
                int xx = cx + x;
                if (xx < 0 || xx >= w) continue;

                if (x * x + y * y > r2) continue;

                int index = yy * w + xx;

                float blur = 1f - (x * x + y * y) * 1f / (r * r);

                byte a = data[index].a;
                byte delta = (byte)(alphaDecrease * blur * 255f);

                data[index].a = (byte)(a - delta > 0 ? a - delta : 0);
            }
        }

        tex.SetPixels32(data);
        tex.Apply(false);
    }
}
