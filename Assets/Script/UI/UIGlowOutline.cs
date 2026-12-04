using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ขอบเรืองแสง (glow) รอบ Graphic แบบเบา ๆ โดยไม่แก้สีของ Graphic เอง
///
/// หลักการ: ทำสำเนา mesh ของ Graphic หลายชั้น ไล่ระยะห่างออกไปรอบทิศ
/// แล้วลดความโปร่งใสลงตามระยะ ทำให้เกิดวงแสงซ้อน ๆ รอบรูป (เช่น จุด stamina)
/// สำเนาถูกวาด "ก่อน" ตัว Graphic เดิม เพื่อให้ตัวจริงอยู่บนสุดและคงสีเดิมไว้
///
/// ใช้เป็น BaseMeshEffect จึงเกาะกับ Image/Text/RawImage ได้ทันที
/// </summary>
[AddComponentMenu("UI/Effects/Glow Outline")]
public class UIGlowOutline : BaseMeshEffect
{
    [Header("Glow")]
    [SerializeField] private Color glowColor = new Color(1f, 0.85f, 0.25f, 1f);
    [Tooltip("ระยะเรืองแสงสูงสุดจากขอบ Graphic (พิกเซล UI)")]
    [SerializeField, Min(0f)] private float thickness = 3f;
    [Tooltip("จำนวนชั้นของแสง ยิ่งมากยิ่งเนียน (แต่ใช้ vertex มากขึ้น)")]
    [SerializeField, Range(1, 8)] private int rings = 3;
    [Tooltip("ความโปร่งใสของชั้นนอกสุด (ชั้นในสุดใช้ค่า alpha ของ glowColor เต็ม)")]
    [SerializeField, Range(0f, 1f)] private float outerAlpha = 0.15f;
    [Tooltip("คูณ alpha ด้วยค่า alpha เดิมของ Graphic")]
    [SerializeField] private bool useGraphicAlpha = true;

    // ทิศทาง 16 ทิศ (ทุก 22.5°) ความยาวหน่วย — ให้วงแสงกลมเนียน
    private static readonly Vector2[] Directions = BuildDirections(16);

    // cache list ไว้ใช้ซ้ำ ลด GC ตอน rebuild mesh
    private readonly List<UIVertex> _verts = new List<UIVertex>();
    private readonly List<UIVertex> _originals = new List<UIVertex>();

    public Color GlowColor
    {
        get => glowColor;
        set { glowColor = value; MarkDirty(); }
    }

    public float Thickness
    {
        get => thickness;
        set { thickness = Mathf.Max(0f, value); MarkDirty(); }
    }

    public int Rings
    {
        get => rings;
        set { rings = Mathf.Clamp(value, 1, 8); MarkDirty(); }
    }

    public float OuterAlpha
    {
        get => outerAlpha;
        set { outerAlpha = Mathf.Clamp01(value); MarkDirty(); }
    }

    /// <summary>ตั้งค่าทั้งชุดในครั้งเดียว (แล้วสั่ง rebuild ครั้งเดียว)</summary>
    public void Configure(Color color, float width, int ringCount, float minAlpha)
    {
        glowColor = color;
        thickness = Mathf.Max(0f, width);
        rings = Mathf.Clamp(ringCount, 1, 8);
        outerAlpha = Mathf.Clamp01(minAlpha);
        MarkDirty();
    }

    private void MarkDirty()
    {
        if (graphic != null) graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;

        _verts.Clear();
        vh.GetUIVertexStream(_verts);
        int originalCount = _verts.Count;
        if (originalCount == 0) return;

        // snapshot ตัวจริงไว้ แล้วสร้าง glow ไว้ "ก่อน" เพื่อให้ตัวจริงวาดทับบนสุด
        _originals.Clear();
        _originals.AddRange(_verts);
        _verts.Clear();

        byte baseR = (byte)(Mathf.Clamp01(glowColor.r) * 255f);
        byte baseG = (byte)(Mathf.Clamp01(glowColor.g) * 255f);
        byte baseB = (byte)(Mathf.Clamp01(glowColor.b) * 255f);

        for (int ring = 0; ring < rings; ring++)
        {
            // ชั้นในสุด (t ใกล้ 0) สว่างสุด ชั้นนอกค่อย ๆ จาง
            float t = rings == 1 ? 1f : (ring + 1) / (float)rings;
            float dist = thickness * t;
            float ringAlpha = Mathf.Lerp(1f, outerAlpha, t) * glowColor.a;

            for (int d = 0; d < Directions.Length; d++)
            {
                Vector2 offset = Directions[d] * dist;

                for (int i = 0; i < originalCount; i++)
                {
                    UIVertex v = _originals[i];
                    v.position += (Vector3)offset;

                    Color32 c = _originals[i].color;
                    c.r = baseR;
                    c.g = baseG;
                    c.b = baseB;

                    float a = ringAlpha;
                    if (useGraphicAlpha) a *= c.a / 255f;
                    c.a = (byte)(Mathf.Clamp01(a) * 255f);

                    v.color = c;
                    _verts.Add(v);
                }
            }
        }

        // ตัว Graphic จริงวาดเป็นชั้นสุดท้าย (คงสีเดิมไว้)
        _verts.AddRange(_originals);

        vh.Clear();
        vh.AddUIVertexTriangleStream(_verts);
    }

    private static Vector2[] BuildDirections(int count)
    {
        Vector2[] dirs = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            float angle = (Mathf.PI * 2f / count) * i;
            dirs[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
        return dirs;
    }
}
