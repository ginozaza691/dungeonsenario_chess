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

[Header("Debuff")]
public float damageReduction = 0f; // 0 = ไม่โดน debuff, 0.5 = ลด 50%
public int debuffTurnsLeft = 0;

/// <summary>ดาเมจจริงหลังคิด debuff</summary>
public float GetEffectiveDamage() => damgeMonster * (1f - damageReduction);

/// <summary>ใส่ debuff ลดดาเมจ</summary>
public void ApplyDebuff(float reduction, int turns)
{
    damageReduction = Mathf.Max(damageReduction, reduction);
    debuffTurnsLeft = Mathf.Max(debuffTurnsLeft, turns);
}

/// <summary>เรียกทุกเทิร์นเพื่อนับถอยหลัง debuff</summary>
public void TickDebuff()
{
    if (debuffTurnsLeft <= 0) return;
    debuffTurnsLeft--;
    if (debuffTurnsLeft <= 0) damageReduction = 0f;
}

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

