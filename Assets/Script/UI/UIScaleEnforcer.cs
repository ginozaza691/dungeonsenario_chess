using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// บังคับทุก Canvas หลัก (Screen Space) ทุกซีนให้ใช้ Scale With Screen Size + Expand
/// Expand = พื้นที่อ้างอิงทั้งหมดอยู่ในจอเสมอ ไม่ว่าสัดส่วนจอเป็นอะไร (UI ไม่หลุดขอบ)
/// </summary>
public static class UIScaleEnforcer
{
    static readonly Vector2 DefaultReference = new Vector2(1920f, 1080f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        ApplyAll();
        SceneManager.sceneLoaded -= OnSceneLoaded; // กันลงทะเบียนซ้ำเมื่อปิด domain reload
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ApplyAll();

    public static void ApplyAll()
    {
        foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (canvas.renderMode == RenderMode.WorldSpace) continue;
            // canvas ลูกใช้ scale ของ canvas แม่อยู่แล้ว
            Transform parent = canvas.transform.parent;
            if (parent != null && parent.GetComponentInParent<Canvas>(true) != null) continue;

            if (!canvas.TryGetComponent(out CanvasScaler scaler))
            {
                scaler = canvas.gameObject.AddComponent<CanvasScaler>();
                scaler.referenceResolution = DefaultReference;
            }
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
    }
}
