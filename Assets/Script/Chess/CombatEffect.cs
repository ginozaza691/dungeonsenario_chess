using System.Collections;
using System.Collections.Generic;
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
        if (target != null) StartHit(host, target);
    }

    /// <summary>Flash สีแดง + shake บน target อย่างเดียว</summary>
    public static void PlayHit(MonoBehaviour host, GameObject target)
    {
        if (host != null && target != null)
            StartHit(host, target);
    }

    // สี/ตำแหน่งเดิมของ sprite ที่กำลังเล่น hit effect — จำครั้งแรกครั้งเดียว
    // โดนตีซ้ำระหว่างเล่น (เช่น Tornado ตีทุกเฟรม) จะไม่จำสีแดงเป็นสีเดิม
    class HitState
    {
        public Color color;
        public Transform shake;
        public Vector3 basePos;
        public MonoBehaviour host;
        public Coroutine routine;
    }

    static readonly Dictionary<SpriteRenderer, HitState> _hits = new Dictionary<SpriteRenderer, HitState>();

    static void StartHit(MonoBehaviour host, GameObject obj)
    {
        var sr = obj.GetComponentInChildren<SpriteRenderer>();
        if (sr == null) return;

        if (_hits.TryGetValue(sr, out HitState state))
        {
            // เริ่มใหม่ — หยุดตัวเก่า แต่ใช้สี/ตำแหน่งเดิมที่จำไว้
            if (state.host != null && state.routine != null) state.host.StopCoroutine(state.routine);
        }
        else
        {
            // เขย่าเฉพาะ sprite ลูก — ห้ามแต่งตำแหน่งตัวหมาก เพราะ knockback กำลัง slide ตัวหมากอยู่
            Transform shake = sr.transform != obj.transform ? sr.transform : null;
            state = new HitState
            {
                color = sr.color,
                shake = shake,
                basePos = shake != null ? shake.localPosition : Vector3.zero
            };
            _hits[sr] = state;
        }

        state.host = host;
        state.routine = host.StartCoroutine(HitEffect(sr, state));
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

    static IEnumerator HitEffect(SpriteRenderer sr, HitState state)
    {
        sr.color = Color.red;

        // กระพริบตั้งแต่เฟรมแรก (~0.3s) ให้ครอบช่วงที่กระเด็น
        for (int i = 0; i < 6; i++)
        {
            if (sr == null) { _hits.Remove(sr); yield break; } // ตาย/ถูกลบระหว่างเอฟเฟกต์
            sr.enabled = i % 2 == 1;
            if (state.shake != null) state.shake.localPosition = state.basePos + (Vector3)Random.insideUnitCircle * 0.1f;
            yield return new WaitForSeconds(0.05f);
        }

        _hits.Remove(sr);
        if (sr == null) yield break;
        sr.enabled = true;
        sr.color = state.color;
        if (state.shake != null) state.shake.localPosition = state.basePos;
    }
}
