---
title: "[Character] Pawn - เพิ่ม Passive และ Skill ตาม Design"
labels: feature, character, medium-priority
---

## 📋 Description
เพิ่ม abilities ให้ตัวละคร **Pawn** ตาม Figma Design Document

## 🎯 Expected Abilities

### Attack
- **โจมตี 1 box** - โจมตีช่องเดียวด้านหน้า

### Skill
- **ด้านหน้า 3 box** - โจมตี 3 ช่องด้านหน้า

### Passive
- **Heal +1 in Light** - รักษา HP +1 เมื่ออยู่ในโซน Light

## 📁 Files to Create/Modify
- `Assets/Script/Character/PawnAbilities.cs` (new)
- `Assets/Script/skill/PawnSkills.cs` (new)
- `Assets/Script/Environment/LightZone.cs` (new - สำหรับ passive)

## ✅ Acceptance Criteria
- [ ] Pawn โจมตี 1 ช่องด้านหน้าได้
- [ ] Pawn skill โจมตี 3 ช่องด้านหน้าได้
- [ ] Pawn ได้รับ heal +1 เมื่ออยู่ใน Light zone

## 🔗 Related Issues
- Depends on: Light/Shadow System (#10)

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
