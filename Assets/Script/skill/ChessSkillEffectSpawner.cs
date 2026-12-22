using UnityEngine;

/// <summary>
/// เสกเอฟเฟกต์ (แสง/เลเซอร์/แอนิเมชันโจมตี) ตอนโจมตีบนกระดาน Chess
/// ค่าทั้งหมดอ่านจาก SkillDatabaseSO: effectPrefab / effectAnchor / effectOffset /
/// effectFaceTarget / effectStretchToTarget / effectScale / effectLifetime
///
/// เอฟเฟกต์ถูกเสกเป็น GameObject อิสระ (ไม่ผูกกับตัวหมาก) เพื่อให้เล่นแอนิเมชันต่อได้
/// แม้ตัวหมากจะถูกกิน/ย้าย และจะลบตัวเองเมื่อครบ effectLifetime
/// เอฟเฟกต์จะถูกยก sorting ให้วาดทับตัวหมาก (caster/target) อัตโนมัติ
/// </summary>
public static class ChessSkillEffectSpawner
{
    /// <summary>
    /// เสกเอฟเฟกต์ของสกิล (overload สำหรับ Tornado/Continuous Damage skills)
    /// </summary>
    public static GameObject Spawn(SkillDatabaseSO skill, Vector3 casterPos, Vector3 targetPos, 
        GameObject caster, GameObject target, ChessPieceManager manager)
    {
        if (skill == null || skill.effectPrefab == null) return null;

        // ตรวจสอบว่า prefab มี TornadoSkillEffect component หรือไม่
        TornadoSkillEffect tornadoComponent = skill.effectPrefab.GetComponent<TornadoSkillEffect>();
        if (tornadoComponent != null)
        {
            return SpawnTornadoEffect(skill, casterPos, caster, manager);
        }

        // ไม่ใช่ Tornado → เรียก Spawn ปกติ
        return Spawn(skill, casterPos, targetPos, caster, target);
    }

    /// <summary>
    /// เสกเอฟเฟกต์ Tornado ที่ตำแหน่ง caster
    /// </summary>
    private static GameObject SpawnTornadoEffect(SkillDatabaseSO skill, Vector3 casterPos, 
        GameObject caster, ChessPieceManager manager)
    {
        // ใช้ effectOffset / effectScale จาก SO เหมือน effect อื่น (ภาพพายุวาดอยู่ช่วงล่างของ frame ต้องยกขึ้นให้พ้นพื้น)
        GameObject effect = Object.Instantiate(skill.effectPrefab, casterPos + skill.effectOffset, Quaternion.identity);
        effect.transform.localScale *= skill.effectScale;

        // ส่งข้อมูลให้ TornadoSkillEffect
        TornadoSkillEffect tornado = effect.GetComponent<TornadoSkillEffect>();
        if (tornado != null)
        {
            tornado.caster = caster;
            tornado.pieceManager = manager;
            tornado.skillData = skill;
        }

        // ยก sorting ให้เอฟเฟกต์วาดทับตัวหมาก
        ApplySortingOnTop(effect, caster, null);

        // ไม่ใช้ effectLifetime สำหรับ Tornado (TornadoSkillEffect จัดการเอง)
        return effect;
    }
    /// <summary>
    /// เสกเอฟเฟกต์ของสกิล
    /// </summary>
    /// <param name="skill">สกิลที่ใช้ (null หรือไม่ได้ตั้ง effectPrefab = ไม่เสกอะไร)</param>
    /// <param name="casterPos">ตำแหน่ง world ของผู้โจมตี</param>
    /// <param name="targetPos">ตำแหน่ง world ของเป้าหมาย</param>
    /// <param name="caster">GameObject ผู้โจมตี (ใช้ยก sorting ให้เอฟเฟกต์วาดทับ)</param>
    /// <param name="target">GameObject เป้าหมาย (ใช้ยก sorting ให้เอฟเฟกต์วาดทับ)</param>
    /// <returns>GameObject เอฟเฟกต์ที่เสก (null ถ้าไม่ได้เสก)</returns>
    public static GameObject Spawn(SkillDatabaseSO skill, Vector3 casterPos, Vector3 targetPos, GameObject caster = null, GameObject target = null)
    {
        if (skill == null || skill.effectPrefab == null) return null;

        Vector3 spawnPos = ResolveAnchor(skill.effectAnchor, casterPos, targetPos) + skill.effectOffset;

        // ทิศทางจากจุดเกิดไปยังเป้าหมาย (ใช้ทั้งการหมุนและการยืด)
        Vector2 toTarget = targetPos - spawnPos;

        Quaternion rotation = skill.effectFaceTarget
            ? Quaternion.Euler(0f, 0f, Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg)
            : Quaternion.identity;

        GameObject effect = Object.Instantiate(skill.effectPrefab, spawnPos, rotation);

        float scale = skill.effectScale > 0f ? skill.effectScale : 1f;
        Vector3 scaleVec = new Vector3(scale, scale, scale);

        // ยืดแกน X (+X = ทิศที่หันไปหาเป้า) ให้ยาวเท่าระยะห่างจริง → prefab ควรยาว 1 หน่วย
        if (skill.effectStretchToTarget)
            scaleVec.x = Mathf.Max(0.01f, toTarget.magnitude) * scale;

        effect.transform.localScale = scaleVec;

        // ยก sorting ให้เอฟเฟกต์วาดทับตัวหมากเป้าหมาย (ไม่ให้จมอยู่หลังสไปรต์)
        ApplySortingOnTop(effect, caster, target);

        // เอฟเฟกต์บนกระดานเป็นแค่ภาพ — ดาเมจคิดจาก ChessPieceManager แล้ว
        // จึงปิดสคริปต์ skillEffect (ถ้า prefab ถูกยืมมาจากโหมดเดินสำรวจ) เพื่อกันดาเมจซ้ำ
        skillEffect[] legacyEffects = effect.GetComponentsInChildren<skillEffect>(true);
        for (int i = 0; i < legacyEffects.Length; i++)
            legacyEffects[i].enabled = false;

        // ไม่ destroy ถ้าเป็น TornadoSkillEffect (จัดการเองใน component)
        TornadoSkillEffect tornado = effect.GetComponent<TornadoSkillEffect>();
        if (tornado == null && skill.effectLifetime > 0f)
            Object.Destroy(effect, skill.effectLifetime);

        return effect;
    }

