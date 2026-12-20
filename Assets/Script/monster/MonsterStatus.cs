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
[Tooltip("สัดส่วน defense ที่ลดจาก debuff อ่อนแอ")]
public float defenseReduction = 0f;
public int debuffTurnsLeft = 0;

/// <summary>defense จริงหลังคิด debuff อ่อนแอ</summary>
public float GetEffectiveDefense() => defenseMonster * (1f - defenseReduction);

/// <summary>ค่า K ของสูตร defense: DEF = K → โดนดาเมจครึ่งเดียว</summary>
public const float DefenseK = 100f;

/// <summary>Damage Taken = Raw Damage × (K / (K + DEF))</summary>
public float ApplyDefense(float damage) => damage * (DefenseK / (DefenseK + Mathf.Max(0f, GetEffectiveDefense())));

/// <summary>ใส่ debuff อ่อนแอ (ลด defense)</summary>
public void ApplyDebuff(float reduction, int turns)
{
    defenseReduction = Mathf.Max(defenseReduction, reduction);
    debuffTurnsLeft = Mathf.Max(debuffTurnsLeft, turns);
}

/// <summary>เรียกทุกเทิร์นเพื่อนับถอยหลัง debuff</summary>
public void TickDebuff()
{
    if (debuffTurnsLeft <= 0) return;
    debuffTurnsLeft--;
    if (debuffTurnsLeft <= 0) defenseReduction = 0f;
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

