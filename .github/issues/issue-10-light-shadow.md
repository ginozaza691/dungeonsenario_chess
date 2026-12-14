---
title: "[System] Light/Shadow Zone - ระบบแสง/เงา"
labels: feature, environment, low-priority
---

## 📋 Description
เพิ่มระบบ **Light/Shadow Zone** ตาม Figma Design Document

## 🎯 Expected Features

### Light Zone Effects
- Pawn: heal +1 per turn
- อาจมี buff อื่นๆ

### Shadow Zone Effects
- (ยังไม่ระบุใน design)
- อาจเป็น debuff หรือ enemy buff

## 📁 Files to Create/Modify
- `Assets/Script/Environment/LightZone.cs` (new)
- `Assets/Script/Environment/ShadowZone.cs` (new)
- `Assets/Script/Environment/ZoneManager.cs` (new)
- Tilemap: Light/Shadow tiles

## ✅ Acceptance Criteria
- [ ] Tiles สามารถกำหนดเป็น Light/Shadow ได้
- [ ] Passive ทำงานตาม zone
- [ ] Visual แสดง Light/Shadow ชัดเจน

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
