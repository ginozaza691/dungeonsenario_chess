---
title: "[System] Defense Action - เพิ่มการป้องกัน"
labels: feature, gameplay, medium-priority
---

## 📋 Description
เพิ่มระบบ **Defense Action** ตาม Figma Design Document

## 🎯 Expected Behavior
- **ป้องกัน**: action-1, mana+10
- ลดความเสียหายที่ได้รับในเทิร์นนั้น

## 📐 Design Spec
```
การโจมตี:
- โจมตี: action-1, mana+10
- ป้องกัน: action-1, mana+10  <-- ต้องเพิ่ม
- สกิล: action-1, mana-10
- Ultimate: action-1, mana-20
```

## 📁 Files to Create/Modify
- `Assets/Script/Chess/DefenseAction.cs` (new)
- `Assets/Script/UI/DefenseButton.cs` (new)
- Modify: `Assets/Script/Chess/ChessPiece.cs`
- Modify: `Assets/Script/Chess/PlayerMana.cs`

## ✅ Acceptance Criteria
- [ ] มีปุ่ม Defense ใน UI
- [ ] กด Defense ใช้ 1 action
- [ ] กด Defense ได้ mana +10
- [ ] ตัวละครที่ defend ได้รับ damage ลดลง (50%?)
- [ ] สถานะ defending หายไปเมื่อเริ่ม turn ใหม่

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
