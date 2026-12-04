using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "CharacterDatabase/CharacterDatabase")]
public class CharacterDatabase : ScriptableObject
{
    public List<CharacterSO> characters = new();

    public CharacterSO FindDataFromId(string chaId)
    {
        CharacterSO dataToReturn = new();
        foreach(var character in characters)
        {
            if(character.chaId == chaId)
            {
                dataToReturn = character;
                break;
            }
        }
        return dataToReturn;
    }
}

public enum ChaId
{
    Pawn1,
    Pawn2,
    Rook,
    Knight,
    Bishop,
    Queen,
    King
}
