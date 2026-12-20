using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu]
public class SkillDatabaseSO : ScriptableObject
{
   public string skillName;
   public Sprite skillIcon;

   [Tooltip("Prefab เอฟเฟกต์ของโหมดเดินสำรวจ")]
   public GameObject skillObj;

   public bool ultimate;

   [Header("Attack Range")]
   [Tooltip("ระบุ offset X,Y ของช่องที่ skill ตีถึง")]
   public Vector2Int[] attackRange;

   [Tooltip("สีที่ใช้ highlight ช่องที่ตีถึง")]
   public Color attackRangeColor = new Color(1f, 0.2f, 0.2f, 0.7f);

   [Header("Skill Damage")]
   [Tooltip("ตัวคูณดาเมจของสกิล")]
   public float skillDamageMultiplier = 1f;
   [Tooltip("ค่า flat bonus ที่บวกเพิ่มหลังคูณแล้ว")]
   public float skillDamageBonus = 0f;

   [Header("Knockback")]
   [Tooltip("จำนวนช่องที่ผลักเป้าหมาย")]
   [Min(0)] public int knockbackDistance = 1;
   [Tooltip("ผลักไปชนสิ่งกีดขวางแล้วโดนดาเมจซ้ำ")]
   public bool damageOnCollision = false;

   [Header("AOE")]
   [Tooltip("สกิลนี้ตี enemy ทั้งหมดในระยะ attackRange")]
   public bool isAOE = false;
   [Tooltip("ก่อนตี ดูดศัตรูทุกตัวบนกระดานเข้าหาผู้ใช้ 1 ช่องตามแกน X")]
   public bool pullAllEnemies = false;
   [Tooltip("HP สัดส่วนที่ต่ำกว่านี้ตายทันที 0 = ปิด")]
   [Range(0f, 1f)] public float instantKillThreshold = 0f;
   [Tooltip("สัดส่วน defense ที่ลดให้ enemy ที่รอด")]
   [FormerlySerializedAs("debuffDamageReduction")]
   [Range(0f, 1f)] public float debuffDefenseReduction = 0f;
   [Tooltip("Debuff อยู่กี่เทิร์น")]
   public int debuffTurns = 0;
   [Tooltip("จำนวนเทิร์นที่ศัตรูที่รอดถูกชะงัก")]
   [Min(0)] public int stunTurns = 0;

   [Header("Effect")]
   [Tooltip("เว้นว่าง = ไม่เสกเอฟเฟกต์")]
   public GameObject effectPrefab;

   [Tooltip("จุดเกิดเอฟเฟกต์")]
   public SkillEffectAnchor effectAnchor = SkillEffectAnchor.Caster;

   [Tooltip("ตำแหน่งชดเชยจากจุดเกิด")]
   public Vector3 effectOffset = Vector3.zero;

   [Tooltip("หมุนเอฟเฟกต์ให้หันไปทางเป้าหมาย")]
   public bool effectFaceTarget = true;

   [Tooltip("ยืดขนาดแกน X ตามระยะห่างถึงเป้าหมาย")]
   public bool effectStretchToTarget = false;

   [Tooltip("สเกลของเอฟเฟกต์")]
   public float effectScale = 1f;

   [Tooltip("เวลาก่อนลบเอฟเฟกต์อัตโนมัติ")]
   public float effectLifetime = 1.5f;
}

/// <summary>จุดเกิดเอฟเฟกต์สกิลบนกระดาน Chess</summary>
public enum SkillEffectAnchor
{
   Caster,
   Target,
   Midpoint
}
