using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthPotionManager : MonoBehaviour
{
    [Header("Health Data (auto-filled from playerGroup)")]
    public float[] maxHealth = new float[4];
    public float[] healthAmount = new float[4];
    public RectTransform[] health = new RectTransform[4];
    public RectTransform[] border = new RectTransform[4];
    public Image[] healthBar = new Image[4];
    public Image[] subhealth = new Image[4];
    [SerializeField] float lerpSpeed;

    public static HealthPotionManager Instance;

    [Header("HealthPotion")]
    public int healthPotion;
    public TMP_Text tMP_Text;
    [SerializeField] playerSwich playerSwich_;

    private void Awake() => Instance = this;

    private void Start()
    {
        playerSwich_ = playerSwich.Instance;
        healthPotion = GameSaveManager.instance.currentHealthPotion;
        if (tMP_Text != null) tMP_Text.text = healthPotion.ToString();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
            useHealthPotion();
    }

    // ─── ดึงข้อมูลจาก playerGroup (เรียกจาก ChessSetup หลัง spawn) ───

    public void maxHealthUpdate()
    {
        if (playerSwich_ == null) playerSwich_ = playerSwich.Instance;
        if (playerSwich_ == null) return;

        for (int i = 0; i < playerSwich_.partyMembers.Count; i++)
        {
            if (i >= maxHealth.Length) break;
            if (playerSwich_.partyMembers[i].TryGetComponent(out HealthManager hm))
            {
                maxHealth[i] = hm.maxHealth;
                healthAmount[i] = hm.maxHealth;
            }
        }
    }

    /// <summary>อ่านเลือดปัจจุบันจาก HealthManager ทุกเฟรม (เรียกจาก playerSwich ใน overworld)</summary>
    public void healthBarUpdate()
    {
        if (playerSwich_ == null) return;
        for (int i = 0; i < playerSwich_.partyMembers.Count; i++)
        {
            if (i >= maxHealth.Length) break;
            if (playerSwich_.partyMembers[i] == null) continue;
            if (playerSwich_.partyMembers[i].TryGetComponent(out HealthManager hm))
            {
                maxHealth[i] = hm.maxHealth;
                healthAmount[i] = hm.healthAmount;
            }
        }
    }

    // ─── Potion ───

    public bool canUseHealthPotion()
    {
        if (healthPotion <= 0 || playerSwich_ == null) return false;
        for (int i = 0; i < playerSwich_.partyMembers.Count; i++)
        {
            if (i >= maxHealth.Length) break;
            if (healthAmount[i] < maxHealth[i]) return true;
        }
        return false;
    }

    public void heal(float healingAmount, int i)
    {
        if (playerSwich_ == null || i >= playerSwich_.partyMembers.Count) return;
        if (playerSwich_.partyMembers[i].TryGetComponent(out HealthManager hm))
        {
            if (hm.death) return;
            hm.healthAmount += healingAmount;
            hm.healthAmount = Mathf.Clamp(hm.healthAmount, 0, hm.maxHealth);
            healthAmount[i] = hm.healthAmount;
        }
    }

    public void useHealthPotion()
    {
        if (!canUseHealthPotion()) return;

        for (int i = 0; i < playerSwich_.partyMembers.Count; i++)
        {
            if (i >= maxHealth.Length) break;
            float healValue = maxHealth[i] * 0.25f;
            heal(healValue, i);
        }

        healthPotion--;
        if (tMP_Text != null) tMP_Text.text = healthPotion.ToString();
        GameSaveManager.instance.currentHealthPotion = healthPotion;
        GameSaveManager.instance.SaveGame();
    }

    public void buyHealthPotion(int quantity)
    {
        int costPerPotion = 50;
        int totalCost = costPerPotion * quantity;

        if (money.Instance.lm(totalCost))
        {
            healthPotion += quantity;
            if (tMP_Text != null) tMP_Text.text = healthPotion.ToString();
            GameSaveManager.instance.currentHealthPotion = healthPotion;
            GameSaveManager.instance.SaveGame();
        }
    }
}
