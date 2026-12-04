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

    [Header("ควบคุม")]
    [Tooltip("กด Generate ใน Inspector ปุ่ม ContextMenu หรือเปลี่ยนค่าสีแล้ว Auto Generate")]
    public bool autoGenerateOnChange = true;

    // เก็บค่าสีเดิมไว้ detect การเปลี่ยนแปลง
    private Color _prevWhite;
    private Color _prevBlack;

    void OnEnable()
    {
        // Generate ทันทีที่ Component เปิดใช้งาน (รวมถึงตอนเปิด Scene ใน Editor)
        GenerateChessTilemap();
        _prevWhite = whiteColor;
        _prevBlack = blackColor;
    }

#if UNITY_EDITOR
    void Update()
    {
        // ใน Edit Mode: ถ้าสีเปลี่ยน → Re-Generate อัตโนมัติ
        if (!Application.isPlaying && autoGenerateOnChange)
        {
            if (whiteColor != _prevWhite || blackColor != _prevBlack)
            {
                GenerateChessTilemap();
                _prevWhite = whiteColor;
                _prevBlack = blackColor;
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

        // ─── สร้าง Sprite สีขาวสำหรับทำ Tile ───
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();

        Sprite squareSprite = Sprite.Create(
            texture,
            new Rect(0, 0, 64, 64),
            new Vector2(0.5f, 0.5f),
            64
        );

        // ─── สร้าง Tile 2 สี ───
        Tile whiteTile = ScriptableObject.CreateInstance<Tile>();
        whiteTile.sprite = squareSprite;
        whiteTile.color = whiteColor;

        Tile blackTile = ScriptableObject.CreateInstance<Tile>();
        blackTile.sprite = squareSprite;
        blackTile.color = blackColor;

        // ─── วาง Tile 8x8 (0,0 = มุมล่างซ้าย) ───
        tilemap.ClearAllTiles();
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                bool isWhite = (x + y) % 2 != 0;
                tilemap.SetTile(pos, isWhite ? whiteTile : blackTile);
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
}
