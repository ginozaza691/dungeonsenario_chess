using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sstatic : MonoBehaviour
{
public static Sstatic Instance;
public playerSwich playerSwich_;
public float[] totalDmg = new float[4];
private void Awake() {
    Instance = this;
    
    // Ensure DamageTracker exists in the scene
    if (DungeonGame.DamageTracker.Instance == null)
    {
        GameObject trackerObj = new GameObject("DamageTracker");
        trackerObj.AddComponent<DungeonGame.DamageTracker>();
    }
}
    void Start()
    {
        playerSwich_ = playerSwich.Instance;
    }
    public void TotalDmg(float dmg,string name)
    {
        for (int i = 0;i < TeamManager.Instance.selectedCharacterIDs.Count; i++)
        {
            if(name == playerSwich_.partyMembers[i].GetComponent<PlayerStatus>().Name)
            {
                totalDmg[i] += dmg;
            }
        }
        
        // Record damage in DamageTracker
        DungeonGame.DamageTracker.Instance?.RecordDamageDealt(name, "Monster", dmg);
    }
}
