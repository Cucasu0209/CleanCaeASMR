using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Brush : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    public RawImage targetImage;
    public Material eraseMat;

    public float radius = 0.1f;   // UV scale: 0–1
    public float strength = 0.2f;

    RenderTexture rt;

    void Start()
    {
        // tạo RenderTexture
        rt = new RenderTexture(1024, 1024, 0, RenderTextureFormat.ARGB32);
        rt.Create();

        // gán vào RawImage
        targetImage.texture = rt;

        // copy texture gốc (nếu có)
        if (targetImage.texture != null)
            Graphics.Blit(targetImage.texture, rt);
    }

    public void OnPointerDown(PointerEventData e) => Paint(e);

    public void OnDrag(PointerEventData e) => Paint(e);

    void Paint(PointerEventData e)
    {
        // chuyển từ screen point → local UI → UV
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            targetImage.rectTransform,
            e.position,
            e.pressEventCamera,
            out Vector2 local);

        Rect rect = targetImage.rectTransform.rect;

        float u = (local.x - rect.xMin) / rect.width;
        float v = (local.y - rect.yMin) / rect.height;

        // gửi brush thông tin vào shader
        eraseMat.SetVector("_BrushCenter", new Vector4(u, v, 0, 0));
        eraseMat.SetFloat("_BrushRadius", radius);
        eraseMat.SetFloat("_BrushStrength", strength);

        // blit xoá alpha
        Graphics.Blit(rt, rt, eraseMat);
    }
}