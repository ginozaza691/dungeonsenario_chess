using System.Collections;
using UnityEngine;

/// <summary>
/// Visual effects สำหรับการโจมตีบนกระดาน Chess
/// เรียก static methods ได้เลย ไม่ต้อง Instantiate
/// </summary>
public static class CombatEffect
{
    /// <summary>Flash สีขาวบน attacker + flash สีแดง + shake บน target</summary>
    public static void Play(MonoBehaviour host, GameObject attacker, GameObject target)
    {
        if (host == null) return;
        if (attacker != null) host.StartCoroutine(AttackFlash(attacker));
        if (target != null) host.StartCoroutine(HitEffect(target));
    }

    /// <summary>Flash สีแดง + shake บน target อย่างเดียว</summary>
    public static void PlayHit(MonoBehaviour host, GameObject target)
    {
        if (host != null && target != null)
            host.StartCoroutine(HitEffect(target));
    }

    // ─── Attacker: flash ขาวสั้นๆ ───

    static IEnumerator AttackFlash(GameObject obj)
    {
        var sr = obj.GetComponentInChildren<SpriteRenderer>();
        if (sr == null) yield break;

        Color original = sr.color;
        sr.color = Color.white;
        yield return new WaitForSeconds(0.08f);
        sr.color = original;
    }

    // ─── Target: flash แดง + กระพริบ + shake พร้อมกับการกระเด็น ───

    static IEnumerator HitEffect(GameObject obj)
    {
        var sr = obj.GetComponentInChildren<SpriteRenderer>();
        if (sr == null) yield break;

        // เขย่าเฉพาะ sprite ลูก — ห้ามแต่งตำแหน่งตัวหมาก เพราะ knockback กำลัง slide ตัวหมากอยู่
        Transform shake = sr.transform != obj.transform ? sr.transform : null;
        Vector3 basePos = shake != null ? shake.localPosition : Vector3.zero;
        Color original = sr.color;
        sr.color = Color.red;

        // กระพริบตั้งแต่เฟรมแรก (~0.3s) ให้ครอบช่วงที่กระเด็น
        for (int i = 0; i < 6; i++)
        {
            if (sr == null) yield break; // ตาย/ถูกลบระหว่างเอฟเฟกต์
            sr.enabled = i % 2 == 1;
            if (shake != null) shake.localPosition = basePos + (Vector3)Random.insideUnitCircle * 0.1f;
            yield return new WaitForSeconds(0.05f);
        }

        if (sr == null) yield break;
        sr.enabled = true;
        sr.color = original;
        if (shake != null) shake.localPosition = basePos;
    }
}
