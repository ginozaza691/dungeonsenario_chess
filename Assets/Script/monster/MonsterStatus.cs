using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MonsterStatus : MonoBehaviour
{
public bool isBoss;
public string monsterName;
public bool immune;
public float healthMonster;
public float defenseMonster;
public float damgeMonster;
public float speedMonster;
public float meleeSpeed;
public Sprite spriteMonster;
public Sprite monsterIcon;
public MonsterSO monsterSO;

private void Start() {
healthMonster = monsterSO.healthMonster;   
defenseMonster = monsterSO.defenseMonster;
damgeMonster = monsterSO.damgeMonster;
spriteMonster = monsterSO.spriteMonster;
speedMonster = monsterSO.speedMonster;
isBoss = monsterSO.isBoss;
monsterIcon = monsterSO.monsterIcon;
meleeSpeed = monsterSO.meleeSpeed;
monsterName = monsterSO.monsterName;
}
}

