---
title: "[Character] Fish Unit - เพิ่มตัวละครปลา"
labels: feature, character, low-priority
---

## 📋 Description
เพิ่มตัวละคร **ปลา (Fish)** ตาม Figma Design Document

## 🎯 Expected Abilities

### Attack
- **โจมตี 1 box** - โจมตีช่องเดียว

### Skill
- **ด้านหน้า 3 box** - โจมตี 3 ช่องด้านหน้า

### Passive
- **Heal +1 in Light** - รักษา HP +1 เมื่ออยู่ในโซน Light

## 📁 Files to Create/Modify
- `Assets/Script/Character/FishAbilities.cs` (new)
- `Assets/Database SO/Characters/Fish/` (ScriptableObjects)
- `Assets/prefab/Characters/Fish.prefab` (new)

## ✅ Acceptance Criteria
- [ ] Fish unit สร้างได้
- [ ] โจมตี 1 ช่องได้
- [ ] Skill 3 ช่องด้านหน้าได้
- [ ] Passive heal in light ทำงาน

## 🔗 Related Issues
- Similar to: Pawn (#6)
- Depends on: Light/Shadow System (#10)

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