    /// <summary>
    /// ตรวจสอบว่า skill ใช้ continuous damage effect หรือไม่ (เช่น Tornado)
    /// ถ้าใช้ → ChessPieceManager ไม่ต้องคิด damage เอง ให้ effect component จัดการ
    /// </summary>
    public static bool IsContinuousDamageSkill(SkillDatabaseSO skill)
    {
        if (skill == null || skill.effectPrefab == null) return false;
        return skill.effectPrefab.GetComponent<TornadoSkillEffect>() != null;
    }

    /// <summary>
    /// ตั้ง sorting ของทุก Renderer ในเอฟเฟกต์ให้สูงกว่าตัวหมาก (caster/target) 1 ลำดับ
    /// เพื่อให้เอฟเฟกต์แสดงทับตัวหมากเสมอ
    /// </summary>
    private static void ApplySortingOnTop(GameObject effect, GameObject caster, GameObject target)
    {
        int layerId = 0;
        int topOrder = int.MinValue;

        AccumulateTopSorting(caster, ref layerId, ref topOrder);
        AccumulateTopSorting(target, ref layerId, ref topOrder);

        if (topOrder == int.MinValue) return;

        Renderer[] renderers = effect.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sortingLayerID = layerId;
            renderers[i].sortingOrder = topOrder + 1;
        }
    }

    /// <summary>หา sorting layer/order ที่สูงสุดจาก Renderer ที่เปิดอยู่ของ GameObject</summary>
    private static void AccumulateTopSorting(GameObject source, ref int layerId, ref int topOrder)
    {
        if (source == null) return;

        Renderer[] renderers = source.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (!renderer.enabled) continue;
            if (renderer.sortingOrder <= topOrder) continue;

            topOrder = renderer.sortingOrder;
            layerId = renderer.sortingLayerID;
        }
    }

    private static Vector3 ResolveAnchor(SkillEffectAnchor anchor, Vector3 casterPos, Vector3 targetPos)
    {
        switch (anchor)
        {
            case SkillEffectAnchor.Target:
                return targetPos;
            case SkillEffectAnchor.Midpoint:
                return (casterPos + targetPos) * 0.5f;
            default:
                return casterPos;
        }
    }
}
