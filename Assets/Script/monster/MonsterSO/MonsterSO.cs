using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu]
public class MonsterSO : ScriptableObject
{
public bool isBoss;
public string monsterName;
public float healthMonster;
public float defenseMonster;
public float speedMonster;
public float damgeMonster;
public float meleeSpeed;
public Sprite spriteMonster; 
public Sprite monsterIcon;
public GameObject monsterModel;
}
