using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ติดอยู่บน Border ใน Playerhealthbar/Enemyhealthbar
/// ChessSetup assign piece ให้ตอน spawn → Update อ่านค่าเลือดทุกเฟรม
/// </summary>
public class setHealthBar : MonoBehaviour
{
    [Header("Auto-wired at runtime")]
    public HealthManager playerHM;
    public MonsterHealthBar monsterHB;

    [Header("Settings")]
    public float lerpSpeed = 3f;

    // auto-wired from children
    Image _fill;
    Image _sub;
    bool _ready;

    /// <summary>เรียกจาก ChessSetup หลัง spawn</summary>
    public void Bind(HealthManager hm)
    {
        playerHM = hm;
        monsterHB = null;
        Wire();
    }

    public void Bind(MonsterHealthBar mhb)
    {
        monsterHB = mhb;
        playerHM = null;
        Wire();
    }

    void Wire()
    {
        var health = transform.Find("health");
        if (health != null)
        {
            _fill = health.GetComponent<Image>();
            if (_fill != null)
            {
                _fill.type = Image.Type.Filled;
                _fill.fillMethod = Image.FillMethod.Horizontal;
            }
            var sub = health.Find("subhealth");
            if (sub != null)
            {
                _sub = sub.GetComponent<Image>();
                if (_sub != null)
                {
                    _sub.type = Image.Type.Filled;
                    _sub.fillMethod = Image.FillMethod.Horizontal;
                    _sub.fillAmount = 1f;
                }
            }
        }
        _ready = _fill != null;
    }

    void Update()
    {
        if (!_ready) return;

        float max = playerHM != null ? playerHM.maxHealth
                  : monsterHB != null ? monsterHB.maxHealth : 0f;
        float cur = playerHM != null ? playerHM.healthAmount
                  : monsterHB != null ? monsterHB.healthAmount : 0f;

        if (max <= 0) return;
        float fill = cur / max;
        _fill.fillAmount = fill;

        // subhealth lerp
        if (_sub != null)
        {
            if (_sub.fillAmount > fill)
                _sub.fillAmount = Mathf.Lerp(_sub.fillAmount, fill, Time.deltaTime * lerpSpeed);
            else
                _sub.fillAmount = fill;
        }
    }
}
