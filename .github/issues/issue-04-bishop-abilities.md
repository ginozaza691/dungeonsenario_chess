---
title: "[Character] Bishop - เพิ่ม Abilities ตาม Design"
labels: feature, character, medium-priority
---

## 📋 Description
เพิ่ม abilities ให้ตัวละคร **Bishop** ตาม Figma Design Document (Group 1.pdf)

## 🎯 Expected Abilities

### Ultimate
- **ล่องหน 1 turn** - ศัตรูไม่สามารถ target ได้
- **ยิง Beam** - โจมตีระยะไกลเป็นเส้นตรง

### Skill
- **ไฟ (Fire)** - โจมตีด้วยธาตุไฟ

### Weapon
- **น้ำแข็ง (Ice)** - อาวุธธาตุน้ำแข็ง

### Attack Style
- **ยิง (Ranged)** - โจมตีระยะไกล

## 📁 Files to Create/Modify
- `Assets/Script/Character/BishopAbilities.cs` (new)
- `Assets/Script/skill/BishopSkills.cs` (new)
- `Assets/Database SO/Characters/Bishop/` (ScriptableObjects)

## ✅ Acceptance Criteria
- [ ] Bishop สามารถใช้ Ultimate ล่องหนได้ 1 turn
- [ ] Bishop ยิง Beam เป็นเส้นตรงได้
- [ ] Bishop มี Fire skill
- [ ] Bishop มี Ice weapon
- [ ] โจมตีแบบ Ranged (ไม่ใช่ Melee)

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
- Design Image: `C:\งาน\figmadun\pdf_pages\page_1.png`
