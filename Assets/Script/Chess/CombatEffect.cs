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

    // ─── Target: flash แดง + shake ───

    static IEnumerator HitEffect(GameObject obj)
    {
        var sr = obj.GetComponentInChildren<SpriteRenderer>();
        Transform t = obj.transform;
        Vector3 originalPos = t.localPosition;

        // flash แดง
        Color original = sr != null ? sr.color : Color.white;
        if (sr != null) sr.color = Color.red;

        // shake 4 ครั้ง
        float intensity = 0.15f;
        for (int i = 0; i < 4; i++)
        {
            t.localPosition = originalPos + (Vector3)Random.insideUnitCircle * intensity;
            yield return new WaitForSeconds(0.04f);
        }
        t.localPosition = originalPos;

        // คืนสีเดิม
        if (sr != null) sr.color = original;

        // กระพริบ 2 ครั้ง
        if (sr != null)
        {
            for (int i = 0; i < 2; i++)
            {
                sr.enabled = false;
                yield return new WaitForSeconds(0.06f);
                sr.enabled = true;
                yield return new WaitForSeconds(0.06f);
            }
        }
    }
}
