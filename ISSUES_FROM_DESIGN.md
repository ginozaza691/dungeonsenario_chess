# 🎮 Issues จาก Figma Design Document (Group 1.pdf)

เปรียบเทียบ Design Document กับ Code ปัจจุบัน

---

## 📊 สรุปสถานะ

| Feature | Design | Current | Status |
|---------|--------|---------|--------|
| Mana Max | 40 | 100 | ⚠️ ต้องแก้ |
| Mana Regen | +10/turn | ไม่มี | ❌ ต้องเพิ่ม |
| Stamina Max | 5 | 4 | ⚠️ ต้องแก้ |
| Stamina Regen | +1/turn | +1/turn | ✅ ถูกต้อง |
| Action Max | 2 | ไม่ชัดเจน | ⚠️ ต้องปรับ |
| Turn System | ✅ | ✅ | ✅ ถูกต้อง |
| Chess Movement | ✅ | ✅ | ✅ ถูกต้อง |

---

## 🔴 Critical Issues (ต้องทำทันที)

### Issue #1: [Stats] Mana System ไม่ตรงกับ Design
**Priority:** High  
**Labels:** `bug`, `gameplay`, `balance`

**Current State:**
- `PlayerMana.cs`: maxMana = 100

**Expected (จาก Design):**
- Mana max = **40**
- Mana +10 ทุก 1 turn
- โจมตี: action-1, **mana+10**
- ป้องกัน: action-1, **mana+10**
- สกิล: action-1, **mana-10**
- Ultimate: action-1, **mana-20**

**Files to modify:**
- `Assets/Script/Chess/PlayerMana.cs`

---

### Issue #2: [Stats] Stamina Max ไม่ตรง
**Priority:** High  
**Labels:** `bug`, `gameplay`

**Current State:**
- `StaminaPoint.cs`: maxStaminaPoint = 4

**Expected (จาก Design):**
- Stamina max = **5**

**Files to modify:**
- `Assets/Script/player/StaminaPoint.cs`

---

### Issue #3: [System] ไม่มี Action Point System
**Priority:** High  
**Labels:** `feature`, `gameplay`

**Expected (จาก Design):**
- Action max = **2**
- กลับมาเต็มเมื่อเริ่ม turn
- โจมตี/ป้องกัน/สกิล/Ultimate ใช้ **1 action**

**Implementation:**
```csharp
public class ActionPoint : MonoBehaviour
{
    public int maxAction = 2;
    public int currentAction = 2;
    
    public void OnTurnStart() => currentAction = maxAction;
    public bool UseAction() { /* ... */ }
}
```

---

## 🟡 Medium Priority Issues

### Issue #4: [Character] Bishop ยังไม่มี Abilities ตาม Design
**Priority:** Medium  
**Labels:** `feature`, `character`

**Expected:**
- **Ultimate:** ล่องหน 1 turn, ยิง Beam
- **Skill:** ไฟ (Fire)
- **Weapon:** น้ำแข็ง (Ice)
- **Attack:** ยิง (Ranged)

---

### Issue #5: [Character] King ยังไม่มี Abilities ตาม Design
**Priority:** Medium  
**Labels:** `feature`, `character`

**Expected:**
- **Ultimate:** มีผลกับเป้าหมายรอบตัว 1 ช่อง
  - ศัตรูได้รับ debuff อ่อนแอ + ชะงัก 1 turn
  - ศัตรู Lv น้อยกว่า หรือ HP < 25% ตายทันที
- **Skill 2:** Tornado
- **Skill 1:** Knockback
- **Attack:** ฟัน (Melee)

---

### Issue #6: [Character] Pawn ยังไม่มี Passive ตาม Design
**Priority:** Medium  
**Labels:** `feature`, `character`

**Expected:**
- **Attack:** 1 box
- **Skill:** ด้านหน้า 3 box
- **Passive:** heal+1 in light

---

### Issue #7: [System] ไม่มี Defense Action
**Priority:** Medium  
**Labels:** `feature`, `gameplay`

**Expected (จาก Design):**
- ป้องกัน: action-1, mana+10
- ลดความเสียหายที่ได้รับ

---

## 🟢 Low Priority / Future Features

### Issue #8: [System] Weapon Upgrade System
**Priority:** Low  
**Labels:** `feature`, `progression`

**Expected:**
- อาวุธ 1, 2, 3 มี upgrade ได้ 3 ระดับ (up 1, up 2, up 3)
- Upgrade ใช้ **XP points**
- ตัวอย่าง อาวุธ 1:
  - Up 1 (s1): หากในทีมมีพื้นที่ว่างจะถูกเติมเต็มด้วยเบี้ย
  - Up 1 (s2): เลือก 2 เป้าหมายในระยะ 1 ช่องรอบตัวเพื่อโจมตี

---

### Issue #9: [System] Floor System (Dungeon Levels)
**Priority:** Low  
**Labels:** `feature`, `level-design`

**Expected:**
- floor1, floor2, floor3, floor4
- แต่ละ floor มีความยากต่างกัน
- ด่าน = ลิฟต์ (elevator system)

---

### Issue #10: [System] Light/Shadow System
**Priority:** Low  
**Labels:** `feature`, `environment`

**Expected:**
- บาง passive ทำงานเฉพาะใน "light" (เช่น Pawn heal+1 in light)
- อาจมี tile ที่เป็น light/shadow zones

---

### Issue #11: [System] Platformer/Knockback
**Priority:** Low  
**Labels:** `feature`, `physics`

**Expected:**
- กระเด็นตกจาก platformer ได้
- Knockback skill ผลักศัตรู

---

### Issue #12: [UI] Lobby และ Win Condition
**Priority:** Low  
**Labels:** `feature`, `UI`

**Expected:**
- เงื่อนไขชนะ: จัดการ Black (boss?)
- Lobby screen ก่อนเข้าด่าน

---

## 🛠️ Implementation Checklist

### Phase 1: Core Stats Fix
- [ ] แก้ไข Mana max จาก 100 เป็น 40
- [ ] เพิ่ม Mana regen +10 per turn
- [ ] แก้ไข Stamina max จาก 4 เป็น 5
- [ ] สร้าง Action Point system (max 2)

### Phase 2: Combat System
- [ ] เพิ่ม Defense action
- [ ] ปรับ skill cost ให้ใช้ action + mana
- [ ] เพิ่ม mana gain เมื่อโจมตี/ป้องกัน

### Phase 3: Character Abilities
- [ ] Implement Bishop abilities
- [ ] Implement King abilities  
- [ ] Implement Pawn passive
- [ ] เพิ่ม Fish unit

### Phase 4: Advanced Systems
- [ ] Weapon upgrade system
- [ ] Floor/dungeon system
- [ ] Light/shadow zones
- [ ] Knockback physics

---

## 📁 Reference Files

**Design Document:** `C:\งาน\figmadun\Group 1.pdf`

**Key Source Files:**
- `Assets/Script/Chess/PlayerMana.cs` - Mana system
- `Assets/Script/player/StaminaPoint.cs` - Stamina system
- `Assets/Script/Chess/ChessTurnManager.cs` - Turn system
- `Assets/Script/Character/AttackManager.cs` - Attack system
- `Assets/Script/Chess/UltimateCharge.cs` - Ultimate system
- `Assets/Script/skill/SkillHolder.cs` - Skill system

---

*Generated from Figma Design Document analysis*
*Date: 2024-12-14*
