using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "UnlockCharacterDatabase/UnlockCharacterDatabase")]
public class UnlockCharacterDatabase : ScriptableObject
{
    public List<UnlockCharacterSO> unlockCharacterSO = new();

    public UnlockCharacterSO GetDataFromId(string id)
    {
        UnlockCharacterSO dataToReturn = null;

        foreach (UnlockCharacterSO item in unlockCharacterSO)
        {
            if(id == item.levelId)
            {
                dataToReturn = item;
            }
        }
        return dataToReturn;
    }
}
