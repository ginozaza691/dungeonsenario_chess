using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "ActiveCharacterSO/ActiveCharacterSO")]
public class ActiveCharacterSO : ScriptableObject
{
    [HideInInspector] public string CurrentChaId { get; set; }
    [HideInInspector] public List<CharacterData> characterData = new();

    private void OnEnable()
    {
        if (characterData.Count == 0) return;
        CurrentChaId = null;
        characterData.Clear();
    }

    public CharacterData GetDataFromId(string characterId)
    {
        CharacterData data = new();
        foreach (CharacterData character in characterData)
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
