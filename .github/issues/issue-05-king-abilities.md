---
title: "[Character] King - เพิ่ม Abilities ตาม Design"
labels: feature, character, medium-priority
---

## 📋 Description
เพิ่ม abilities ให้ตัวละคร **King** ตาม Figma Design Document

## 🎯 Expected Abilities

### Ultimate
- **AOE รอบตัว 1 ช่อง** - มีผลกับเป้าหมายรอบตัวในระยะ 1 ช่อง
- **Debuff อ่อนแอ** - ศัตรูได้รับ debuff "บางลง" (ลด defense)
- **ชะงัก 1 turn** - ศัตรูไม่สามารถ action ได้ 1 turn
- **Instant Kill** - ศัตรูที่ Lv น้อยกว่า หรือ HP < 25% ตายทันที

### Skills
- **Skill 2: Tornado** - โจมตี AOE แบบพายุ
- **Skill 1: Knockback** - ผลักศัตรูถอยหลัง

### Attack Style
- **ฟัน (Melee)** - โจมตีระยะประชิด

## 📁 Files to Create/Modify
- `Assets/Script/Character/KingAbilities.cs` (new)
- `Assets/Script/skill/KingSkills.cs` (new)
- `Assets/Script/Effects/DebuffSystem.cs` (new)

## ✅ Acceptance Criteria
- [ ] King Ultimate ทำ AOE รอบตัว 1 ช่อง
- [ ] ศัตรูได้รับ debuff อ่อนแอ + ชะงัก 1 turn
- [ ] ศัตรู HP < 25% หรือ Lv ต่ำกว่า ตายทันที
- [ ] Tornado skill ทำงานได้
- [ ] Knockback skill ผลักศัตรูได้

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
