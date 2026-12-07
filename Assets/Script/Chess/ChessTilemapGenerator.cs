using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// สร้างกระดานหมากรุก 8x8 บน Tilemap
/// [ExecuteAlways] → ทำงานทั้งใน Edit Mode และ Play Mode
/// Tile จะถูก Serialize ลงใน Scene ทันทีที่กด Save → ไม่ต้อง Generate ซ้ำทุกครั้ง
/// </summary>
[ExecuteAlways]
public class ChessTilemapGenerator : MonoBehaviour
{
    [Header("สีกระดาน")]
    public Color whiteColor = Color.white;
    public Color blackColor = new Color(0.2f, 0.2f, 0.2f);

    [Header("เส้นกรอบ")]
    [Tooltip("แสดงแค่เส้นกรอบ ไม่ลงสีพื้น")]
    public bool borderOnly = true;
    [Tooltip("ความหนาเส้นกรอบ (pixels จาก 64px tile)")]
    [Range(1, 8)] public int borderWidth = 2;
    [Tooltip("สีเส้นกรอบ")]
    public Color borderColor = Color.white;

    [Header("ควบคุม")]
    [Tooltip("กด Generate ใน Inspector ปุ่ม ContextMenu หรือเปลี่ยนค่าสีแล้ว Auto Generate")]
    public bool autoGenerateOnChange = true;

    // เก็บค่าเดิมไว้ detect การเปลี่ยนแปลง
    private Color _prevWhite;
    private Color _prevBlack;
    private bool _prevBorderOnly;
    private int _prevBorderWidth;
    private Color _prevBorderColor;

    void OnEnable()
    {
        // Generate ทันทีที่ Component เปิดใช้งาน (รวมถึงตอนเปิด Scene ใน Editor)
        GenerateChessTilemap();
        _prevWhite = whiteColor;
        _prevBlack = blackColor;
        _prevBorderOnly = borderOnly;
        _prevBorderWidth = borderWidth;
        _prevBorderColor = borderColor;
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying && autoGenerateOnChange)
        {
            if (whiteColor != _prevWhite || blackColor != _prevBlack
                || borderOnly != _prevBorderOnly || borderWidth != _prevBorderWidth
                || borderColor != _prevBorderColor)
            {
                GenerateChessTilemap();
                _prevWhite = whiteColor;
                _prevBlack = blackColor;
                _prevBorderOnly = borderOnly;
                _prevBorderWidth = borderWidth;
                _prevBorderColor = borderColor;
            }
        }
    }
#endif

    // ─── เรียกจาก ContextMenu ใน Inspector ───
    [ContextMenu("Generate Board")]
    public void GenerateChessTilemap()
    {
        // ใช้ Tilemap ที่ติดอยู่บน GameObject นี้โดยตรง
        Tilemap tilemap = GetComponent<Tilemap>();

        if (tilemap == null)
        {
            // ถ้าไม่มี Tilemap บนตัวเอง → ตรวจว่ามี Grid เป็น Parent ไหม
            Grid parentGrid = GetComponentInParent<Grid>();
            if (parentGrid == null)
            {
                // สร้าง Grid Wrapper ครอบ
                GameObject gridGO = new GameObject("ChessGrid");
                gridGO.transform.SetParent(transform.parent);
                gridGO.transform.localPosition = transform.localPosition;
                gridGO.transform.localRotation = transform.localRotation;

                Grid grid = gridGO.AddComponent<Grid>();
                grid.cellSize = new Vector3(1, 1, 0);

                transform.SetParent(gridGO.transform);
                transform.localPosition = Vector3.zero;
            }

            // สร้าง Tilemap เป็น Child
            GameObject tilemapGO = new GameObject("ChessTilemap");
            tilemapGO.transform.SetParent(transform);
            tilemapGO.transform.localPosition = Vector3.zero;

            tilemap = tilemapGO.AddComponent<Tilemap>();
            TilemapRenderer tr = tilemapGO.AddComponent<TilemapRenderer>();
            tr.sortingOrder = 0;
        }
        else
        {
            // มี Tilemap บนตัวเองอยู่แล้ว → ตรวจ Grid Parent
            Grid parentGrid = GetComponentInParent<Grid>();
            if (parentGrid == null)
            {
                GameObject gridGO = new GameObject("ChessGrid");
                gridGO.transform.SetParent(transform.parent);
                gridGO.transform.localPosition = transform.localPosition;
                gridGO.transform.localRotation = transform.localRotation;

                Grid grid = gridGO.AddComponent<Grid>();
                grid.cellSize = new Vector3(1, 1, 0);

                transform.SetParent(gridGO.transform);
                transform.localPosition = Vector3.zero;
            }
        }

        // ─── สร้าง Tile ───
        tilemap.ClearAllTiles();

        if (borderOnly)
        {
            // เส้นกรอบอย่างเดียว — tile เดียวใช้ทุกช่อง
            Sprite borderSprite = CreateBorderSprite(64, borderWidth);
            Tile borderTile = ScriptableObject.CreateInstance<Tile>();
            borderTile.sprite = borderSprite;
            borderTile.color = borderColor;

            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    tilemap.SetTile(new Vector3Int(x, y, 0), borderTile);
        }
        else
        {
            // สีเต็มช่อง ขาว/ดำ แบบเดิม
            Sprite solidSprite = CreateSolidSprite(64);

            Tile whiteTile = ScriptableObject.CreateInstance<Tile>();
            whiteTile.sprite = solidSprite;
            whiteTile.color = whiteColor;

            Tile blackTile = ScriptableObject.CreateInstance<Tile>();
            blackTile.sprite = solidSprite;
            blackTile.color = blackColor;

            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                {
                    bool isWhite = (x + y) % 2 != 0;
                    tilemap.SetTile(new Vector3Int(x, y, 0), isWhite ? whiteTile : blackTile);
                }
        }

#if UNITY_EDITOR
        // บอก Unity ให้ Mark Scene ว่ามีการเปลี่ยนแปลง → Save แล้วข้อมูล Tile จะอยู่ถาวร
        if (!Application.isPlaying)
        {
            UnityEditor.EditorUtility.SetDirty(tilemap);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log("[ChessTilemapGenerator] Generate กระดานเสร็จแล้ว — กด Ctrl+S เพื่อบันทึกลง Scene");
    }

    // ─── Helpers ───

    static Sprite CreateSolidSprite(int size)
    {
        var tex = new Texture2D(size, size);
        var px = new Color[size * size];
        for (int i = 0; i < px.Length; i++) px[i] = Color.white;
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static Sprite CreateBorderSprite(int size, int bw)
    {
        var tex = new Texture2D(size, size);
        var px = new Color[size * size];
        // เติมโปร่งใสก่อน
        for (int i = 0; i < px.Length; i++) px[i] = Color.clear;
        // วาดเส้นขอบ
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                if (x < bw || x >= size - bw || y < bw || y >= size - bw)
                    px[y * size + x] = Color.white;
        tex.SetPixels(px);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
