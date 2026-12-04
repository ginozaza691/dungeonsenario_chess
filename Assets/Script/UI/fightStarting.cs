using System.Collections;
using System.Collections.Generic;
using ChristinaCreatesGames.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIopen : MonoBehaviour
{
public GameObject ui;

public string sannem;
[Header("BossHealthBar")]
[SerializeField]bool opened;
[SerializeField] GameObject Bossbar;
[SerializeField]TMP_Text BossremaningHealth,BossNameUI;
[SerializeField] Image BossHealthBar,BossSubhealth,BossIcon;
[SerializeField] RectTransform BossHealthBorder,BossHealth;
[SerializeField] float BossHealthAmount,BossMaxHealth;
[SerializeField] OpenCloseWindow openCloseWindow;
[SerializeField] float lerpSpeed = 1f;
public static UIopen Instance;
private void Awake() {
    Instance = this;
}

    void Start()
    {
        
        openCloseWindow = GetComponent<OpenCloseWindow>();
        Bossbar.SetActive(false);
    }
    void Update()
    {
        lerp();
    }
    void lerp()
{

    if (BossSubhealth != null && BossHealthBar != null)
    {

        if (BossSubhealth.fillAmount > BossHealthBar.fillAmount)
        {

            BossSubhealth.fillAmount = Mathf.Lerp(BossSubhealth.fillAmount, BossHealthBar.fillAmount, Time.deltaTime * lerpSpeed);
        }
 
        else if (BossSubhealth.fillAmount < BossHealthBar.fillAmount)
        {

            BossSubhealth.fillAmount = BossHealthBar.fillAmount;
        }
    }
}
   public void updateBossHealthBar(float HealthAmount, float MaxHealth, string bossName, Sprite bossIcon)
    {  
        BossIcon.sprite = bossIcon;
        BossMaxHealth = MaxHealth;
        BossHealthAmount = HealthAmount;
        BossHealthBorder.sizeDelta = new Vector2(2500, BossHealthBorder.rect.height); 
        BossNameUI.text = bossName;
        BossHealthBar.fillAmount = BossHealthAmount / BossMaxHealth;
        if (BossremaningHealth != null)
        {
            BossremaningHealth.text = BossHealthAmount.ToString() + " / " + BossMaxHealth.ToString();

        }

        if(BossHealthAmount <= 0)
        {
            openCloseWindow.ToggleOpenClose();
        }
    }
    public void BossUI()
    {
        openCloseWindow.ToggleOpenClose();
        }
    public void closrIngameUI()
    {
        ui.SetActive(false);
    }
    }

