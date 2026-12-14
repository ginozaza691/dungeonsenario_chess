---
title: "[System] Knockback/Platformer Physics"
labels: feature, physics, low-priority
---

## 📋 Description
เพิ่มระบบ **Knockback และ Platformer** ตาม Figma Design Document

## 🎯 Expected Features

### Knockback
- Skill บางตัวผลักศัตรู (เช่น King Skill 1)
- ศัตรูถูกผลักไป 1-2 ช่อง

### Platformer
- กระเด็นตกจาก platform ได้
- Fall damage (ถ้ามี)

## 📐 Design Spec
```
การเดิน:
- กระเด็นตกจาก platformer ได้
```

## 📁 Files to Create/Modify
- `Assets/Script/Physics/KnockbackSystem.cs` (new)
- `Assets/Script/Physics/PlatformFall.cs` (new)
- Modify: `Assets/Script/Chess/ChessPieceManager.cs`

## ✅ Acceptance Criteria
- [ ] Knockback skill ผลักศัตรูได้
- [ ] ตัวละครตกจาก platform ได้
- [ ] Animation ตกลงมา

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
