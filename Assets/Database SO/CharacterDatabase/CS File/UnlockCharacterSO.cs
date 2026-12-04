using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[CreateAssetMenu(menuName = "UnlockCharacterDatabase/UnlockCharacterSO")]

public class UnlockCharacterSO : ScriptableObject
{
    public string levelId; //lv1,lv2,lv3,lv4
    public CharacterSO[] unlockCharacter;

    public CharacterSO GetDataFromId(string characterId)
    {
        CharacterSO data = null;
        foreach(CharacterSO character in unlockCharacter)
        {
            if(character.chaId == characterId)
            {
                data = character;
                break;
            }
        }
        return data;
    }
}
