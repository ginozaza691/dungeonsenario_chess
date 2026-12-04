using System.Collections.Generic;
using UnityEngine;

public class playerspwner : MonoBehaviour
{
    public static playerspwner Instance;
    public List<CharacterSO> allplayerspawner;
    public Transform spwanpoint;
    public Transform spawnPoint2;

    private void Awake() 
    {
    Instance = this;
   // SpawnCharacter(allplayerspawner[0]);
          //  SpawnCharacter(allplayerspawner, new Vector2(53f, -0.9899999f), 1, 1, this.spwanpoint);
          //  SpawnCharacter(allplayerspawner, new Vector2(54f, -0.9899999f), 2, 2, this.spwanpoint);
          //  SpawnCharacter(allplayerspawner, new Vector2(55f, -0.9899999f), 3, 3, this.spwanpoint);
    }
    public void SpawnCharacter(CharacterSO character)
    {
        GameObject newCharacter = Instantiate(character.chaModel, spwanpoint.position, Quaternion.identity,spwanpoint);
    }
    public void SpawnCharacter(CharacterSO character,Vector2 spwanpoint,int playerStartIndex,int playerEndIndex,Transform parent)
    {
            GameObject newCharacter = Instantiate(character.chaModel, spwanpoint, Quaternion.identity,parent);
    }
}