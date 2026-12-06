using UnityEngine;

public class money : MonoBehaviour
{
    public static money Instance;

    void Awake()
    {
        Instance = this;
    }

    /// <summary>Lose money: returns true if affordable, deducts and saves.</summary>
    public bool lm(int amount)
    {
        if (GameSaveManager.instance == null) return false;
        if (GameSaveManager.instance.money < amount) return false;

        GameSaveManager.instance.money -= amount;
        GameSaveManager.instance.SaveGame();
        return true;
    }

    public int GetMoney()
    {
        return GameSaveManager.instance != null ? GameSaveManager.instance.money : 0;
    }
}
